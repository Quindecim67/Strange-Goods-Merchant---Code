using DG.Tweening;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum CardType
{
    Left, Right
}

public enum CardPolarity
{
    Positive, Negative
}

public class CardController : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public RectTransform rectTransform { get; private set; }
    public Canvas canvas { get; private set; }
    public CanvasGroup canvasGroup { get; private set; }
    public Image image { get; private set; }
    public GameObject back { get; private set; }
    public CardType cardType { get; set; }
    public CardPolarity cardPolarity { get; set; }
    public int number { get; private set; }
    public bool hasSwappedAttribute { get; set; }

    public ICardState state;
    public GameObject[] cardContents;

    [SerializeField] private TMP_Text[] texts;
    private Vector3 originalPos;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        canvasGroup = GetComponent<CanvasGroup>();
        image = GetComponent<Image>();
        back = transform.Find("Back").gameObject;
    }

    public void InitializeCard(CardType type, CardPolarity polarity, int num)
    {
        hasSwappedAttribute = false;
        cardType = type;
        cardPolarity = polarity;
        number = num;

        image.color = cardType == CardType.Left ? GameManager.instance.color1 : GameManager.instance.color2;

        foreach (var text in texts) text.text = num.ToString();

        if (polarity == CardPolarity.Positive)
        {
            SetCardContentVisibility(0, 1);
        }
        else
        {
            SetCardContentVisibility(1, 0);
        }

        SetCardState(new NormalState());
    }

    public void StoreOriginalPosition()
    {
        originalPos = rectTransform.anchoredPosition;
    }

    public void ReturnToOriginalPosition()
    {
        rectTransform.anchoredPosition = originalPos;
    }

    public void SetCardState(ICardState newState)
    {
        state = newState;
    }

    public void ParentToSlot(Transform parent)
    {
        transform.parent.GetComponent<SlotInfo>().isOccupied = false;
        parent.GetComponent<SlotInfo>().isOccupied = true;
        transform.SetParent(parent);
        rectTransform.anchoredPosition = Vector3.zero;
    }

    public void SetCardContentVisibility(int trueIndex, int falseIndex)
    {
        cardContents[trueIndex].SetActive(true);
        cardContents[falseIndex].SetActive(false);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        AudioManager.instance.Card();
        state.OnBeginDrag(this);
    }

    public void OnDrag(PointerEventData eventData)
    {
        state.OnDrag(this, eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        AudioManager.instance.Card();
        state.OnEndDrag(this, eventData);
    }
}
