using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class BouncyButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public float pressScale = 0.88f;
    public float pressTime = 0.08f;
    public float bounceTime = 0.5f;

    Vector3 baseScale;
    Coroutine routine;

    void Awake() { baseScale = transform.localScale; }
    void OnEnable() { transform.localScale = baseScale; }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
        Play(Press());
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Play(Bounce());
    }

    void Play(IEnumerator r)
    {
        if (!gameObject.activeInHierarchy) return;
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(r);
    }

    IEnumerator Press()
    {
        Vector3 start = transform.localScale;
        Vector3 target = baseScale * pressScale;
        float t = 0;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / pressTime;
            transform.localScale = Vector3.Lerp(start, target, Mathf.Clamp01(t));
            yield return null;
        }
    }

    IEnumerator Bounce()
    {
        Vector3 start = transform.localScale;
        float t = 0;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / bounceTime;
            float e = ElasticOut(Mathf.Clamp01(t));
            transform.localScale = Vector3.LerpUnclamped(start, baseScale, e);
            yield return null;
        }
        transform.localScale = baseScale;
    }

    static float ElasticOut(float x)
    {
        if (x <= 0f) return 0f;
        if (x >= 1f) return 1f;
        const float c4 = (2f * Mathf.PI) / 3f;
        return Mathf.Pow(2f, -10f * x) * Mathf.Sin((x * 10f - 0.75f) * c4) + 1f;
    }
}