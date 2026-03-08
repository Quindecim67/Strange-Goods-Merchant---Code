using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BalanceScale : MonoBehaviour
{
    [SerializeField] private RectTransform endingFrame;
    [SerializeField] private TMP_Text endingText;

    [Space(15)]
    [SerializeField] private Transform[] plates;
    [SerializeField] private Transform stick;
    [SerializeField] private BalanceScaleSlot leftSlot, rightSlot;

    private bool hasFinishedInitialization;

    private string[] ending =
    {
        "Yo-ho-ho! Well done, matey! Ready for the next challenge?",
        "Yo-ho-ho! The scale's still off. Come back and get it right for the next time!"
    };

    private void OnEnable()
    {
        GameManager.instance.OnClearGame += ResetHasFinishedInitialization;
        GameManager.instance.OnBalanceScaleValueChanged += InvokeRotate;
        GameManager.instance.OnEndGame += CheckResult;
    }

    private void OnDisable()
    {
        GameManager.instance.OnClearGame -= ResetHasFinishedInitialization;
        GameManager.instance.OnBalanceScaleValueChanged -= InvokeRotate;
        GameManager.instance.OnEndGame -= CheckResult;
    }

    private void InvokeRotate()
    {
        Invoke("Rotate", 0.1f);
    }

    private void Rotate()
    {
        int rotValue = leftSlot.number - rightSlot.number;

        Sequence seq = DOTween.Sequence();

        seq.Append(stick.DOLocalRotate(new Vector3(0f, 0f, rotValue), 0.5f))
            .Append(stick.DOLocalRotate(new Vector3(0f, 0f, rotValue > 0 ? rotValue + 0.5f : rotValue - 0.5f), 0.25f))
            .Append(stick.DOLocalRotate(new Vector3(0f, 0f, rotValue), 0.5f).OnComplete(() =>
            {
                if (!hasFinishedInitialization)
                {
                    GameManager.instance.SpawnCards();
                    hasFinishedInitialization = true;
                }
            }));

        foreach (Transform plate in plates) 
            plate.localRotation = Quaternion.Euler(0f, 0f, -rotValue);
    }

    private void ResetHasFinishedInitialization()
    {
        hasFinishedInitialization = false;
    }

    private void CheckResult()
    {
        if (leftSlot.number == rightSlot.number)
            UpdateEndingContent(true);
        else
            UpdateEndingContent(false);
    }

    private void UpdateEndingContent(bool success)
    {
        endingFrame.gameObject.SetActive(true);
        endingText.text = success ? ending[0] : ending[1];
        endingFrame.sizeDelta = new Vector2(endingFrame.sizeDelta.x, endingText.preferredHeight + 100);

        //animate
        endingFrame.transform.localScale = Vector3.zero;
        endingFrame.transform.DOScale(Vector3.one * 1.1f, 0.5f).OnComplete(() =>
            endingFrame.transform.DOScale(Vector3.one, 0.1f));

        Invoke("BackToMainMenu", 2f);
    }

    private void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
