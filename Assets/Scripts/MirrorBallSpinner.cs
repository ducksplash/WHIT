using UnityEngine;

public class MirrorBallSpinner : MonoBehaviour
{
    [SerializeField] private float degreesPerSecond = 20f;
    [SerializeField] private bool useUnscaledTime = false;

    private Quaternion startRotation;
    private float angle;

    private void Awake()
    {
        startRotation = transform.rotation;
    }

    private void Update()
    {
        float delta = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
        angle = Mathf.Repeat(angle + degreesPerSecond * delta, 360f);
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.up) * startRotation;
    }
}