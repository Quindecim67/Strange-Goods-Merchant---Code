using UnityEngine;
using TMPro;

public class BalanceScaleSlot : MonoBehaviour
{
    public CardType matchingCardType;
    public int number { get; private set; }
    [SerializeField] private TMP_Text numberText;

    private void OnEnable()
    {
        GameManager.instance.OnInitializeGame += InitializeBalanceScaleValue;
    }

    private void OnDisable()
    {
        GameManager.instance.OnInitializeGame -= InitializeBalanceScaleValue;
    }

    public void UpdateBalanceScaleValue(CardPolarity polarity, int num)
    {
        number += polarity == CardPolarity.Positive ? num : -num;
        number = Mathf.Max(number, 0); //clamp to 0
        numberText.text = number.ToString();

        GameManager.instance.UpdateBalanceScale();
    }

    public void InitializeBalanceScaleValue(int leftSide, int rightSide)
    {
        if (matchingCardType == CardType.Left)
        {
            number = leftSide;
            numberText.text = number.ToString();
        }
        else
        {
            number = rightSide;
            numberText.text = number.ToString();
            GameManager.instance.UpdateBalanceScale();
        }
    }
}
