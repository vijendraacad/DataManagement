using UnityEngine;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    // Singleton Instance
    public static InventoryManager Instance { get; private set; }

    public int maxSlots = 16;

    public List<InventoryItem> items = new List<InventoryItem>();

    public InventoryUI inventoryUI;

    public Sprite potionIcon;
    public Sprite coinIcon;
    public Sprite swordIcon;

    private void Awake()
    {
        // Check if an instance already exists

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Assign current object as Singleton

        Instance = this;

        InitializeInventory();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void InitializeInventory()
    {
        while (items.Count < maxSlots)
        {
            items.Add(null);
        }

        if (items.Count > maxSlots)
        {
            items.RemoveRange(
                maxSlots,
                items.Count - maxSlots
            );
        }
    }


    public void AddItem(string itemID, string itemName, Sprite icon, int amount)
    {
        if (amount <= 0)
            return;

        InventoryItem existingItem = items.Find(item => item != null && item.itemID == itemID);

        if (existingItem != null)
        {
            existingItem.quantity += amount;
        }
        else
        {
            int emptySlot = items.FindIndex(item => item == null);

            if (emptySlot == -1)
            {
                Debug.Log("Inventory is Full!");
                return;
            }

            items[emptySlot] = new InventoryItem(itemID, itemName, icon, amount);
        }

        if (inventoryUI != null)
        {
            inventoryUI.RefreshUI();
        }
    }


    public void AddPotion()
    {
        AddItem("health_potion", "Potion", potionIcon, 1);
    }

    public void AddCoin()
    {
        AddItem("gold_coin","Gold", coinIcon, 10);
    }

    public void AddSword()
    {
        AddItem("iron_sword", "Sword", swordIcon, 1);
    }


    public bool UseItem(string itemID, int amount)
    {
        // Check valid amount
        if (amount <= 0)
            return false;

        // Find item in inventory
        InventoryItem existingItem = items.Find(item => item != null && item.itemID == itemID);

        // Check whether item exists
        if (existingItem == null)
        {
            Debug.Log("Item not found!");
            return false;
        }

        // Check available quantity
        if (existingItem.quantity < amount)
        {
            Debug.Log("Not enough items!");
            return false;
        }

        // Decrease quantity
        existingItem.quantity -= amount;

        // Remove item if quantity becomes zero
        if (existingItem.quantity == 0)
        {
            int index = items.IndexOf(existingItem);
            items[index] = null;
            Debug.Log("Item removed from inventory!");
        }

        // Refresh inventory UI
        if (inventoryUI != null)
        {
            inventoryUI.RefreshUI();
        }

        Debug.Log(itemID + " used: " + amount);

        return true;
    }
}
