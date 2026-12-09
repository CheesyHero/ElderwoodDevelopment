
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UI_NewITemButton : ComponentLoader, IPointerEnterHandler, IPointerExitHandler
{
    public TextMeshProUGUI description;
    public Image backing;
    public Item lastItem = null;
    public Vector3 tooltipOffset = new(350, 0);

    public override void PassObject(object obj)
    {
        if (obj is Item item)
        {
            SetText(item.itemName);
            SetDescription(item.PrintShortTooltip());
            SetImageSprite(item.icon);
            SetImageColor(item.color);

            if (backing) backing.color = BattleConstants.GetBadgeColor(item.rarity);

            lastItem = item;
        }
    }

    public void SetDescription(string d)
    {
        if (description) description.text = d;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (lastItem == null) return;

        TooltipManager.OpenTooltip(lastItem.PrintToolTip(true), transform.position + tooltipOffset);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        TooltipManager.CloseTooltip();
    }

    private void OnDisable()
    {
        TooltipManager.CloseTooltip();
    }

    public void AddItemToInventory()
    {
        if (lastItem == null) return;
        GameManager.Player.inventory.AddItem(lastItem);
    }
}
