using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBar : MonoBehaviour
{
    public Slider slider;
    [SerializeField] private Image fillImage;
    [SerializeField] private Color damageFlashColor = Color.white;
    [SerializeField] private float damageFlashDuration = 0.12f;
    [SerializeField] private bool showHealthText = true;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private string textPrefix = "";
    private Color originalFillColor = Color.white;
    private Coroutine flashCoroutine;

    private void Awake()
    {
        if (slider == null)
            slider = GetComponent<Slider>();

        if (fillImage == null && slider != null && slider.fillRect != null)
            fillImage = slider.fillRect.GetComponent<Image>();

        if (fillImage != null)
            originalFillColor = fillImage.color;
        if (healthText != null)
            healthText.gameObject.SetActive(showHealthText);
    }


    public void SetMaxHealth(int maxHealth)
    {
        if (slider == null)
            return;

        slider.maxValue = maxHealth;
        slider.value = maxHealth;

        UpdateHealthText(maxHealth);
    }
    public void SetHealth(int health)
    {
        if (slider == null)
            return;

        slider.value = Mathf.Clamp(health, 0, slider.maxValue);
        UpdateHealthText(health);
    }

    public void FlashDamage()
    {
        if (fillImage == null)
            return;

        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(FlashDamageRoutine());
    }

    private IEnumerator FlashDamageRoutine()
    {
        fillImage.color = damageFlashColor;
        yield return new WaitForSecondsRealtime(damageFlashDuration);

        if (fillImage != null)
            fillImage.color = originalFillColor;

        flashCoroutine = null;
    }
    private void UpdateHealthText(int health)
    {
        if (!showHealthText || healthText == null || slider == null)
            return;
        int maxHealth = Mathf.RoundToInt(slider.maxValue);
        healthText.text = $"{textPrefix}{health}/{maxHealth}";
    }
}
