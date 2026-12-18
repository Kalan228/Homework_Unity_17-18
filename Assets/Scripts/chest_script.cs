using UnityEngine;

public class chest_script : MonoBehaviour
{
    public Animator animator;
    public ItemData item;
    public float interactionDelay = 0.9f;

    private Collider nearbyPlayer;
    private bool isOpen;
    private bool isEmpty;
    private float nextClickTime;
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

    private void Update()
    {
        if (player == null || Time.timeScale == 0) return;
        if (Input.GetKeyDown(KeyCode.E)) Interact(player);
    }
    public void SetItem(ItemData newItem)
    {
        item = newItem;
        isEmpty = false;
    }

    public void Interact(PlayerInventory inventory)
    {
        if (inventory == null || Time.time < nextClickTime) return;
        nextClickTime = Time.time + Mathf.Max(0, interactionDelay);
        isOpen = !isOpen;

        if (animator != null)
            animator.SetTrigger(isOpen ? "Open" : "Close");

        if (isOpen && !isEmpty && inventory.TryAdd(item))
            isEmpty = true;
    }
}