public interface IBalanceScaleSlotCommand
{
    void Execute();
}

public class UpdateBalanceScaleSlotCommand : IBalanceScaleSlotCommand
{
    private BalanceScaleSlot balanceScaleSlot;
    private CardPolarity polarity;
    private int number;

    public UpdateBalanceScaleSlotCommand(BalanceScaleSlot balanceScaleSlot, CardPolarity polarity, int number)
    {
        this.balanceScaleSlot = balanceScaleSlot;
        this.polarity = polarity;
        this.number = number;
    }

    public void Execute()
    {
        balanceScaleSlot.UpdateBalanceScaleValue(polarity, number);
    }
}
