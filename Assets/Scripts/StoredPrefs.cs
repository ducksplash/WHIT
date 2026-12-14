using UnityEngine;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;

public class StoredPrefs : MonoBehaviour
{
    public static StoredPrefs Instance;

    [Header("Storage")]
    public bool useEncryption = true;

    public static string FilePath => Path.Combine(Application.persistentDataPath, "PlayerData.json");
    public static string DirectoryPath => Path.Combine(Application.persistentDataPath, "PlayerData");
    public const string EncryptionKey = "SomeVerySimpleKey";

    private static PlayerData data = new PlayerData();
    private static bool isLoaded = false;

    private static readonly HashSet<string> _dirtyKeys = new HashSet<string>();
    private static readonly HashSet<string> _deletedKeys = new HashSet<string>();
    private static bool _legacyPending = false;

    public bool IsReady { get; private set; }

    public static event Action OnPrefsSaved;
    public static event Action OnPlayerDataLoaded;

    private const string COLLECTION_PREFIX = "logs:";
    private const int MAX_FILE_NAME_PREFIX = 64;

    private static readonly SemaphoreSlim _loadLock = new SemaphoreSlim(1, 1);
    private static readonly SemaphoreSlim _saveLock = new SemaphoreSlim(1, 1);

    private static UniTaskCompletionSource<bool> _readyTcs = new UniTaskCompletionSource<bool>();

    private CancellationTokenSource _lifetimeCts = new CancellationTokenSource();

    private static void EnsureInstanceExists()
    {
        if (Instance != null) return;

        Instance = FindFirstObjectByType<StoredPrefs>(FindObjectsInactive.Include);
        if (Instance != null) return;

        var go = new GameObject("[StoredPrefs]");
        Instance = go.AddComponent<StoredPrefs>();
        DontDestroyOnLoad(go);
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        EnsureLoadedAsync().Forget();

        FireLoadedNextFrameWhenReady().Forget();
        NotifyGameMasterWhenReady().Forget();
    }

    public void WhenLoaded(Action callback)
    {
        if (callback == null) return;

        EnsureInstanceExists();
        _ = Instance.EnsureLoadedAsync();

        if (IsReady)
        {
            callback.Invoke();
            return;
        }

        void Handler()
        {
            OnPlayerDataLoaded -= Handler;
            callback.Invoke();
        }

        OnPlayerDataLoaded += Handler;
    }

    public UniTask WhenLoadedAsync()
    {
        EnsureInstanceExists();
        _ = Instance.EnsureLoadedAsync();
        return IsReady ? UniTask.CompletedTask : _readyTcs.Task;
    }

    private void MarkReady()
    {
        IsReady = true;
        if (_readyTcs.Task.Status == UniTaskStatus.Pending)
            _readyTcs.TrySetResult(true);
    }

    private async UniTask EnsureLoadedAsync()
    {
        if (isLoaded)
        {
            if (!IsReady) MarkReady();
            return;
        }

        await _loadLock.WaitAsync(_lifetimeCts.Token);

        try
        {
            if (isLoaded)
            {
                if (!IsReady) MarkReady();
                return;
            }

            await LoadAsync();
            isLoaded = true;
            MarkReady();
        }
        finally
        {
            _loadLock.Release();
        }

        if (_legacyPending)
            SaveAsync().Forget();
    }

    private async UniTask FireLoadedNextFrameWhenReady()
    {
        await UniTask.WaitUntil(() => IsReady);
        await UniTask.Yield(PlayerLoopTiming.Update);
        OnPlayerDataLoaded?.Invoke();
    }

    private async UniTask NotifyGameMasterWhenReady()
    {
        await UniTask.WaitUntil(() => IsReady);
        await UniTask.WaitUntil(() => GameMaster.Instance != null);
        EventManager.PlayerDataLoaded();
    }

    // ===================== GET / SET =====================
    private static void SetRaw(string key, string value)
    {
        data.PlayerDatum[key] = value;
        _deletedKeys.Remove(key);
        _dirtyKeys.Add(key);
    }

    public void SetString(string key, string value)
    {
        _ = EnsureLoadedAsync();
        SetRaw(key, value);
    }

    public string GetString(string key, string defaultValue = "")
    {
        return data.PlayerDatum.TryGetValue(key, out var v) ? v : defaultValue;
    }

    public void SetInt(string key, int value)
    {
        _ = EnsureLoadedAsync();
        SetRaw(key, value.ToString());
    }

