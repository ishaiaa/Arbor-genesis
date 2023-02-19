using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TitleBanner : MonoBehaviour
{
    public RectTransform banner;
    public Text bannerText;

    Vector2 hidden = new Vector2(0f, 200f);
    Vector2 shown = new Vector2(0f, 50f);

    float time = 1f;
    float duration = 4f;

    public void CallToast(string text, float animationDuration)
    {
        if (Mathf.Sin(time * 3.14f) * duration * 2f < 1f)
        {
            time = 0f;
            duration = animationDuration;
        }
        else
        {
            time = 3.14f / (6 * duration);
        }

        bannerText.text = text;
    }

    void Update()
    {
        if(time < 1f)
        {
            time += Time.deltaTime / duration;

            banner.anchoredPosition = Vector2.Lerp(hidden, shown, Mathf.Sin(time * 3.14f) * duration * 2f);
        }
    }
}
