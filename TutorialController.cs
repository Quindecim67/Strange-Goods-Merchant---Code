using DG.Tweening;
using TMPro;
using UnityEngine;

public class TutorialController : MonoBehaviour
{
    [SerializeField] private GameObject tutorialPage;
    [SerializeField] private GameObject tutorialCard;
    [SerializeField] private GameObject cardSlotsHint;
    [SerializeField] private GameObject additionalCardSlotsHint;
    [SerializeField] private RectTransform tutorialFrame;
    [SerializeField] private TMP_Text tutorialText;

    private int currentIndex;
    private string[] tutorialContents = 
    {
        "Yo-ho-ho! Welcome to my store! Let me show you how to play the game!",
        "Your deck contains 20 cards, each valued between 1 and 5. Use them to bring the scale into balance.",
        "This is a positive polarity card, it adds weight to the scale.",
        "This is a negative polarity card, it removes weight from the scale.",
        "Blue cards go on the left side of the scale, and red cards go on the right side.",
        "You can change either the color or the polarity of each card once.",
        "To play a card, simply drag and drop it onto the scale.",
        "These slots can hold up to 3 cards. They will refill once all of them are empty.",
        "You can also place cards in these additional slots.",
        "That’s the basics! You’re all set to start playing. Yo-ho-ho, good luck!"
    };

    private void OnEnable()
    {
        GameManager.instance.OnStartTutorial += StartTutorial;
    }

    private void OnDisable()
    {
        GameManager.instance.OnStartTutorial -= StartTutorial;
    }

    private void StartTutorial()
    {
        tutorialPage.SetActive(true);

        //animate
        tutorialFrame.transform.localScale = Vector3.zero;
        tutorialFrame.transform.DOScale(Vector3.one * 1.1f, 0.5f).OnComplete(() =>
            tutorialFrame.transform.DOScale(Vector3.one, 0.1f));

        UpdateTutorialContent();
    }

    private void UpdateTutorialContent()
    {
        if (currentIndex > tutorialContents.Length) return;

        if (currentIndex == tutorialContents.Length)
        {
            GameData.hasDoneTutorial = true;
            tutorialPage.SetActive(false);
            GameManager.instance.InitializeGame();
            return;
        }

        tutorialText.text = tutorialContents[currentIndex];
        tutorialFrame.sizeDelta = new Vector2(tutorialFrame.sizeDelta.x, tutorialText.preferredHeight + 100);

        switch (currentIndex)
        {
            case 2:
                tutorialCard.SetActive(true);
                tutorialCard.transform.Find("Content/Positive").gameObject.SetActive(true);
                break;

            case 3:
                tutorialCard.SetActive(true);
                tutorialCard.transform.Find("Content/Positive").gameObject.SetActive(false);
                tutorialCard.transform.Find("Content/Negative").gameObject.SetActive(true);
                break;

            case 7:
                cardSlotsHint.SetActive(true);
                break;

            case 8:
                cardSlotsHint.SetActive(false);
                additionalCardSlotsHint.SetActive(true);
                break;

            default:
                tutorialCard.SetActive(false);
                cardSlotsHint.SetActive(false);
                additionalCardSlotsHint.SetActive(false);
                break;
        }

        currentIndex++;
    }

    public void OnTapToContinue()
    {
        UpdateTutorialContent();
    }
}
