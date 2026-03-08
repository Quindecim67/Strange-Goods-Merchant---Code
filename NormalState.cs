using UnityEngine;
using UnityEngine.EventSystems;

public class NormalState : ICardState
{
    public void EnterState(CardController cardController) { }
    public void OnBeginDrag(CardController cardController) 
    {
        cardController.canvasGroup.blocksRaycasts = false;
        cardController.StoreOriginalPosition();
    }

    public void OnDrag(CardController cardController, PointerEventData pointerEventData) 
    {
        cardController.rectTransform.anchoredPosition += pointerEventData.delta / cardController.canvas.scaleFactor;
    }

    public void OnEndDrag(CardController cardController, PointerEventData pointerEventData) 
    {
        cardController.canvasGroup.blocksRaycasts = true;

        BoxCollider2D boxCollider = cardController.GetComponent<BoxCollider2D>();
        Collider2D[] hits = Physics2D.OverlapBoxAll(boxCollider.bounds.center, boxCollider.bounds.size, 0);
        
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("CardSlot"))
            {
                SlotInfo slotInfo = hit.GetComponent<SlotInfo>();

                if (slotInfo.isOccupied)
                    cardController.ReturnToOriginalPosition();
                else
                {
                    switch (slotInfo.slotType)
                    {
                        case SlotType.BalanceScale:
                            BalanceScaleSlot balanceScale = hit.GetComponent<BalanceScaleSlot>();
                            if (cardController.cardType == balanceScale.matchingCardType)
                            {
                                cardController.SetCardState(new UseCardState(balanceScale));
                                cardController.state.EnterState(cardController);
                            }
                            else cardController.ReturnToOriginalPosition();
                            break;

                        case SlotType.TypeSwap:
                            if (!cardController.hasSwappedAttribute)
                            {
                                cardController.SetCardState(new TypeSwapState(cardController.transform.parent, slotInfo.transform));
                                cardController.state.EnterState(cardController);
                            }
                            else cardController.ReturnToOriginalPosition();
                            break;

                        case SlotType.PolaritySwap:
                            if (!cardController.hasSwappedAttribute)
                            {
                                cardController.SetCardState(new PolaritySwapState(cardController.transform.parent, slotInfo.transform));
                                cardController.state.EnterState(cardController);
                            }
                            else cardController.ReturnToOriginalPosition();
                            break;

                        default:
                            cardController.ParentToSlot(pointerEventData.pointerEnter.transform);
                            GameManager.instance.SpawnCards();
                            break;
                    }
                }

                return;
            }
        }

        cardController.ReturnToOriginalPosition();
    }
}
