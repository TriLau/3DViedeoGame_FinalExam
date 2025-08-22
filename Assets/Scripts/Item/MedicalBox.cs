using UnityEngine;

public class MedicalBox : MonoBehaviour
{
    public int HealAmount = 10;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        { 
            var playerHealth = other.GetComponent<Health>();
            if (playerHealth != null && !playerHealth.IsDead)
            {
                playerHealth.Heal(HealAmount);
                Destroy(gameObject);
            }
        }
    }
}
