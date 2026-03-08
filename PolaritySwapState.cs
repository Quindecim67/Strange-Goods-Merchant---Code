using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class PolaritySwapState : ICardState
{
    private Transform lastSlot, newSlot;

    public PolaritySwapState(Transform lastSlot, Transform newSlot)
    {
        this.lastSlot = lastSlot;
        this.newSlot = newSlot;
    }

    public void EnterState(CardController cardController) 
    {
        GameManager.instance.ToggleBlocker(true);

        cardController.ParentToSlot(newSlot);

        Sequence seq = DOTween.Sequence();

        seq.Append(cardController.transform.DOLocalMoveY(30f, 0.2f))
            .Append(cardController.transform.DORotate(new Vector3(0, -90, 0), 0.25f).OnComplete(() => cardController.back.SetActive(true)))
            .Append(cardController.transform.DORotate(new Vector3(0, -180, 0), 0.25f).OnComplete(() =>
            {
                foreach (GameObject cardContent in cardController.cardContents) cardContent.SetActive(!cardContent.activeInHierarchy);
                cardController.cardPolarity = cardController.cardPolarity == CardPolarity.Positive ? CardPolarity.Negative : CardPolarity.Positive;

                if (cardController.cardPolarity == CardPolarity.Positive) cardController.SetCardContentVisibility(0, 1);
                else cardController.SetCardContentVisibility(1, 0);
            }))
            .Append(cardController.transform.DORotate(new Vector3(0, -270, 0), 0.25f).OnComplete(() => cardController.back.SetActive(false)))
            .Append(cardController.transform.DORotate(new Vector3(0, -360, 0), 0.25f))
            .Append(cardController.transform.DOLocalMoveY(0f, 0.2f)).OnComplete(() =>
            {
                cardController.ParentToSlot(lastSlot);
                GameManager.instance.ToggleBlocker(false);
            });

        cardController.hasSwappedAttribute = true;

        cardController.SetCardState(new NormalState());
    }

    public void OnBeginDrag(CardController cardController) { }
    public void OnDrag(CardController cardController, PointerEventData pointerEventData) { }
    public void OnEndDrag(CardController cardController, PointerEventData pointerEventData) { }

}
