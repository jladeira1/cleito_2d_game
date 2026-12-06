using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake instance;

    private Vector3 startPos;
    private Coroutine current;

    void Awake()
    {
        instance = this;
    }

    public void Shake(float duration, float magnitude)
    {
        if (current != null) StopCoroutine(current);
        else startPos = transform.localPosition;

        current = StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float strength = magnitude * (1f - elapsed / duration);
            Vector2 offset = Random.insideUnitCircle * strength;
            transform.localPosition = startPos + new Vector3(offset.x, offset.y, 0f);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = startPos;
        current = null;
    }
}