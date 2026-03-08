
using UnityEngine.EventSystems;

public class UseCardState : ICardState
{
    private BalanceScaleSlot balanceScaleSlot;

    public UseCardState(BalanceScaleSlot balanceScaleSlot)
    {
        this.balanceScaleSlot = balanceScaleSlot;
    }

    public void EnterState(CardController cardController)
    {
        GameManager.instance.ToggleBlocker(true);

        IBalanceScaleSlotCommand command = new UpdateBalanceScaleSlotCommand(balanceScaleSlot, cardController.cardPolarity, cardController.number);
        command.Execute();

        GameManager.instance.cardPool.ReleaseCard(cardController.gameObject);
        GameManager.instance.SpawnCards();

        //end game if finish all cards in hand
        GameManager.instance.cardsInHand--;

        if (GameManager.instance.cardsInHand == 0)
            GameManager.instance.EndGame();

        GameManager.instance.ToggleBlocker(false);
    }

    public void OnBeginDrag(CardController cardController) { }
    public void OnDrag(CardController cardController, PointerEventData pointerEventData) { }
    public void OnEndDrag(CardController cardController, PointerEventData pointerEventData) { }

}
