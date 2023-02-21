using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonRaycastFix : MonoBehaviour
{
    public Image image;

    private void Start()
    {
        image.alphaHitTestMinimumThreshold = 0.5f;
    }

    public void ToggleHover(bool state)
    {
        Color targetColor = state ? new Color(1f, 1f, 0f, 1f) : new Color(1f, 1f, 1f, 1f);
        image.color = targetColor;
    }
}
