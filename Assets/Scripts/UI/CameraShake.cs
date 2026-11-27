using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public Camera view;
    public float shakeTime = .2f, shakeStrength = .08f;
    Vector3 startPosition;

    void Awake() { startPosition = view.transform.localPosition; }

    public void Play()
    {
        StopAllCoroutines();
        StartCoroutine(Shake());
    }

    IEnumerator Shake()
    {
        for (float elapsed = 0f; elapsed < shakeTime; elapsed += Time.deltaTime)
        {
            if (Time.timeScale == 0f)
            {
                yield return null;
                continue;
            }
            float strength = 1f - elapsed / shakeTime;
            Vector3 offset = (Vector3)Random.insideUnitCircle * shakeStrength * strength * strength;
            view.transform.localPosition = startPosition + offset;
            yield return null;
        }
        view.transform.localPosition = startPosition;
    }

    void OnDisable()
    {
        StopAllCoroutines();
        if (view) view.transform.localPosition = startPosition;
    }
}
