using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class MenuTitleFloat : MonoBehaviour
{
    private RectTransform rect;
    private Vector2 restingPosition;
    private float elapsed;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        restingPosition = rect.anchoredPosition;
    }

    private void Update()
    {
        elapsed += Time.unscaledDeltaTime;
        // Tiny rounded steps preserve the pixel-art appearance at the design resolution.
        float offset = Mathf.Round(Mathf.Sin(elapsed * Mathf.PI * .5f) * 5f);
        rect.anchoredPosition = restingPosition + Vector2.up * offset;
    }

    private void OnDisable()
    {
        elapsed = 0;
        if (rect != null) rect.anchoredPosition = restingPosition;
    }
}
