using UnityEngine;

public class NumberOfBullets : MonoBehaviour
{
    public int numberOfBullets = 40;
    public int maxBullets = 40;
    public NOBText nobText;

    private void Start()
    {
        nobText.UpdateText(this);
    }

    public void AddBullets(int amount)
    {
        numberOfBullets += amount;
        if (numberOfBullets > maxBullets)
        {
            numberOfBullets = maxBullets;
        }
        nobText.UpdateText(this);
    }

    public void RemoveBullets(int amount)
    {
        numberOfBullets -= amount;
        if (numberOfBullets < 0)
        {
            numberOfBullets = 0;
        }
        nobText.UpdateText(this);
    }
}
