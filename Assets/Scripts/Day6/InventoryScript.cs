using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class InventoryScript : MonoBehaviour
{
    public GridLayoutGroup items;
    public GameObject itemPrefab;
    public int ItemCount = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (ItemCount < 0)
            ItemCount = 0;
            
        AddItems(ItemCount);
    }

    public void AddItem()
    {
        GameObject item = Instantiate(itemPrefab, items.transform);
        item.transform.localScale = Vector3.one;
    }

    public void AddItems(int count)
    {
        for (int i = 0; i < count; i++)
        {
            AddItem();
        }
    }

    public void ClearItems()
    {
        foreach (Transform child in items.transform)
        {
            Destroy(child.gameObject);
        }
    }
}
