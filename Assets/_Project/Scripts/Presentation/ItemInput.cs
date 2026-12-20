using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemInput : MonoBehaviour
{
    [SerializeField] private GridSpace space;
    [SerializeField] private BoardView boardView;
    [SerializeField] private InventoryView inventoryView;
    [SerializeField] private BoardInput boardInput;
    [SerializeField] private Image heldIcon;   // on the screen canvas, Raycast Target OFF
    [SerializeField] private Camera cam;

    private BoardState board;
    private LoadoutState loadout;
    private ItemSlotUI heldSlot;
    private int handledFrame = -1;

    public bool IsHolding => heldSlot != null;
    public bool HandledClickThisFrame => handledFrame == Time.frameCount;
    public event System.Action HeldChanged;
    public ItemDefinition HeldItem => IsHolding ? loadout.Get(heldSlot.Location) : null;

    public void Init(BoardState board, LoadoutState loadout)
    {
        this.board = board;
        this.loadout = loadout;
        if (cam == null) cam = Camera.main;

        boardView.SlotPressed += OnSlotPressed;
        inventoryView.SlotPressed += OnSlotPressed;
        heldIcon.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (boardView != null) boardView.SlotPressed -= OnSlotPressed;
        if (inventoryView != null) inventoryView.SlotPressed -= OnSlotPressed;
    }

    private void OnDisable() => Release();

    private void Update()
    {
        if (!IsHolding) return;

        heldIcon.transform.position = Input.mousePosition;

        if (!Input.GetMouseButtonDown(0)) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;   // slots handle their own clicks

        handledFrame = Time.frameCount;

        // Clicked the board: dropping on a unit equips into its first free slot
        if (space.TryGetCellUnderRay(cam.ScreenPointToRay(Input.mousePosition), out GridPos cell))
        {
            var unit = board.GetAt(cell);
            if (unit != null)
            {
                if (loadout.TryEquipFirstFree(heldSlot.Location, unit)) Release();
                else Debug.Log("No free item slots on that unit. Click one of its items to swap.");
                return;
            }
        }

        Release();   // clicked empty space: cancel, the item never left its slot
    }

    private void OnSlotPressed(ItemSlotUI slot, PointerEventData data)
    {
        if (data.button != PointerEventData.InputButton.Left) return;   // right click is for tooltips (next step)
        if (boardInput.IsHolding) return;                                // a unit is being carried

        handledFrame = Time.frameCount;

        if (!IsHolding)
        {
            var item = loadout.Get(slot.Location);
            if (item == null || loadout.Locked) return;
            PickUp(slot, item);
            return;
        }

        if (slot == heldSlot) { Release(); return; }   // clicking the same slot cancels

        if (loadout.Move(heldSlot.Location, slot.Location)) Release();
    }

    private void PickUp(ItemSlotUI slot, ItemDefinition item)
    {
        heldSlot = slot;
        slot.SetLifted(true);
        heldIcon.sprite = item.icon;
        heldIcon.gameObject.SetActive(true);
        heldIcon.transform.position = Input.mousePosition;
        HeldChanged?.Invoke();
    }

    private void Release()
    {
        if (heldSlot != null) heldSlot.SetLifted(false);
        heldSlot = null;
        if (heldIcon != null) heldIcon.gameObject.SetActive(false);
        HeldChanged?.Invoke();
    }
    public bool TrySellHeld(ShopState shop)
    {
        if (!IsHolding) return false;
        handledFrame = Time.frameCount;   // so BoardInput ignores this click
        if (!shop.TrySell(heldSlot.Location, out _)) return false;
        Release();
        return true;
    }
}