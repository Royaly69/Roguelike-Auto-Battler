using UnityEngine;
using UnityEngine.EventSystems;

public class BoardInput : MonoBehaviour
{
    [SerializeField] private GridSpace space;
    [SerializeField] private BoardView view;
    [SerializeField] private Camera cam;
    [SerializeField] private ItemInput itemInput;
    public bool IsHolding => selected.HasValue;
    private BoardState board;
    private GridPos? selected;

    public void Init(BoardState board)
    {
        this.board = board;
        if (cam == null) cam = Camera.main;
    }

    private void OnDisable() => Deselect();

    private void Update()
    {
        if (board == null) return;

        if (Input.GetMouseButtonDown(0)) HandleClick();
        if (selected.HasValue) UpdateHeld();
    }

    private void HandleClick()
    {
        if (itemInput != null && (itemInput.IsHolding || itemInput.HandledClickThisFrame)) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;   // clicked UI
        if (!space.TryGetCellUnderRay(cam.ScreenPointToRay(Input.mousePosition), out GridPos cell)) return;

        if (!board.IsValidCell(cell)) { Deselect(); return; }

        if (!selected.HasValue)
        {
            if (board.GetAt(cell) != null) Select(cell);
            return;
        }

        if (cell.Equals(selected.Value)) { Deselect(); return; }

        if (board.Move(selected.Value, cell)) Deselect();
        else Debug.Log("Can't place there: deploy cap reached");
    }

    private void UpdateHeld()
    {
        if (space.TryGetFloorPoint(cam.ScreenPointToRay(Input.mousePosition), out Vector3 point))
            view.SetHeldPosition(point);
    }

    private void Select(GridPos cell)
    {
        selected = cell;
        view.SetSelection(cell);
    }

    private void Deselect()
    {
        if (!selected.HasValue) return;
        selected = null;
        if (view != null) view.SetSelection(null);
    }
}