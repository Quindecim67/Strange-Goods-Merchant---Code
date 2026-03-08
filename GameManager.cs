using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public static class GameData
{
    public static bool hasDoneTutorial = false;
}

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }

    public event Action OnClearGame;
    public event Action OnStartTutorial;
    public event Action<int, int> OnInitializeGame;
    public event Action OnBalanceScaleValueChanged;
    public event Action OnEndGame;

    public GameObject blocker;
    public TMP_Text cardAmountText;

    public Transform[] cardHolders;
    public CardPool cardPool;

    public Color color1;
    public Color color2;

    public List<int> cardNumbers = new List<int>();
    public int cardsInHand;

    private void Awake()
    {
        if (instance == null) instance = this;
    }

    private void Start()
    {
        cardPool.Prewarm(3);

        if (GameData.hasDoneTutorial)
            InitializeGame();
        else
            OnStartTutorial?.Invoke();
    }

    public void ToggleBlocker(bool visible)
    {
        blocker.SetActive(visible);
    }

    public void InitializeGame()
    {
        ClearGame();

        cardsInHand = 20;
        cardNumbers = new List<int>();

        //add numbers into list
        for (int i = 0; i < 2; i++)
            for (int j = 1; j < 6; j++)
                cardNumbers.Add(j);

        for (int i = 0; i < 10; i++)
            cardNumbers.Add(UnityEngine.Random.Range(1, 6));

        //shuffle
        for (int i = 0; i < cardNumbers.Count; i++)
        {
            int rand = UnityEngine.Random.Range(i, cardNumbers.Count);
            (cardNumbers[i], cardNumbers[rand]) = (cardNumbers[rand], cardNumbers[i]);
        }

        //sum up and initialize balance scale weight
        int sum = 0;
        foreach (int num in cardNumbers) sum += num;

        int leftSide = UnityEngine.Random.Range(10, 21);
        int offset = UnityEngine.Random.Range(1, sum);

        //check if offset is even, if not, check if offset is smaller than sum, if yes +1, else -1
        offset = (sum - offset) % 2 == 0 ? offset : offset < sum ? offset + 1 : offset - 1;

        //assign right side value, randomize to be larger or smaller than left side value
        int rightSide = leftSide <= offset ? leftSide + offset : UnityEngine.Random.Range(0, 2) == 0 ? leftSide + offset : leftSide - offset;

        OnInitializeGame?.Invoke(leftSide, rightSide);
        cardAmountText.text = cardNumbers.Count.ToString();
    }

    public void SpawnCards()
    {
        //spawn cards if all card holders are empty
        bool allCardHoldersAreEmpty = true;

        foreach (var cardHolder in cardHolders)
        {
            if (cardHolder.GetComponent<SlotInfo>().isOccupied)
            {
                allCardHoldersAreEmpty = false;
                break;
            }
        }

        //check if all card holders are empty and cards left in the list before spawning
        int cardToDraw = 0;

        if (allCardHoldersAreEmpty)
            for (int i = 0; i < cardHolders.Length; i++)
                if (cardNumbers.Count >= 3)
                    cardToDraw = 3;
                else
                    cardToDraw = cardNumbers.Count;

        if (cardToDraw > 0) StartCoroutine(DrawCardAnimation(cardToDraw));
    }

    public void UpdateBalanceScale()
    {
        OnBalanceScaleValueChanged?.Invoke();
    }

    public void EndGame()
    {
        OnEndGame?.Invoke();
    }

    private void ClearGame()
    {
        OnClearGame?.Invoke();

        SlotInfo[] slots = FindObjectsByType<SlotInfo>(FindObjectsSortMode.None);

        foreach (SlotInfo slot in slots)
            if (slot.isOccupied)
            {
                slot.isOccupied = false;
                cardPool.ReleaseCard(slot.transform.GetChild(0).gameObject);
            }
                

        cardsInHand = 0;
        cardNumbers.Clear();
    }

    private IEnumerator DrawCardAnimation(int cardToDraw)
    {
        ToggleBlocker(true);

        AudioManager.instance.DrawCard();

        GameObject card = cardPool.GetCard();
        cardAmountText.text = cardNumbers.Count.ToString();

        CardController cc = card.GetComponent<CardController>();
        cc.back.SetActive(true);
        card.transform.rotation = Quaternion.Euler(0, 180, 0);

        Sequence seq = DOTween.Sequence();

        seq.Append(card.transform.DOLocalMove(Vector3.zero, 0.5f))
            .Join(card.transform.DORotate(new Vector3(0, 90, 0), 0.25f).OnComplete(() =>
            {
                cc.back.SetActive(false);
                card.transform.DORotate(new Vector3(0, 0, 0), 0.25f);
            }));

        yield return seq.WaitForCompletion();

        cardToDraw--;

        if (cardToDraw > 0) StartCoroutine(DrawCardAnimation(cardToDraw));

        ToggleBlocker(false);
    }
}
