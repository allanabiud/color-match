using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public partial class TurnManager
{
    [Header("UI References")]
    public Canvas uiCanvas;

    [Header("Action Icons")]
    public ActionIconSet draw1Icons;
    public ActionIconSet draw2Icons;
    public ActionIconSet draw4Icons;
    public ActionIconSet skipIcons;
    public ActionIconSet reverseIcons;
    public float reverseIconDuration = 1.0f;
    public Vector2 reverseIconSize = new Vector2(256f, 256f);

    private Image reverseIconImage;

    private void ShowActionIcon(PlayerController target, ActionIconSet iconSet, CardColor color)
    {
        if (target == null || iconSet == null) return;
        Sprite icon = iconSet.GetSprite(color);
        if (icon != null)
        {
            target.ShowEffectIcon(icon);
        }
    }

    private void SetupReverseIcon()
    {
        if (uiCanvas == null || reverseIcons == null) return;
        if (reverseIconImage != null) return;

        GameObject iconObj = new GameObject("ReverseIcon");
        iconObj.transform.SetParent(uiCanvas.transform, false);

        reverseIconImage = iconObj.AddComponent<Image>();
        reverseIconImage.enabled = false;

        RectTransform rect = reverseIconImage.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = reverseIconSize;
    }

    private void ShowReverseIcon(CardColor color)
    {
        if (reverseIconImage == null) return;
        Sprite icon = reverseIcons.GetSprite(color);
        if (icon != null)
        {
            reverseIconImage.sprite = icon;
        }
        reverseIconImage.enabled = true;
        reverseIconImage.rectTransform.sizeDelta = reverseIconSize;
        StartCoroutine(HideReverseIconAfterDelay());
    }

    private IEnumerator HideReverseIconAfterDelay()
    {
        float duration = Mathf.Max(0.01f, reverseIconDuration);
        yield return new WaitForSeconds(duration);
        if (reverseIconImage != null)
        {
            reverseIconImage.enabled = false;
        }
    }

    [System.Serializable]
    public class ActionIconSet
    {
        public Sprite red;
        public Sprite blue;
        public Sprite green;
        public Sprite yellow;

        public Sprite GetSprite(CardColor color)
        {
            switch (color)
            {
                case CardColor.Red:
                    return red;
                case CardColor.Blue:
                    return blue;
                case CardColor.Green:
                    return green;
                case CardColor.Yellow:
                    return yellow;
                default:
                    return null;
            }
        }
    }
}
