using UnityEngine;

public enum ItemType
{
    Cabbage,
    Repair
}

[CreateAssetMenu(fileName = "NewItem", menuName = "Chest/Item")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public ItemType type;
    public Sprite icon;
    public int repairAmount = 10;
}