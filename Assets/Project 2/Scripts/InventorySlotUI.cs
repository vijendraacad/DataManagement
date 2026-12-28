
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventorySlotUI : MonoBehaviour
{
    public Image itemIcon;
    public TMP_Text quantityText;

    public void SetItem(InventoryItem item)
    {
        itemIcon.sprite = item.itemIcon;
        itemIcon.enabled = item.itemIcon != null;

        quantityText.text = item.quantity.ToString();
    }

    public void SetEmpty()
    {
        itemIcon.sprite = null;
        itemIcon.enabled = false;

        quantityText.text = "";
    }
}
