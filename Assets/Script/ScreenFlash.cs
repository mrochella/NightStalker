using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ScreenFlash : MonoBehaviour
{
    public static ScreenFlash Instance;
    private Image img;

    void Awake() { Instance = this; img = GetComponent<Image>(); }

    public void TriggerFlash(Color color)
    {
        StartCoroutine(FlashRoutine(color));
    }

    IEnumerator FlashRoutine(Color color)
    {
        img.color = color;
        
        for (float a = 0.5f; a >= 0; a -= Time.deltaTime * 2)
        {
            img.color = new Color(color.r, color.g, color.b, a);
            yield return null;
        }
    }
}