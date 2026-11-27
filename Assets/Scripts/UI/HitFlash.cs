using System.Collections;
using UnityEngine;

public class HitFlash : MonoBehaviour
{
    public float flashTime = .08f;
    MaterialPropertyBlock block;

    void Awake() { block = new MaterialPropertyBlock(); }
    public void Play(SpriteRenderer picture) { StartCoroutine(Flash(picture)); }

    IEnumerator Flash(SpriteRenderer picture)
    {
        Set(picture, 1f);
        yield return new WaitForSeconds(flashTime);
        for (float amount = 1f; amount > 0f; amount -= Time.deltaTime * 20f)
        {
            if (!picture) yield break;
            Set(picture, amount);
            yield return null;
        }
        if (picture) Set(picture, 0f);
    }

    void Set(SpriteRenderer picture, float amount)
    {
        picture.GetPropertyBlock(block);
        block.SetFloat("_FlashAmount", amount);
        picture.SetPropertyBlock(block);
    }

    void OnDisable() { StopAllCoroutines(); }
}
