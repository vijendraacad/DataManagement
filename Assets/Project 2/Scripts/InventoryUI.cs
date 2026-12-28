
using UnityEngine;
using System.Collections.Generic;

public class InventoryUI : MonoBehaviour
{
    public GameObject inventoryPanel;

    public Transform slotsParent;

    public InventorySlotUI slotPrefab;

    public InventoryManager inventoryManager;

    public int slotCount = 16;

    private List<InventorySlotUI> slots = new List<InventorySlotUI>();

    void Start()
    {
        CreateSlots();

        RefreshUI();
    }

    void CreateSlots()
    {
        for (int i = 0; i < slotCount; i++)
        {
            InventorySlotUI slot = Instantiate(slotPrefab, slotsParent);
            slots.Add(slot);
        }
    }

    public void RefreshUI()
    {
        for (int i = 0; i < slots.Count; i++)
        {
            if (i < inventoryManager.items.Count)
            {
                slots[i].SetItem(inventoryManager.items[i]);
            }
            else
            {
                slots[i].SetEmpty();
            }
        }
    }

    public void ToggleInventory()
    {
        inventoryPanel.SetActive(!inventoryPanel.activeSelf);
    }
}
