using System.Collections.Generic;
using UnityEngine;

public class ChestSpawner : MonoBehaviour
{
    public chest_script chestPrefab;
    public Cart cart;
    public ItemData cabbage;
    public ItemData repair;
    public Transform[] points; // где ставятся сундуки
    public int chestCount = 10;
    public float cabbageChance = 50f;

    private void Start()
    {
        if (chestPrefab == null || cart == null || cabbage == null || repair == null || points == null) return;

        int count = Mathf.Max(chestCount, cart.requiredCabbage); // минимально нужное кол-во сундуков для капусты
        if (points.Length < count) return; // если нет достаточно места для сундуков

        for (int i = 0; i < points.Length; i++)
        {
            if (points[i] == null) return;
        }

        List<Transform> available = new List<Transform>(points); // свободные точки

        for (int i = 0; i < count; i++)
        {
            int random = Random.Range(0, available.Count);
            Transform point = available[random];
            available.RemoveAt(random);

            chest_script chest = Instantiate(chestPrefab, point.position, point.rotation);
            // содержимое - либо капуста обязательно (не набрали порог), либо случайно
            if (i < cart.requiredCabbage || Random.Range(0f, 100f) < cabbageChance)
                chest.SetItem(cabbage);
            else
                chest.SetItem(repair);
        }
    }
}
