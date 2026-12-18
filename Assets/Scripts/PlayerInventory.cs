using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public int capacity = 5;
    private List<ItemData> items = new List<ItemData>();

    private void Awake()
    {
        capacity = Mathf.Max(1, capacity); // защита от дурака
    }

    public bool TryAdd(ItemData item)
    {
        if (item == null || items.Count >= capacity) return false;
        items.Add(item);
        return true;
    }

    public int CabbageCount()
    {
        int count = 0;
        foreach (ItemData item in items)
        {
            if (item != null && item.type == ItemType.Cabbage) count++;
        }
        return count;
    }

    public int RepairCount()
    {
        int count = 0;
        foreach (ItemData item in items)
        {
            if (item != null && item.type == ItemType.Repair) count++;
        }
        return count;
    }

    public int RepairTotal()
    {
        int total = 0;
        foreach (ItemData item in items)
        {
            if (item != null && item.type == ItemType.Repair)
                total += Mathf.Max(0, item.repairAmount);
        }
        return total;
    }

    public void Clear()
    {
        items.Clear();
    }
}
