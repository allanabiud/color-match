using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public partial class GameStateManager : MonoBehaviour
{
  public enum GameState
  {
    Setup,
    NextTurn,
    PlayerTurn,
    AITurn,
    ActionProcess,
    GameOver
  }

  public static GameStateManager Instance;

  [Header("Game References")]
  public DeckController deckController;
  public List<PlayerController> players;
  public Transform discardPilePositionTransform;
  public NameManager nameManager;
  public GameObject gameOverPanel;
  public TextMeshProUGUI gameOverText;
  public float gameOverZoomDuration = 0.25f;
  public float gameOverZoomScale = 1f;
  public float gameOverZoomStartScale = 0.6f;

  private Coroutine gameOverZoomRoutine;


  [Header("Runtime State")]
  public GameState currentState;
  public CardData topCard;
  public CardColor activeColor;
  public int currentPlayerIndex = -1;
  public bool IsPlayerInputEnabled { get; set; } = false;

  [Header("AI")]
  public AiDifficulty aiDifficulty = AiDifficulty.Medium;

  public float cardPlayDelay = 1.0f;
  public float setupDealRoundDelay = 0.15f;
  public float setupDiscardDelay = 0.1f;

  public TurnManager turnManager;

  private void Awake()
  {
    if (Instance == null) Instance = this;
    else Destroy(gameObject);

    if (GameSettings.HasSelectedDifficulty)
    {
      aiDifficulty = GameSettings.SelectedDifficulty;
    }

    if (turnManager != null)
    {
        turnManager.Initialize(this, deckController, players);
    }
    else
    {
        Debug.LogError("TurnManager reference is missing in GameStateManager.", this);
    }


  }

  private void Start()
  {
    ChangeState(GameState.Setup);
  }

  public void ChangeState(GameState newState)
  {
    currentState = newState;

    switch (currentState)
    {
      case GameState.Setup:
        HandleSetup();
        break;
      case GameState.NextTurn:
        turnManager.StartNextTurn(currentPlayerIndex, topCard, activeColor);
        break;
      case GameState.PlayerTurn:
        players[currentPlayerIndex].UpdateHandVisuals(topCard, activeColor);

        if (!players[currentPlayerIndex].isAI && !players[currentPlayerIndex].HasPlayableCards(topCard, activeColor))
        {
            ShowDrawDecisionPanel();
        }
        break;
      case GameState.AITurn:
        StartCoroutine(turnManager.HandleAITurn());
        break;
      case GameState.GameOver:
        HandleGameOver();
        break;
    }
  }

  private void HandleSetup()
  {
    deckController.InitializeDeck();

    if (nameManager != null)
    {
        nameManager.AssignAINames(players);
    }
    else
    {
        Debug.LogError("NameManager reference is missing in GameStateManager. AI names will not be set.", this);
    }


    foreach (var player in players)
    {
      player.hand.Clear();
    }
    StartCoroutine(DealOpeningHands());
  }

  private IEnumerator DealOpeningHands()
  {
    int playerCount = players.Count;
    for (int i = 0; i < 7; i++)
    {
      for (int p = 0; p < playerCount; p++)
      {
        CardData card = deckController.DrawCard();
        players[p].AddCardToHandAnimated(card, deckController.drawPileTransform);
      }

      yield return new WaitForSeconds(setupDealRoundDelay);
    }

    float maxDrawDuration = GetMaxDrawAnimationDuration();
    if (maxDrawDuration > 0f)
    {
      yield return new WaitForSeconds(maxDrawDuration);
    }

    foreach (var player in players)
    {
      player.UpdateHandLayoutImmediate();
    }

    yield return new WaitForSeconds(setupDiscardDelay);
    topCard = deckController.DrawCard();
    if (topCard != null)
    {
      activeColor = topCard.color;
      deckController.AddToDiscardFromDrawPile(topCard);
    }

    ChangeState(GameState.NextTurn);
  }

  private float GetMaxDrawAnimationDuration()
  {
    float maxDuration = 0f;
    foreach (var player in players)
    {
      if (player != null)
      {
        maxDuration = Mathf.Max(maxDuration, player.drawAnimationDuration);
      }
    }
    return maxDuration;
  }

  public IEnumerator PlayCard(CardData card)
  {
    GameObject cardVisual = players[currentPlayerIndex].TakeCardVisual(card);
    deckController.AddToDiscard(card, cardVisual);

    if (players[currentPlayerIndex].hand.Count == 0)
    {
      ChangeState(GameState.GameOver);
      yield break;
    }

    yield return StartCoroutine(turnManager.ProcessPlayedCard(card, currentPlayerIndex));

    topCard = turnManager.CurrentTopCard;
    activeColor = turnManager.CurrentActiveColor;

    yield return new WaitForSeconds(cardPlayDelay);
  }




  private void HandleGameOver()
  {
    string winnerName = (currentPlayerIndex >= 0 && currentPlayerIndex < players.Count)
      ? players[currentPlayerIndex].playerName
      : "Player";

    if (gameOverText != null)
    {
      gameOverText.text = $"{winnerName} Wins";
    }

    if (gameOverPanel != null)
    {
      gameOverPanel.SetActive(true);
      if (gameOverZoomRoutine != null) StopCoroutine(gameOverZoomRoutine);
      gameOverZoomRoutine = StartCoroutine(AnimateGameOverZoom());
    }

    Debug.Log($"Winner: {winnerName}");
  }

  public void RestartGame()
  {
    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
  }

  private IEnumerator AnimateGameOverZoom()
  {
    if (gameOverPanel == null) yield break;

    Transform panelTransform = gameOverPanel.transform;
    Vector3 targetScale = Vector3.one * gameOverZoomScale;
    Vector3 startScale = Vector3.one * gameOverZoomStartScale;

    panelTransform.localScale = startScale;

    float duration = Mathf.Max(0.01f, gameOverZoomDuration);
    float elapsed = 0f;

    while (elapsed < duration)
    {
      elapsed += Time.deltaTime;
      float t = Mathf.Clamp01(elapsed / duration);
      float eased = t * t * (3f - 2f * t);
      panelTransform.localScale = Vector3.Lerp(startScale, targetScale, eased);
      yield return null;
    }

    panelTransform.localScale = targetScale;
  }
}