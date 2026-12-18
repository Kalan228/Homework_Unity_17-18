using UnityEngine;

public class Cart : MonoBehaviour
{
    public GameManager gameManager;
    public int maxHealth = 100;
    public int requiredCabbage = 5;
    public float damageInterval = 2f;
    public int damageAmount = 1;

    [HideInInspector] public int currentHealth;
    [HideInInspector] public int deliveredCabbage;
    private float timer;
    private PlayerInventory player;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            player = other.GetComponent<PlayerInventory>();
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) player = null;
    }

    private void Awake()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        requiredCabbage = Mathf.Max(1, requiredCabbage);
        currentHealth = maxHealth;
        deliveredCabbage = 0;
    }

    private void Update()
    {
        if (gameManager == null || gameManager.gameOver) return;
        if (Time.timeScale == 0) return;
        timer += Time.deltaTime;

        if (timer >= Mathf.Max(0.1f, damageInterval))
        {
            timer = 0;
            currentHealth = Mathf.Max(0, currentHealth - Mathf.Max(0, damageAmount));
            if (currentHealth == 0) gameManager.Lose();
        }

        if (!gameManager.gameOver && player != null && Input.GetKeyDown(KeyCode.E))
            Deliver(player);
    }

    public void Deliver(PlayerInventory inventory)
    {
        if (inventory == null || gameManager == null || gameManager.gameOver) return;

        deliveredCabbage += inventory.CabbageCount();
        currentHealth = Mathf.Min(maxHealth, currentHealth + inventory.RepairTotal());
        inventory.Clear();

        if (deliveredCabbage >= requiredCabbage) gameManager.Win();
    }
}
