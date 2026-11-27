using UnityEngine;
using UnityEngine.EventSystems;

// Unity's EventSystem sends the same pointer events for a mouse and a finger.
internal sealed class SweetSwapPointer : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private SweetSwapGame game;
    private RectTransform boardArea;
    private int? activePointer;
    private Vector2 startPosition;
    private Vector2Int startCell;

    public void Setup(SweetSwapGame owner, RectTransform area)
    {
        game = owner;
        boardArea = area;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left
            || activePointer.HasValue || !game.CanUseBoard)
            return;

        startPosition = LocalPosition(eventData);
        startCell = CellAt(startPosition);
        if (SweetSwapBoard.Contains(startCell))
            activePointer = eventData.pointerId;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left
            || activePointer != eventData.pointerId)
            return;

        CancelGesture();
        Vector2 endPosition = LocalPosition(eventData);
        Vector2 movement = endPosition - startPosition;

        // Use board units, so a gesture is proportional to the candy size on any screen.
        if (movement.magnitude >= SweetSwapView.CellSize * 0.28f)
        {
            Vector2Int direction = Mathf.Abs(movement.x) >= Mathf.Abs(movement.y)
                ? new Vector2Int(movement.x > 0 ? 1 : -1, 0)
                : new Vector2Int(0, movement.y > 0 ? 1 : -1);
            game.TrySwap(startCell, startCell + direction);
        }
        else if (CellAt(endPosition) == startCell)
        {
            game.SelectCell(startCell);
        }
    }

    public void CancelGesture() => activePointer = null;

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
            CancelGesture();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
            CancelGesture();
    }

    private Vector2 LocalPosition(PointerEventData eventData)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            boardArea, eventData.position, eventData.pressEventCamera, out Vector2 local);
        return local;
    }

    private Vector2Int CellAt(Vector2 local)
    {
        // Convert center-relative UI coordinates into bottom-left-relative grid coordinates.
        return new Vector2Int(
            Mathf.FloorToInt((local.x - boardArea.rect.xMin) / SweetSwapView.CellSize),
            Mathf.FloorToInt((local.y - boardArea.rect.yMin) / SweetSwapView.CellSize));
    }
}
