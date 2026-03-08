using UnityEngine;
using UnityEngine.EventSystems;

public interface ICardState
{
    void EnterState(CardController cardController);
    void OnBeginDrag(CardController cardController);
    void OnDrag(CardController cardController, PointerEventData pointerEventData);
    void OnEndDrag(CardController cardController, PointerEventData pointerEventData);
}
