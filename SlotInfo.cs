using UnityEngine;

public enum SlotType
{
    Normal, TypeSwap, PolaritySwap, BalanceScale
}

public class SlotInfo : MonoBehaviour
{
    public SlotType slotType;
    public bool isOccupied;
}
