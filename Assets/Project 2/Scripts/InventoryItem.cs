
using UnityEngine;

[System.Serializable]
public class InventoryItem
{
    public string itemName;
    public Sprite itemIcon;
    public int quantity;

    public InventoryItem(string name, Sprite icon, int amount)
    {
        itemName = name;
        itemIcon = icon;
        quantity = amount;
    }
}
