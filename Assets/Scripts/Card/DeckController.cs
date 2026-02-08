using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class DeckController : MonoBehaviour
{
  [Header("Deck Configuration")]
  public List<CardData> masterDeckList;
  public GameObject cardPrefab;
  public Transform drawPileTransform;
  public Transform discardPileTransform;

  [Header("Draw Pile Visuals")]
  public int drawPileMaxVisuals = 8;
  public int cardsPerDrawVisual = 10;
  public float drawPileVisualYOffset = 0.02f;
  public float drawPileVisualZOffset = -0.01f;

  [Header("Discard Visuals")]
  public float discardMoveDuration = 0.25f;

  [Header("SFX")]
  [SerializeField] private AudioSource sfxSource;
  [SerializeField] private AudioClip drawSfx;
  [SerializeField] private AudioClip discardSfx;
  [Range(0f, 1f)] [SerializeField] private float sfxVolume = 1f;

  private Stack<CardData> drawPile = new Stack<CardData>();
  private List<CardData> discardPile = new List<CardData>();
  private List<GameObject> visualDrawStack = new List<GameObject>();

  public void InitializeDeck()
  {
    drawPile.Clear();
    discardPile.Clear();

    for (int i = visualDrawStack.Count - 1; i >= 0; i--)
    {
      CardVisualPool.Return(cardPrefab, visualDrawStack[i]);
    }
    visualDrawStack.Clear();

    int totalCards = 0;
    foreach (CardData card in masterDeckList)
    {
      totalCards += GetRequiredCopies(card);
    }

    List<CardData> fullDeck = new List<CardData>(totalCards);

    foreach (CardData card in masterDeckList)
    {
      int copies = GetRequiredCopies(card);
      for (int i = 0; i < copies; i++)
      {
        fullDeck.Add(card);
      }
    }

    ShuffleList(fullDeck);

    foreach (CardData card in fullDeck)
    {
      drawPile.Push(card);
    }
    SyncDrawPileVisuals();
  }

  public CardData DrawCard()
  {
    if (drawPile.Count == 0) ReshuffleDiscardIntoDraw();

    if (drawPile.Count == 0)
    {
      SyncDrawPileVisuals();
      return null;
    }

    CardData card = drawPile.Pop();
    SyncDrawPileVisuals();
    PlaySfx(drawSfx);
    return card;
  }

  public void AddToDiscard(CardData card, GameObject existingVisual = null)
  {
    if (card == null) return;

    discardPile.Add(card);
    PlaySfx(discardSfx);

    GameObject cardVisual = existingVisual != null
      ? existingVisual
      : CardVisualPool.Get(cardPrefab, discardPileTransform);

    CardUI ui = cardVisual.GetComponent<CardUI>();
    if (ui != null)
    {
      ui.cardData = card;
      ui.SetFaceUp(true);
      ui.enabled = false;

      if (ui.cardFrontRenderer != null)
      {
        ui.cardFrontRenderer.color = Color.white;
      }
    }

    bool keepWorldPosition = existingVisual != null;
    cardVisual.transform.SetParent(discardPileTransform, keepWorldPosition);

    Vector3 targetLocalPos = new Vector3(0f, 0f, -discardPile.Count * 0.01f);
    Quaternion targetLocalRot = Quaternion.Euler(0f, 0f, Random.Range(-15f, 15f));

    if (existingVisual != null)
    {
      StartCoroutine(MoveToDiscard(cardVisual.transform, targetLocalPos, targetLocalRot));
    }
    else
    {
      cardVisual.transform.localPosition = targetLocalPos;
      cardVisual.transform.localRotation = targetLocalRot;
    }
  }

  public void AddToDiscardFromDrawPile(CardData card)
  {
    if (card == null) return;
    if (cardPrefab == null || drawPileTransform == null)
    {
      AddToDiscard(card);
      return;
    }

    GameObject cardVisual = CardVisualPool.Get(cardPrefab);
    if (cardVisual != null)
    {
      cardVisual.transform.position = drawPileTransform.position;
      cardVisual.transform.rotation = Quaternion.identity;
    }
    AddToDiscard(card, cardVisual);
  }

  private int GetRequiredCopies(CardData card)
  {
    if (card.type == CardType.Wild || card.type == CardType.WildDraw4)
      return 4;

    if (card.value == 0)
      return 1;

    return 2;
  }

  private void ReshuffleDiscardIntoDraw()
  {
    if (discardPile.Count <= 1) return;

    CardData topCard = discardPile[discardPile.Count - 1];
    discardPile.RemoveAt(discardPile.Count - 1);

    List<CardData> newShuffle = new List<CardData>(discardPile);
    discardPile.Clear();

    ShuffleList(newShuffle);

    foreach (var card in newShuffle) drawPile.Push(card);
    discardPile.Add(topCard);
    SyncDrawPileVisuals();
  }

  private void ShuffleList(List<CardData> list)
  {
    for (int i = list.Count - 1; i > 0; i--)
    {
      int r = Random.Range(0, i + 1);
      CardData temp = list[i];
      list[i] = list[r];
      list[r] = temp;
    }
  }

  private int GetTargetDrawVisualCount()
  {
    int perVisual = Mathf.Max(1, cardsPerDrawVisual);
    int target = Mathf.CeilToInt(drawPile.Count / (float)perVisual);
    return Mathf.Clamp(target, 0, drawPileMaxVisuals);
  }

  private void SyncDrawPileVisuals()
  {
    if (cardPrefab == null || drawPileTransform == null) return;

    int target = GetTargetDrawVisualCount();

    for (int i = visualDrawStack.Count - 1; i >= target; i--)
    {
      CardVisualPool.Return(cardPrefab, visualDrawStack[i]);
      visualDrawStack.RemoveAt(i);
    }

    for (int i = visualDrawStack.Count; i < target; i++)
    {
      GameObject visualCard = CardVisualPool.Get(cardPrefab, drawPileTransform);
      visualDrawStack.Add(visualCard);
    }

    for (int i = 0; i < visualDrawStack.Count; i++)
    {
      Vector3 localStackPos = new Vector3(0f, i * drawPileVisualYOffset, i * drawPileVisualZOffset);
      GameObject visualCard = visualDrawStack[i];
      visualCard.transform.localPosition = localStackPos;

      CardUI ui = visualCard.GetComponent<CardUI>();
      if (ui != null)
      {
        ui.enabled = true;
        ui.SetPlayableState(false);
        ui.SetFaceUp(false);
        ui.SetBasePosition(localStackPos);
      }
    }
  }

  private IEnumerator MoveToDiscard(Transform cardTransform, Vector3 targetLocalPos, Quaternion targetLocalRot)
  {
    Vector3 startPos = cardTransform.localPosition;
    Quaternion startRot = cardTransform.localRotation;
    float duration = Mathf.Max(0.01f, discardMoveDuration);
    float elapsed = 0f;

    while (elapsed < duration)
    {
      elapsed += Time.deltaTime;
      float t = Mathf.Clamp01(elapsed / duration);
      float eased = t * t * (3f - 2f * t);

      cardTransform.localPosition = Vector3.Lerp(startPos, targetLocalPos, eased);
      cardTransform.localRotation = Quaternion.Slerp(startRot, targetLocalRot, eased);
      yield return null;
    }

    cardTransform.localPosition = targetLocalPos;
    cardTransform.localRotation = targetLocalRot;
  }

  private void PlaySfx(AudioClip clip)
  {
    if (clip == null) return;

    AudioSource source = sfxSource != null ? sfxSource : GetComponent<AudioSource>();
    if (source == null) return;

    source.PlayOneShot(clip, sfxVolume);
  }
}