using UnityEngine;

[System.Serializable]
public class InventoryItem
{
    public string itemID;
    public string itemName;
    public Sprite itemIcon;
    public int quantity;

    public InventoryItem(string id, string name, Sprite icon, int amount)
    {
        itemID = id;
        itemName = name;
        itemIcon = icon;
        quantity = amount;
    }
}