    public int GetInt(string key, int defaultValue = 0)
    {
        return data.PlayerDatum.TryGetValue(key, out var v) && int.TryParse(v, out var r) ? r : defaultValue;
    }

    public void SetFloat(string key, float value)
    {
        _ = EnsureLoadedAsync();
        SetRaw(key, value.ToString(CultureInfo.InvariantCulture));
    }

    public float GetFloat(string key, float defaultValue = 0f)
    {
        return data.PlayerDatum.TryGetValue(key, out var v) && 
               float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var r) 
               ? r : defaultValue;
    }

    public void DeleteKey(string key)
    {
        _ = EnsureLoadedAsync();
        if (data.PlayerDatum.Remove(key))
        {
            _dirtyKeys.Remove(key);
            _deletedKeys.Add(key);
            _ = SaveAsync();
        }
    }

    public List<string> GetAllKeys() => new List<string>(data.PlayerDatum.Keys);

    // ===================== COLLECTION API =====================
    public void SetCollection<T>(string key, T collection, CollectionType type)
    {
        _ = EnsureLoadedAsync();
        if (collection == null) throw new ArgumentNullException(nameof(collection));

        SetRaw(COLLECTION_PREFIX + key, JsonConvert.SerializeObject(collection, Formatting.None));
    }

    public T GetCollection<T>(string key) where T : new()
    {
        if (!data.PlayerDatum.TryGetValue(COLLECTION_PREFIX + key, out var json) || string.IsNullOrEmpty(json))
            return new T();

        try
        {
            return JsonConvert.DeserializeObject<T>(json) ?? new T();
        }
        catch (Exception e)
        {
            Debug.LogWarning($"GetCollection failed for '{key}': {e}");
            return new T();
        }
    }

    // ===================== SAVE / LOAD =====================
    public void Save() => SaveAsync().Forget();

    public async UniTask SaveAsync()
    {
        await EnsureLoadedAsync();
        await _saveLock.WaitAsync(_lifetimeCts.Token);

        Dictionary<string, string> toWrite = new Dictionary<string, string>();
        List<string> toDelete = new List<string>();

        try
        {
            foreach (string key in _dirtyKeys)
            {
                if (data.PlayerDatum.TryGetValue(key, out var value))
                    toWrite[key] = value;
                else
                    toDelete.Add(key);
            }

            foreach (string key in _deletedKeys)
                toDelete.Add(key);

            _dirtyKeys.Clear();
            _deletedKeys.Clear();

            string directory = DirectoryPath;
            bool encrypt = useEncryption;

            if (toWrite.Count > 0 || toDelete.Count > 0)
            {
                await UniTask.RunOnThreadPool(() =>
                {
                    Directory.CreateDirectory(directory);

                    foreach (var pair in toWrite)
                    {
                        string json = JsonConvert.SerializeObject(new PlayerDataEntry { Key = pair.Key, Value = pair.Value }, Formatting.None);
                        if (encrypt) json = Encrypt(json);

                        string path = Path.Combine(directory, FileNameForKey(pair.Key));
                        string tempPath = path + ".tmp";
                        File.WriteAllText(tempPath, json);
                        if (File.Exists(path)) File.Delete(path);
                        File.Move(tempPath, path);
                    }

                    foreach (string key in toDelete)
                    {
                        string path = Path.Combine(directory, FileNameForKey(key));
                        if (File.Exists(path)) File.Delete(path);
                    }
                });
            }

            if (_legacyPending)
            {
                string legacyPath = FilePath;
                await UniTask.RunOnThreadPool(() =>
                {
                    if (File.Exists(legacyPath)) File.Delete(legacyPath);
                });
                _legacyPending = false;
            }
        }
        catch (Exception e)
        {
            foreach (string key in toWrite.Keys)
                _dirtyKeys.Add(key);
            foreach (string key in toDelete)
                if (!data.PlayerDatum.ContainsKey(key)) _deletedKeys.Add(key);

            Debug.LogWarning($"StoredPrefs.SaveAsync failed: {e}");
        }
        finally
        {
            _saveLock.Release();
        }

        OnPrefsSaved?.Invoke();
    }

    private async UniTask LoadAsync()
    {
        string directory = DirectoryPath;
        string legacyPath = FilePath;
        bool encrypt = useEncryption;

        Dictionary<string, string> loaded = new Dictionary<string, string>();
        bool legacyFound = false;

        try
        {
            legacyFound = await UniTask.RunOnThreadPool(() =>
            {
                if (Directory.Exists(directory))
                {
                    foreach (string file in Directory.GetFiles(directory, "*.json"))
                    {
                        try
                        {
                            string json = File.ReadAllText(file);
                            if (encrypt) json = Decrypt(json);

                            PlayerDataEntry entry = JsonConvert.DeserializeObject<PlayerDataEntry>(json);
                            if (entry != null && !string.IsNullOrEmpty(entry.Key))
                                loaded[entry.Key] = entry.Value ?? string.Empty;
                        }
                        catch (Exception e)
                        {
                            Debug.LogWarning($"StoredPrefs.LoadAsync skipped unreadable file '{file}': {e.Message}");
                        }
                    }
                }

                if (!File.Exists(legacyPath)) return false;

                try
                {
                    string legacyJson = File.ReadAllText(legacyPath);
                    if (encrypt) legacyJson = Decrypt(legacyJson);

                    PlayerData legacyData = JsonConvert.DeserializeObject<PlayerData>(legacyJson);
                    if (legacyData != null && legacyData.PlayerDatum != null)
                    {
                        foreach (var pair in legacyData.PlayerDatum)
                        {
                            if (!loaded.ContainsKey(pair.Key))
                                loaded[pair.Key] = pair.Value;
                        }
                    }

                    return true;
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"StoredPrefs.LoadAsync failed to read legacy file. {e}");
                    return false;
                }
            });
        }
        catch (Exception e)
        {
            Debug.LogWarning($"StoredPrefs.LoadAsync failed, creating new data. {e}");
            loaded.Clear();
        }

        foreach (var pair in loaded)
        {
            if (_dirtyKeys.Contains(pair.Key) || _deletedKeys.Contains(pair.Key))
                continue;

            data.PlayerDatum[pair.Key] = pair.Value;

            if (legacyFound)
                _dirtyKeys.Add(pair.Key);
        }

        if (legacyFound)
            _legacyPending = true;
    }

    public void ResetAll() => ResetAllAsync().Forget();

    public async UniTask ResetAllAsync()
    {
        await _loadLock.WaitAsync(_lifetimeCts.Token);

        try
        {
            await _saveLock.WaitAsync(_lifetimeCts.Token);

            try
            {
                data = new PlayerData();
                _dirtyKeys.Clear();
                _deletedKeys.Clear();
                _legacyPending = false;

                string directory = DirectoryPath;
                string legacyPath = FilePath;

                await UniTask.RunOnThreadPool(() =>
                {
                    if (Directory.Exists(directory))
                        Directory.Delete(directory, true);

                    if (File.Exists(legacyPath))
                        File.Delete(legacyPath);
                });

                isLoaded = true;
                MarkReady();
            }
            catch (Exception e)
            {
                Debug.LogWarning($"StoredPrefs.ResetAllAsync failed: {e}");
            }
            finally
            {
                _saveLock.Release();
            }
        }
        finally
        {
            _loadLock.Release();
        }

        OnPrefsSaved?.Invoke();
    }

    private static string FileNameForKey(string key)
    {
        StringBuilder sb = new StringBuilder();

        foreach (char c in key)
        {
            if (sb.Length >= MAX_FILE_NAME_PREFIX) break;

            bool safe = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '-' || c == '_';
            sb.Append(safe ? c : '_');
        }

        byte[] hash;
        using (SHA256 sha = SHA256.Create())
            hash = sha.ComputeHash(Encoding.UTF8.GetBytes(key));

        sb.Append('_');
        for (int i = 0; i < 6; i++)
            sb.Append(hash[i].ToString("x2"));

        sb.Append(".json");
        return sb.ToString();
    }

    private static string Encrypt(string text)
    {
        char[] buffer = text.ToCharArray();
        
        for (int i = 0; i < buffer.Length; i++)
        {
            buffer[i] = (char)(buffer[i] ^ EncryptionKey[i % EncryptionKey.Length]);
        }

        return new string(buffer);
    }

    private static string Decrypt(string text) => Encrypt(text);

    private void OnDestroy()
    {
        _lifetimeCts?.Cancel();
        _lifetimeCts?.Dispose();
    }
}

[Serializable]
public class PlayerData
{
    public Dictionary<string, string> PlayerDatum = new();
}

[Serializable]
public class PlayerDataEntry
{
    public string Key;
    public string Value;
}

public enum CollectionType
{
    dictionary,
    list,
    array
}