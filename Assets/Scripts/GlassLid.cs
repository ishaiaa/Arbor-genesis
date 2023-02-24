using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlassLid : MonoBehaviour
{
    float time = 0f;
    public RectTransform lid;

    PositionConfig closed = new PositionConfig(new Vector2(0, 0), new Vector2(0,0), new Vector2(1, 1));
    PositionConfig open = new PositionConfig(new Vector2(0, 0), new Vector2(0,1), new Vector2(1, 2));

    bool state = false;

    public void ToggleHover(bool isHovering)
    {
        state = isHovering;
    }

    public void UpdatePosition(float time)
    {
        lid.anchorMin = Vector2.Lerp(closed.anchorMin, open.anchorMin, time);
        lid.anchorMax = Vector2.Lerp(closed.anchorMax, open.anchorMax, time);
    }

    private void Update()
    {
        if(state && time < 1f)
        {
            time += Time.deltaTime * 6;
            UpdatePosition(time);
            return;
        }
        if(!state && time > 0f)
        {
            time -= Time.deltaTime * 6;
            UpdatePosition(time);
            return;
        }
    }
}
