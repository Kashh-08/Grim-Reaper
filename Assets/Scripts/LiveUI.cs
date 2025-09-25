using UnityEngine;
using UnityEngine.UI;

public class LiveUI : MonoBehaviour
{
    public Image heart1;
    public Image heart2;
    

    public void UpdateHearts(int lives)
    {
        heart1.enabled = lives >= 1;
        heart2.enabled = lives >= 2;
    }
}
