using TMPro;
using UnityEngine;

public class NOBText : MonoBehaviour
{
    public TextMeshProUGUI nobText;

    public void UpdateText(NumberOfBullets numberOfBullets)
    {
        nobText.text = "Bullets : " + numberOfBullets.numberOfBullets + "/" + numberOfBullets.maxBullets;
    }
}
