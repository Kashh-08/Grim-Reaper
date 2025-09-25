using UnityEngine;
using UnityEngine.UI;


[RequireComponent(typeof(Button))]
public class Buttonsound : MonoBehaviour
{
    public AudioClip clickSound;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GameObject.Find("UIClickAudio")?.GetComponent<AudioSource>();

        if (audioSource == null)
        {
            Debug.LogWarning("UIClickAudio AudioSource not found!");
        }

        GetComponent<Button>().onClick.AddListener(PlayClick);
    }

    void PlayClick()
    {
        if (audioSource != null && clickSound != null)
            audioSource.PlayOneShot(clickSound);
    }
}
