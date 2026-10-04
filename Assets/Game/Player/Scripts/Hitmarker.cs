using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class HitMarker : MonoBehaviour
{
    [SerializeField] private float showTime = 0.05f;
    [SerializeField] private float fadeTime = 0.1f;

    private CanvasGroup _group;
    private Coroutine _routine;

    private void Awake()
    {
        _group = GetComponent<CanvasGroup>();
        _group.alpha = 0f;
    }

    public void Show()
    {
        if (_routine != null) StopCoroutine(_routine); // restart on rapid hits
        _routine = StartCoroutine(Flash());
    }

    private IEnumerator Flash()
    {
        _group.alpha = 1f;
        yield return new WaitForSeconds(showTime);

        var t = 0f;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            _group.alpha = 1f - t / fadeTime;
            yield return null;
        }

        _group.alpha = 0f;
        _routine = null;
    }
}