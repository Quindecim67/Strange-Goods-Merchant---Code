using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager instance { get; private set; }

    [SerializeField] private AudioClip card;
    [SerializeField] private AudioClip drawCard;
    [SerializeField] private AudioClip buttonClick;

    private AudioSource audioSource;

    private void Awake()
    {
        if (instance == null) instance = this;
    }

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void Card()
    {
        audioSource.PlayOneShot(card);
    }

    public void DrawCard()
    {
        audioSource?.PlayOneShot(drawCard);
    }

    public void ButtonClick()
    {
        audioSource.PlayOneShot(buttonClick);
    }
}
