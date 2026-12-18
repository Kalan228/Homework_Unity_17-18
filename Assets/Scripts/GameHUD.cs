using TMPro;
using UnityEngine;

public class GameHUD : MonoBehaviour
{
    public Cart cart;
    public PlayerInventory inventory;
    public GameManager gameManager;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI cabbageText;
    public TextMeshProUGUI repairText;
    public TextMeshProUGUI deliveredText;
    public GameObject resultPanel;
    public TextMeshProUGUI resultText;

    private void Update()
    {
        if (cart == null || inventory == null || gameManager == null) return;

        if (healthText != null) healthText.text = "Прочность: " + cart.currentHealth;
        if (cabbageText != null) cabbageText.text = "Капуста: " + inventory.CabbageCount();
        if (repairText != null) repairText.text = "Ремонт: " + inventory.RepairCount();
        if (deliveredText != null) deliveredText.text = "Доставлено: " + cart.deliveredCabbage + "/" + cart.requiredCabbage;
        if (resultPanel != null) resultPanel.SetActive(gameManager.gameOver);
        if (resultText != null && gameManager.gameOver) resultText.text = gameManager.won ? "Победа" : "Поражение";
    }
}
