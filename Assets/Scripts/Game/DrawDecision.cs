using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public partial class GameStateManager
{
  [Header("Draw Decision UI")]
  public GameObject drawDecisionPanel;
  public Button drawDecisionDrawButton;
  public Button drawDecisionKeepButton;
  public Button drawDecisionDiscardButton;
  public Image drawDecisionPreviewImage;
  public float drawDecisionPreviewRevealDelay = 0.2f;

  private bool isWaitingForDrawChoice;
  private bool isWaitingForKeepDiscard;
  private CardData pendingDrawCard;

  private void ShowDrawDecisionPanel()
  {
    if (isWaitingForDrawChoice || isWaitingForKeepDiscard) return;
    if (drawDecisionPanel == null || deckController == null)
    {
      players[currentPlayerIndex].AddCardToHandAnimated(deckController.DrawCard(), deckController.drawPileTransform);
      ChangeState(GameState.NextTurn);
      return;
    }

    isWaitingForDrawChoice = true;
    isWaitingForKeepDiscard = false;
    pendingDrawCard = null;
    IsPlayerInputEnabled = false;

    drawDecisionPanel.SetActive(true);
    SetDrawDecisionButtons(drawVisible: true, keepVisible: false, discardVisible: false);
    if (drawDecisionPreviewImage != null)
    {
      drawDecisionPreviewImage.enabled = false;
    }
  }

  public void DrawDecisionDraw()
  {
    if (!isWaitingForDrawChoice) return;
    isWaitingForDrawChoice = false;
    StartCoroutine(HandleDrawDecisionDraw());
  }

  public void DrawDecisionKeep()
  {
    if (!isWaitingForKeepDiscard || pendingDrawCard == null) return;
    isWaitingForKeepDiscard = false;

    players[currentPlayerIndex].AddCardToHandAnimated(pendingDrawCard, deckController.drawPileTransform);
    pendingDrawCard = null;

    HideDrawDecisionPanel();
    StartCoroutine(AdvanceTurnAfterDelay());
  }

  public void DrawDecisionDiscard()
  {
    if (!isWaitingForKeepDiscard || pendingDrawCard == null) return;
    if (!pendingDrawCard.CanPlayOn(topCard, activeColor)) return;

    isWaitingForKeepDiscard = false;
    StartCoroutine(PlayDrawnCardImmediate());
  }

  private IEnumerator HandleDrawDecisionDraw()
  {
    pendingDrawCard = deckController.DrawCard();
    if (pendingDrawCard == null)
    {
      HideDrawDecisionPanel();
      ChangeState(GameState.NextTurn);
      yield break;
    }

    isWaitingForKeepDiscard = true;

    if (drawDecisionPanel != null)
    {
      drawDecisionPanel.SetActive(false);
    }

    yield return new WaitForSeconds(drawDecisionPreviewRevealDelay);

    if (drawDecisionPanel != null)
    {
      drawDecisionPanel.SetActive(true);
    }

    UpdateDrawDecisionPreview(pendingDrawCard);
    bool canPlay = pendingDrawCard.CanPlayOn(topCard, activeColor);
    SetDrawDecisionButtons(drawVisible: false, keepVisible: true, discardVisible: canPlay);
    if (drawDecisionDiscardButton != null)
    {
      drawDecisionDiscardButton.interactable = canPlay;
    }
  }

  private IEnumerator PlayDrawnCardImmediate()
  {
    HideDrawDecisionPanel();

    deckController.AddToDiscardFromDrawPile(pendingDrawCard);

    yield return StartCoroutine(turnManager.ProcessPlayedCard(pendingDrawCard, currentPlayerIndex));

    topCard = turnManager.CurrentTopCard;
    activeColor = turnManager.CurrentActiveColor;

    pendingDrawCard = null;

    yield return new WaitForSeconds(cardPlayDelay);
    ChangeState(GameState.NextTurn);
  }

  private IEnumerator AdvanceTurnAfterDelay()
  {
    float delay = Mathf.Max(0.01f, players[currentPlayerIndex].drawAnimationDuration);
    yield return new WaitForSeconds(delay);
    ChangeState(GameState.NextTurn);
  }

  private void HideDrawDecisionPanel()
  {
    if (drawDecisionPanel != null)
    {
      drawDecisionPanel.SetActive(false);
    }

    if (drawDecisionPreviewImage != null)
    {
      drawDecisionPreviewImage.enabled = false;
    }

    isWaitingForDrawChoice = false;
    isWaitingForKeepDiscard = false;
  }

  private void SetDrawDecisionButtons(bool drawVisible, bool keepVisible, bool discardVisible)
  {
    if (drawDecisionDrawButton != null) drawDecisionDrawButton.gameObject.SetActive(drawVisible);
    if (drawDecisionKeepButton != null) drawDecisionKeepButton.gameObject.SetActive(keepVisible);
    if (drawDecisionDiscardButton != null) drawDecisionDiscardButton.gameObject.SetActive(discardVisible);
  }

  private void UpdateDrawDecisionPreview(CardData card)
  {
    if (drawDecisionPreviewImage == null || card == null) return;
    drawDecisionPreviewImage.sprite = card.cardSprite;
    drawDecisionPreviewImage.enabled = true;

    Color color = drawDecisionPreviewImage.color;
    color.a = 1f;
    drawDecisionPreviewImage.color = color;
  }
}
