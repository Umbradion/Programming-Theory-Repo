using UnityEngine;
using TMPro;

public class MainManager : MonoBehaviour
{
    public int playerHealth = 5;
    public TMPro.TextMeshProUGUI playerHealthText;

    private int lastHealth;

    private void Start()
    {
        ShowPlayerHealth();
        lastHealth = playerHealth;
    }

    private void Update()
    {
        if (playerHealth != lastHealth)
        {
            ShowPlayerHealth();
            lastHealth = playerHealth;
        }
    }

    public void ShowPlayerHealth()
    {
        if (playerHealthText != null)
        {
            playerHealthText.text = "Health: " + playerHealth;
        }
    }
}
