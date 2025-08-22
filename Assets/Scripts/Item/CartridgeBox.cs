using UnityEngine;

public class CartridgeBox : MonoBehaviour
{
    public int AmmoAmount = 30;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var playerAmmo = other.GetComponentInChildren<NumberOfBullets>();
            if (playerAmmo != null)
            {
                playerAmmo.AddBullets(AmmoAmount);
                Destroy(gameObject);
            }
        }
    }
}
