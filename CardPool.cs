using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using DG.Tweening;

public class CardPool : MonoBehaviour
{
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private Transform cardSpawnPos;

    [SerializeField] private int defaultAmount;
    [SerializeField] private int maxAmount;

    private ObjectPool<GameObject> cardPool;

    private void Awake()
    {
        cardPool = new ObjectPool<GameObject>
        (
            CreateCard,
            OnGetFromPool,
            OnReturnToPool,
            DestroyCard,
            true,
            defaultAmount,
            maxAmount
        );
    }

    #region public methods
    public void Prewarm(int amount)
    {
        List<GameObject> newCard = new List<GameObject>();

        for (int i = 0; i < amount; i++)
        {
            GameObject card = cardPool.Get();
            newCard.Add(card);
        }

        foreach (GameObject card in newCard) cardPool.Release(card);
    }

    public GameObject GetCard()
    {
        GameObject card = cardPool.Get();

        foreach (Transform cardHolder in GameManager.instance.cardHolders)
        {
            SlotInfo slotInfo = cardHolder.GetComponent<SlotInfo>();

            if (!slotInfo.isOccupied)
            {
                slotInfo.isOccupied = true;
                card.transform.SetParent(cardHolder);

                CardType cardType = Random.Range(0, 2) == 0 ? CardType.Left : CardType.Right;
                Color color = Random.Range(0, 2) == 0 ? GameManager.instance.color1 : GameManager.instance.color2;
                CardPolarity polarity = Random.Range(0, 2) == 0 ? CardPolarity.Positive : CardPolarity.Negative;
                int num = GameManager.instance.cardNumbers[0];
                GameManager.instance.cardNumbers.RemoveAt(0);

                card.GetComponent<CardController>().InitializeCard(cardType, polarity, num);

                break;
            }
        }

        return card;
    }

    public void ReleaseCard(GameObject card)
    {
        card.transform.parent.GetComponent<SlotInfo>().isOccupied = false;
        cardPool.Release(card);
    }
    #endregion

    #region private methods
    private GameObject CreateCard()
    {
        GameObject card = Instantiate(cardPrefab, cardSpawnPos);

        return card;
    }

    private void OnGetFromPool(GameObject card)
    {
        card.SetActive(true);
    }

    private void OnReturnToPool(GameObject card)
    {
        card.transform.SetParent(cardSpawnPos, false);
        card.transform.localPosition = Vector3.zero;
        card.SetActive(false);
    }

    private void DestroyCard(GameObject card)
    {
        Destroy(card);
    }
    #endregion
}
