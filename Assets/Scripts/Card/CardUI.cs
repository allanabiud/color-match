using UnityEngine;

public class CardUI : MonoBehaviour
{
  public CardData cardData;

  [Header("Sprite References")]
  public SpriteRenderer cardFrontRenderer;
  public SpriteRenderer cardBackRenderer;

  [Header("Visual Settings")]
  [Tooltip("How far the card pops up.")]
  public float raiseAmount = 0.3f;
  public float smoothSpeed = 10f;

  private Vector3 targetPosition;
  private Vector3 startPosition;
  private bool isPlayable;
  private bool isMoving;
  private const float MoveEpsilon = 0.0001f;

  private void Awake()
  {
    startPosition = transform.localPosition;
    targetPosition = startPosition;
    isMoving = false;
  }

  private void Update()
  {
    if (!isMoving) return;

    transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, Time.deltaTime * smoothSpeed);
    if ((transform.localPosition - targetPosition).sqrMagnitude <= MoveEpsilon)
    {
      transform.localPosition = targetPosition;
      isMoving = false;
    }
  }

  public void SetFaceUp(bool faceUp)
  {
    if (cardFrontRenderer == null || cardBackRenderer == null) return;

    cardFrontRenderer.enabled = faceUp;
    cardBackRenderer.enabled = !faceUp;

    if (faceUp && cardData != null && cardData.cardSprite != null)
    {
      cardFrontRenderer.sprite = cardData.cardSprite;
    }
  }

  public void SetPlayableState(bool playable)
  {
    isPlayable = playable;

    Vector3 raiseOffset = new Vector3(0, raiseAmount, 0);
    targetPosition = playable ? startPosition + raiseOffset : startPosition;
    isMoving = true;

    if (cardFrontRenderer != null)
    {
      cardFrontRenderer.color = playable ? Color.white : new Color(0.6f, 0.6f, 0.6f, 1f);
    }
  }

  public void SetBasePosition(Vector3 newPos)
  {
    startPosition = newPos;
    Vector3 raiseOffset = new Vector3(0, raiseAmount, 0);
    targetPosition = isPlayable ? newPos + raiseOffset : newPos;
    isMoving = true;
  }

  private void OnMouseDown()
  {
    if (GameStateManager.Instance.IsPlayerInputEnabled && isPlayable)
    {
      GameStateManager.Instance.StartCoroutine(GameStateManager.Instance.PlayCard(cardData));
    }
  }
}