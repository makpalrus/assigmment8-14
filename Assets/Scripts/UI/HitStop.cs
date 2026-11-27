using System.Collections;
using UnityEngine;

public class HitStop : MonoBehaviour
{
    public GameUI ui;
    public float freezeTime = .05f;
    bool frozen;

    public void Freeze()
    {
        if (frozen) return;
        if (Time.timeScale <= 0f) return;
        StartCoroutine(FreezeRoutine());
    }

    IEnumerator FreezeRoutine()
    {
        frozen = true;
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(freezeTime);
        if (ui && ui.IsPlaying) Time.timeScale = 1f;
        frozen = false;
    }

    void OnDisable()
    {
        StopAllCoroutines();
        if (frozen && (!ui || ui.IsPlaying)) Time.timeScale = 1f;
        frozen = false;
    }
}
