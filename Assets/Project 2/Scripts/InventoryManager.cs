
using UnityEngine;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    public List<InventoryItem> items = new List<InventoryItem>();

    public InventoryUI inventoryUI;

    public Sprite potionIcon;
    public Sprite coinIcon;

    public void AddItem(string itemName, Sprite icon, int amount)
    {
        InventoryItem existingItem = items.Find(item => item.itemName == itemName);

        if (existingItem != null)
        {
            existingItem.quantity += amount;
        }
        else
        {
            items.Add(new InventoryItem(itemName, icon, amount));
        }

        inventoryUI.RefreshUI();
    }

    public void AddPotionForTesting()
    {
        AddItem("Health Potion", potionIcon, 1);
    }

    public void AddCoinForTesting()
    {
        AddItem("Gold Coin", coinIcon, 10);
    }

    public void RemoveItem(string itemName, int amount)
    {
        InventoryItem existingItem =
            items.Find(item => item.itemName == itemName);

        if (existingItem == null)
            return;

        existingItem.quantity -= amount;

        if (existingItem.quantity <= 0)
        {
            items.Remove(existingItem);
        }

        inventoryUI.RefreshUI();
    }
}
