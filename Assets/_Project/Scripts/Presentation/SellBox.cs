using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

// A UI panel (needs an Image with Raycast Target on). Click it while holding an item to sell that item
public class SellBox : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private TMP_Text label;
    [SerializeField] private string idleText = "Sell box";

    private ShopState shop;
    private ItemInput input;

    public void Init(ShopState shop, ItemInput input)
    {
        this.shop = shop;
        this.input = input;
        input.HeldChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        if (input != null) input.HeldChanged -= Refresh;
    }

    public void OnPointerClick(PointerEventData data)
    {
        if (data.button != PointerEventData.InputButton.Left) return;
        input.TrySellHeld(shop);
    }

    private void Refresh()
    {
        if (label == null) return;
        var item = input.HeldItem;
        label.text = item != null ? $"Sell for {shop.SellValue(item)} gold" : idleText;
    }
}
