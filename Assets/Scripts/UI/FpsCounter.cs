using TMPro;
using UnityEngine;

public class FpsCounter : MonoBehaviour
{
    public TMP_Text label;
    float timer;
    int frames;

    void Awake() { Application.targetFrameRate = 60; }

    void Update()
    {
        frames++;
        timer += Time.unscaledDeltaTime;
        if (timer < .5f) return;
        if (label) label.text = Mathf.RoundToInt(frames / timer) + " FPS";
        frames = 0;
        timer = 0f;
    }
}
