using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
  public enum HandLayoutType { Horizontal, Vertical }

  [Header("Settings")]
  public bool isAI;
  public HandLayoutType layoutType;
  public string playerName;

  public float cardSpacing = 0.6f;
  public int maxHandSize = 8;
  public float maxHandSpan = 6f;

  [Header("References")]
  public GameObject cardPrefab;
  public Transform handParent;
  public List<CardData> hand = new List<CardData>();
  public GameObject turnIndicatorBackground;

  [Header("Effect Icons")]
  public SpriteRenderer effectIconRenderer;
  public SpriteRenderer effectIconShadowRenderer;
  public float effectIconDuration = 0.6f;
  public float effectIconScale = 1.1f;
  public string effectIconSortingLayer = "UI";
  public int effectIconSortingOrder = 100;
  public Vector3 effectIconShadowOffset = new Vector3(0.05f, -0.05f, 0f);
  public Color effectIconShadowColor = new Color(0f, 0f, 0f, 0.5f);

  [Header("Turn Indicator Animation")]
  public float turnIndicatorFadeDuration = 0.2f;
  public float turnIndicatorScaleOn = 1f;
  public float turnIndicatorScaleOff = 0.9f;

  [Header("Draw Animation")]
  public float drawAnimationDuration = 0.25f;
  public float drawAnimationArcHeight = 0.1f;

  private Coroutine indicatorRoutine;
  private Vector3 indicatorBaseScale = Vector3.one;
  private bool indicatorBaseScaleInitialized;
  private Coroutine effectIconRoutine;
  private readonly List<CardUI> handVisuals = new List<CardUI>();
  private readonly Dictionary<CardData, int> handOrderLookup = new Dictionary<CardData, int>();

  public void EnableTurnIndicator()
  {
    if (turnIndicatorBackground != null)
    {
      EnsureIndicatorSetup();
      if (indicatorRoutine != null) StopCoroutine(indicatorRoutine);
      turnIndicatorBackground.SetActive(true);
      indicatorRoutine = StartCoroutine(AnimateTurnIndicator(true));
    }
  }

  public void DisableTurnIndicator()
  {
    if (turnIndicatorBackground != null)
    {
      EnsureIndicatorSetup();
      if (indicatorRoutine != null) StopCoroutine(indicatorRoutine);
      indicatorRoutine = StartCoroutine(AnimateTurnIndicator(false));
    }
  }

  public void ShowEffectIcon(Sprite icon)
  {
    if (effectIconRenderer == null || icon == null) return;

    effectIconRenderer.sprite = icon;
    effectIconRenderer.sortingLayerName = effectIconSortingLayer;
    effectIconRenderer.sortingOrder = effectIconSortingOrder;
    effectIconRenderer.gameObject.SetActive(true);
    effectIconRenderer.enabled = true;

    if (effectIconShadowRenderer != null)
    {
      effectIconShadowRenderer.sprite = icon;
      effectIconShadowRenderer.color = effectIconShadowColor;
      effectIconShadowRenderer.sortingLayerName = effectIconSortingLayer;
      effectIconShadowRenderer.sortingOrder = effectIconSortingOrder - 1;
      effectIconShadowRenderer.transform.localPosition = effectIconShadowOffset;
      effectIconShadowRenderer.gameObject.SetActive(true);
      effectIconShadowRenderer.enabled = true;
    }

    if (effectIconRoutine != null) StopCoroutine(effectIconRoutine);
    effectIconRoutine = StartCoroutine(AnimateEffectIcon());
  }

  private void EnsureIndicatorSetup()
  {
    if (turnIndicatorBackground == null || indicatorBaseScaleInitialized) return;
    indicatorBaseScale = turnIndicatorBackground.transform.localScale;
    indicatorBaseScaleInitialized = true;
  }

  private IEnumerator AnimateTurnIndicator(bool enable)
  {
    GameObject indicator = turnIndicatorBackground;
    if (indicator == null) yield break;

    CanvasGroup canvasGroup = indicator.GetComponent<CanvasGroup>();
    Graphic graphic = indicator.GetComponent<Graphic>();
    SpriteRenderer sprite = indicator.GetComponent<SpriteRenderer>();

    float duration = Mathf.Max(0.01f, turnIndicatorFadeDuration);
    float startAlpha = GetIndicatorAlpha(canvasGroup, graphic, sprite);
    float endAlpha = enable ? 1f : 0f;

    Vector3 startScale = indicator.transform.localScale;
    Vector3 endScale = indicatorBaseScale * (enable ? turnIndicatorScaleOn : turnIndicatorScaleOff);

    if (enable)
    {
      startAlpha = 0f;
      startScale = indicatorBaseScale * turnIndicatorScaleOff;
      SetIndicatorAlpha(canvasGroup, graphic, sprite, startAlpha);
      indicator.transform.localScale = startScale;
    }

    float elapsed = 0f;
    while (elapsed < duration)
    {
      elapsed += Time.deltaTime;
      float t = Mathf.Clamp01(elapsed / duration);
      float eased = t * t * (3f - 2f * t);

      SetIndicatorAlpha(canvasGroup, graphic, sprite, Mathf.Lerp(startAlpha, endAlpha, eased));
      indicator.transform.localScale = Vector3.Lerp(startScale, endScale, eased);
      yield return null;
    }

    SetIndicatorAlpha(canvasGroup, graphic, sprite, endAlpha);
    indicator.transform.localScale = endScale;

    if (!enable)
    {
      indicator.SetActive(false);
    }
  }

  private float GetIndicatorAlpha(CanvasGroup canvasGroup, Graphic graphic, SpriteRenderer sprite)
  {
    if (canvasGroup != null) return canvasGroup.alpha;
    if (graphic != null) return graphic.color.a;
    if (sprite != null) return sprite.color.a;
    return 1f;
  }

  private void SetIndicatorAlpha(CanvasGroup canvasGroup, Graphic graphic, SpriteRenderer sprite, float alpha)
  {
    if (canvasGroup != null)
    {
      canvasGroup.alpha = alpha;
      return;
    }

    if (graphic != null)
    {
      Color color = graphic.color;
      color.a = alpha;
      graphic.color = color;
      return;
    }

    if (sprite != null)
    {
      Color color = sprite.color;
      color.a = alpha;
      sprite.color = color;
    }
  }

  private IEnumerator AnimateEffectIcon()
  {
    float duration = Mathf.Max(0.01f, effectIconDuration);
    float elapsed = 0f;
    Vector3 baseScale = effectIconRenderer.transform.localScale;
    Vector3 targetScale = baseScale * effectIconScale;

    while (elapsed < duration)
    {
      elapsed += Time.deltaTime;
      float t = Mathf.Clamp01(elapsed / duration);
      float eased = t * t * (3f - 2f * t);
      effectIconRenderer.transform.localScale = Vector3.Lerp(baseScale, targetScale, eased);
      yield return null;
    }

    effectIconRenderer.transform.localScale = baseScale;
    effectIconRenderer.enabled = false;
    effectIconRenderer.gameObject.SetActive(false);

    if (effectIconShadowRenderer != null)
    {
      effectIconShadowRenderer.enabled = false;
      effectIconShadowRenderer.gameObject.SetActive(false);
    }
  }


  public void AddCardToHand(CardData card)
  {
    if (card == null) return;

    hand.Add(card);

    GameObject newCardObj = CardVisualPool.Get(cardPrefab, handParent);

    newCardObj.transform.position = Vector3.zero;


    CardUI cardUI = newCardObj.GetComponent<CardUI>();
    cardUI.cardData = card;
    cardUI.enabled = true;
    cardUI.SetPlayableState(false);
    cardUI.SetFaceUp(!isAI);

    UpdateHandLayout();
  }

  public void AddCardToHandAnimated(CardData card, Transform drawPileTransform)
  {
    if (card == null) return;
    if (drawPileTransform == null)
    {
      AddCardToHand(card);
      return;
    }

    hand.Add(card);

    GameObject newCardObj = CardVisualPool.Get(cardPrefab, handParent);
    newCardObj.transform.position = drawPileTransform.position;

    CardUI cardUI = newCardObj.GetComponent<CardUI>();
    cardUI.cardData = card;
    cardUI.enabled = true;
    cardUI.SetPlayableState(false);
    cardUI.SetFaceUp(!isAI);

    int totalCards = hand.Count;
    Vector3 targetPos = GetCardTargetLocalPosition(totalCards - 1, totalCards);
    Vector3 startLocalPos = handParent.InverseTransformPoint(drawPileTransform.position);

    newCardObj.transform.localPosition = startLocalPos;
    cardUI.enabled = false;
    cardUI.SetBasePosition(targetPos);

    UpdateHandLayoutInternal(cardUI, false);
    StartCoroutine(AnimateDrawToHand(newCardObj.transform, cardUI, startLocalPos, targetPos));
  }


  public GameObject TakeCardVisual(CardData card)
  {
    if (!hand.Contains(card)) return null;

    GameObject cardGameObjectToRemove = GetCardGameObject(card);
    hand.Remove(card);

    if (cardGameObjectToRemove != null)
    {
      cardGameObjectToRemove.transform.SetParent(null, true);
    }
    else
    {
      Debug.LogWarning($"Visual GameObject for card {card.name} not found in hand when removing.", this);
    }

    UpdateHandLayout();
    return cardGameObjectToRemove;
  }

  public void RemoveCardFromHand(CardData card)
  {
    GameObject cardGameObjectToRemove = TakeCardVisual(card);
    if (cardGameObjectToRemove != null) CardVisualPool.Return(cardPrefab, cardGameObjectToRemove);
  }

  public void UpdateHandLayout()
  {
    UpdateHandLayoutInternal(null, false);
  }

  public void UpdateHandLayoutImmediate()
  {
    UpdateHandLayoutInternal(null, true);
  }

  private void UpdateHandLayoutInternal(CardUI skipSnap, bool snapPositions)
  {
    int activeCardCount = hand.Count;
    if (activeCardCount == 0)
    {
      for (int i = handParent.childCount - 1; i >= 0; i--)
      {
        CardVisualPool.Return(cardPrefab, handParent.GetChild(i).gameObject);
      }
      return;
    }

    handOrderLookup.Clear();
    for (int i = 0; i < hand.Count; i++)
    {
      CardData card = hand[i];
      if (card != null && !handOrderLookup.ContainsKey(card))
      {
        handOrderLookup.Add(card, i);
      }
    }

    handVisuals.Clear();
    for (int i = handParent.childCount - 1; i >= 0; i--)
    {
      Transform child = handParent.GetChild(i);
      CardUI cui = child.GetComponent<CardUI>();
      if (cui != null && hand.Contains(cui.cardData))
      {
        handVisuals.Add(cui);
      }
      else if (cui != null && !hand.Contains(cui.cardData))
      {
        CardVisualPool.Return(cardPrefab, child.gameObject);
      }
    }

    handVisuals.Sort((a, b) =>
    {
      int indexA = handOrderLookup.TryGetValue(a.cardData, out int aIndex) ? aIndex : int.MaxValue;
      int indexB = handOrderLookup.TryGetValue(b.cardData, out int bIndex) ? bIndex : int.MaxValue;
      return indexA.CompareTo(indexB);
    });

    for (int i = 0; i < handVisuals.Count; i++)
    {
      CardUI cui = handVisuals[i];
      Transform child = cui.transform;

      Vector3 targetPos = GetCardTargetLocalPosition(i, handVisuals.Count);

      if (snapPositions && cui != skipSnap)
      {
        child.localPosition = targetPos;
      }
      cui.SetBasePosition(targetPos);
    }
  }

  private Vector3 GetCardTargetLocalPosition(int index, int totalCards)
  {
    float spacing = GetDynamicSpacing(totalCards);
    float totalOffset = (totalCards - 1) * spacing;
    float startPos = -totalOffset / 2f;

    Vector3 worldStackingDirection = layoutType == HandLayoutType.Horizontal
      ? Vector3.right
      : Vector3.up;

    Vector3 localStackingDirection = handParent.InverseTransformDirection(worldStackingDirection);
    localStackingDirection.Normalize();

    float offset = startPos + (index * spacing);
    Vector3 targetPos = localStackingDirection * offset;
    targetPos += Vector3.forward * (-index * 0.01f);
    return targetPos;
  }

  private IEnumerator AnimateDrawToHand(Transform cardTransform, CardUI cardUI, Vector3 startLocalPos, Vector3 targetLocalPos)
  {
    float duration = Mathf.Max(0.01f, drawAnimationDuration);
    float elapsed = 0f;

    while (elapsed < duration)
    {
      elapsed += Time.deltaTime;
      float t = Mathf.Clamp01(elapsed / duration);
      float eased = t * t * (3f - 2f * t);

      Vector3 pos = Vector3.Lerp(startLocalPos, targetLocalPos, eased);
      if (drawAnimationArcHeight > 0f)
      {
        pos += Vector3.up * (Mathf.Sin(Mathf.PI * eased) * drawAnimationArcHeight);
      }

      cardTransform.localPosition = pos;
      yield return null;
    }

    cardTransform.localPosition = targetLocalPos;
    if (cardUI != null)
    {
      cardUI.enabled = true;
      cardUI.SetBasePosition(targetLocalPos);
    }
  }

  private float GetDynamicSpacing(int totalCards)
  {
    if (totalCards <= 1) return cardSpacing;

    float spanLimit = Mathf.Max(cardSpacing, maxHandSpan);
    float maxSpacing = spanLimit / (totalCards - 1);
    return Mathf.Min(cardSpacing, maxSpacing);
  }

  public void UpdateHandVisuals(CardData topCard, CardColor activeColor)
  {
    if (isAI) return;

    for (int i = 0; i < handParent.childCount; i++)
    {
      Transform child = handParent.GetChild(i);
      CardUI cardUI = child.GetComponent<CardUI>();
      if (cardUI != null)
      {
        bool canPlay = cardUI.cardData.CanPlayOn(topCard, activeColor);
        cardUI.SetPlayableState(canPlay);
      }
    }
  }

  public void ResetHandVisuals()
  {
    if (isAI) return;

    for (int i = 0; i < handParent.childCount; i++)
    {
      Transform child = handParent.GetChild(i);
      CardUI cardUI = child.GetComponent<CardUI>();
      if (cardUI != null)
      {
        cardUI.SetPlayableState(false);
      }
    }
  }

  public CardData ChooseCard(CardData topCard, CardColor activeColor)
  {
    return ChooseCard(topCard, activeColor, AiDifficulty.Easy);
  }

  public CardData ChooseCard(CardData topCard, CardColor activeColor, AiDifficulty difficulty)
  {
    return AIController.ChooseCard(hand, topCard, activeColor, difficulty);
  }

  public bool HasPlayableCards(CardData topCard, CardColor activeColor)
  {
    foreach (CardData card in hand)
    {
      if (card.CanPlayOn(topCard, activeColor))
      {
        return true;
      }
    }
    return false;
  }

  public GameObject GetCardGameObject(CardData cardData)
  {
    foreach (Transform child in handParent)
    {
      CardUI cui = child.GetComponent<CardUI>();
      if (cui != null && cui.cardData == cardData)
      {
        return child.gameObject;
      }
    }
    return null;
  }
}