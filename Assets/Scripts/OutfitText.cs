using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OutfitText : MonoBehaviour
{
    public TextMeshProUGUI outfitText;
    public Image debugPanelBG;
    


    void Start()
    {
        EventManager.OnOutfitWasChanged += SetOutfitText;
    }



    private void SetOutfitText(string outfitName, bool isDeleted = false)
    {

        if (isDeleted)
        {
            debugPanelBG.color = new Color(153, 0, 0, 0.675f);
            outfitText.color = Color.black;
        }
        else
        {
            debugPanelBG.color = new Color(0, 0, 0, 0.675f);
            outfitText.color = Color.white;
        }
        
        if (outfitName.Length > 0)
        {
            outfitText.text = outfitName;
        }
        else
        {
            outfitText.text = "not specified!";
        }
    }
}
