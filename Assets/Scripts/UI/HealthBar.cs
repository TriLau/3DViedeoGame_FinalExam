using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Image healthbarForeground;
    [SerializeField] private float reduceSpeed = 1f;
    [SerializeField] private bool lookAtCamera = true;

    private float targetFillAmount = 1f;

    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("Main camera not found. Please ensure there is a camera tagged as 'MainCamera'.");
        }
    }

    private void Update()
    {
        if (lookAtCamera) transform.LookAt(mainCamera.transform.position);
        healthbarForeground.fillAmount = Mathf.MoveTowards(healthbarForeground.fillAmount, targetFillAmount, reduceSpeed * Time.deltaTime);
    }

    public void UpdateHealbar(int maxHealth, int currentHealth)
    {
        if (healthbarForeground == null) return;

        if (maxHealth <= 0)
        {
            healthbarForeground.fillAmount = 0f;
            return;
        }

        targetFillAmount = (float)currentHealth / maxHealth;
        healthbarForeground.fillAmount = Mathf.Clamp01(targetFillAmount);
    }
}
