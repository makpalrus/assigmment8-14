using System.Collections;
using UnityEngine;

public class JuiceEffects : MonoBehaviour
{
    public bool effectsOn = true;
    public ParticleSystem hitFx, pickupFx, dustFx, deathFx, winFx, impactDustFx;
    public float dissolveTime = 1f;
    MaterialPropertyBlock propertyBlock;
    public HitFlash flash;
    public CameraShake shake;
    public HitStop hitStop;

    void Awake() { propertyBlock = new MaterialPropertyBlock(); }

    void Emit(ParticleSystem prefab, Vector3 point)
    {
        if (effectsOn) Instantiate(prefab, point, Quaternion.identity);
    }

    public void Land(Vector3 point) { Emit(dustFx, point + Vector3.down * .4f); }
    public void Jump(Vector3 point) { Land(point); }
    public void Pickup(Vector3 point) { Emit(pickupFx, point); }
    public void Win(Vector3 point) { Emit(winFx, point); }

    public void Hurt(SpriteRenderer picture, Vector3 point, bool died)
    {
        Impact(picture, point);
        if (died) Emit(deathFx, point);
    }

    public void BossHit(SpriteRenderer picture, Vector3 point, bool died)
    {
        Impact(picture, point);
        if (effectsOn)
        {
            Emit(impactDustFx, picture.transform.position + Vector3.up * .1f);
            StartCoroutine(Squash(picture.transform));
        }
        if (died) Emit(deathFx, picture.bounds.center);
    }

    public IEnumerator Dissolve(SpriteRenderer picture)
    {
        for (float elapsedTime = 0; elapsedTime < dissolveTime; elapsedTime += Time.deltaTime)
        {
            if (!picture) yield break;
            picture.GetPropertyBlock(propertyBlock);
            float dissolveAmount = 0f;
            if (effectsOn) dissolveAmount = elapsedTime / dissolveTime;
            propertyBlock.SetFloat("_Dissolve", dissolveAmount);
            picture.SetPropertyBlock(propertyBlock);
            yield return null;
        }
        if (picture) picture.enabled = false;
    }

    IEnumerator Squash(Transform target)
    {
        Vector3 scale = target.localScale;
        for (float elapsedTime = 0; elapsedTime < .24f; elapsedTime += Time.deltaTime)
        {
            if (!target) yield break;
            if (!effectsOn) break;
            float amount = Mathf.Cos(elapsedTime * 30f) * (1f - elapsedTime / .24f);
            target.localScale = Vector3.Scale(scale, new Vector3(1f + .24f * amount, 1f - .2f * amount, 1f));
            yield return null;
        }
        if (target) target.localScale = scale;
    }

    void Impact(SpriteRenderer picture, Vector3 point)
    {
        if (!effectsOn) return;
        Emit(hitFx, point);
        flash.Play(picture);
        shake.Play();
        hitStop.Freeze();
    }

    void OnDisable() { StopAllCoroutines(); }
}
