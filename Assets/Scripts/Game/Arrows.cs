using UnityEngine;
using System.Collections;

public partial class TurnManager
{
    [Header("UI References")]
    public RectTransform arrowsPanelRect;

    [Header("Arrow Visuals")]
    public float arrowFlipDuration = 0.5f;

    private Vector3 arrowPanelBaseScale = Vector3.one;
    private bool arrowPanelBaseScaleInitialized;
    private Coroutine arrowFlipRoutine;

    private void UpdateArrowPanelRotation()
    {
        if (arrowsPanelRect == null)
        {
            Debug.LogWarning("Arrows Panel Rect not assigned to TurnManager!", this);
            return;
        }

        EnsureArrowPanelBaseScale();

        Vector3 targetScale = arrowPanelBaseScale;
        targetScale.x = Mathf.Abs(arrowPanelBaseScale.x) * (isClockwise ? 1f : -1f);

        if (arrowFlipRoutine != null) StopCoroutine(arrowFlipRoutine);
        arrowFlipRoutine = StartCoroutine(AnimateArrowPanelScale(targetScale));
    }

    private void EnsureArrowPanelBaseScale()
    {
        if (arrowPanelBaseScaleInitialized || arrowsPanelRect == null) return;
        arrowPanelBaseScale = arrowsPanelRect.localScale;
        arrowPanelBaseScaleInitialized = true;
    }

    private IEnumerator AnimateArrowPanelScale(Vector3 targetScale)
    {
        Vector3 startScale = arrowsPanelRect.localScale;
        float duration = Mathf.Max(0.01f, arrowFlipDuration);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float eased = t * t * (3f - 2f * t);
            arrowsPanelRect.localScale = Vector3.Lerp(startScale, targetScale, eased);
            yield return null;
        }

        arrowsPanelRect.localScale = targetScale;
    }
}
