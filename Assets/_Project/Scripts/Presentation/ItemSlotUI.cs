using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// One slot on screen: used by both the inventory and the slots above units
public class ItemSlotUI : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image icon;
    [SerializeField] private float liftedAlpha = 0.35f;

    public ItemLocation Location { get; private set; }
    public event Action<ItemSlotUI, PointerEventData> Pressed;
    public event Action<ItemSlotUI, bool> HoverChanged;   // true = entered, false = exited

    public void Bind(ItemLocation location) => Location = location;

    public void SetItem(ItemDefinition item)
    {
        icon.enabled = item != null;
        icon.sprite = item != null ? item.icon : null;   // no sprite shows a white square as a placeholder
    }

    // Dims the icon while the item is being carried
    public void SetLifted(bool lifted)
    {
        var c = icon.color;
        c.a = lifted ? liftedAlpha : 1f;
        icon.color = c;
    }

    // The slot's rectangle in screen pixels, whether it lives on an overlay or a world-space canvas
    public Rect GetScreenRect()
    {
        var rt = (RectTransform)transform;
        var corners = new Vector3[4];
        rt.GetWorldCorners(corners);

        var canvas = GetComponentInParent<Canvas>();
        Camera cam = (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay) ? canvas.worldCamera : null;

        Vector2 min = RectTransformUtility.WorldToScreenPoint(cam, corners[0]);
        Vector2 max = RectTransformUtility.WorldToScreenPoint(cam, corners[2]);
        return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
    }

    public void OnPointerDown(PointerEventData eventData) => Pressed?.Invoke(this, eventData);
    public void OnPointerEnter(PointerEventData eventData) => HoverChanged?.Invoke(this, true);
    public void OnPointerExit(PointerEventData eventData) => HoverChanged?.Invoke(this, false);
}