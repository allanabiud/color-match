using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public partial class TurnManager : MonoBehaviour
{
    private GameStateManager gameStateManager;
    private DeckController deckController;
    private List<PlayerController> players;

    private CardData currentTopCard;
    private CardColor currentActiveColor;

    public CardData CurrentTopCard => currentTopCard;
    public CardColor CurrentActiveColor => currentActiveColor;

    private bool isClockwise = true;
    private bool skipNextTurn = false;
    public float turnStartDelay = 0.5f;
    public float drawPenaltyStartDelay = 0.3f;
    public float drawPenaltyInterval = 0.05f;

    private Coroutine turnStartRoutine;

    public void Initialize(GameStateManager gsm, DeckController dc, List<PlayerController> p)
    {
        gameStateManager = gsm;
        deckController = dc;
        players = p;

        foreach (PlayerController player in players)
        {
            player.DisableTurnIndicator();
        }

        SetupReverseIcon();
        UpdateArrowPanelRotation();
    }

    public void StartNextTurn(int currentPlayerIndex, CardData topCard, CardColor activeColor)
    {
        gameStateManager.currentPlayerIndex = currentPlayerIndex;
        currentTopCard = topCard;
        currentActiveColor = activeColor;
        DetermineNextPlayer();
    }

    public IEnumerator ProcessPlayedCard(CardData card, int playerIndex)
    {
        currentTopCard = card;
        if (card.type == CardType.Wild || card.type == CardType.WildDraw4)
        {
            if (players[playerIndex].isAI)
            {
                currentActiveColor = AIController.ChooseWildColor(players[playerIndex].hand);
                Debug.Log($"AI chose {currentActiveColor} after playing a Wild card.");
            }
            else
            {
                yield return StartCoroutine(gameStateManager.WaitForWildColorChoice());
                currentActiveColor = gameStateManager.activeColor;
            }
        }
        else
        {
            currentActiveColor = card.color;
        }

        int nextIndex = (playerIndex + (isClockwise ? 1 : -1) + players.Count) % players.Count;
        int drawCount = 0;

        switch (card.type)
        {
            case CardType.Skip:
                skipNextTurn = true;
                ShowActionIcon(players[nextIndex], skipIcons, card.color);
                break;
            case CardType.Reverse:
                isClockwise = !isClockwise;
                UpdateArrowPanelRotation();
                ShowReverseIcon(card.color);
                break;
            case CardType.Draw1:
                drawCount = 1;
                ShowActionIcon(players[nextIndex], draw1Icons, card.color);
                break;
            case CardType.Draw2:
                drawCount = 2;
                skipNextTurn = true;
                ShowActionIcon(players[nextIndex], draw2Icons, card.color);
                break;
            case CardType.WildDraw4:
                drawCount = 4;
                skipNextTurn = true;
                ShowActionIcon(players[nextIndex], draw4Icons, currentActiveColor);
                break;
        }

        if (drawCount > 0)
        {
            if (drawPenaltyStartDelay > 0f)
            {
                yield return new WaitForSeconds(drawPenaltyStartDelay);
            }
            yield return StartCoroutine(DrawCardsToPlayer(nextIndex, drawCount));
        }

        DetermineNextPlayer();
    }

    private IEnumerator DrawCardsToPlayer(int playerIndex, int count)
    {
        PlayerController target = players[playerIndex];
        float waitTime = Mathf.Max(0.01f, target.drawAnimationDuration) + drawPenaltyInterval;

        for (int i = 0; i < count; i++)
        {
            CardData card = deckController.DrawCard();
            target.AddCardToHandAnimated(card, deckController.drawPileTransform);
            yield return new WaitForSeconds(waitTime);
            target.UpdateHandLayout();
        }

        if (target.drawAnimationDuration > 0f)
        {
            yield return new WaitForSeconds(target.drawAnimationDuration);
        }
        target.UpdateHandLayoutImmediate();
    }


    private void DetermineNextPlayer()
    {
        int previousPlayerIndex = gameStateManager.currentPlayerIndex;

        int direction = isClockwise ? 1 : -1;
        gameStateManager.currentPlayerIndex = (gameStateManager.currentPlayerIndex + direction + players.Count) % players.Count;

        if (previousPlayerIndex != -1)
        {
            players[previousPlayerIndex].DisableTurnIndicator();
        }

        if (previousPlayerIndex != -1 && !players[previousPlayerIndex].isAI)
        {
            players[previousPlayerIndex].ResetHandVisuals();
        }

        if (skipNextTurn)
        {
            Debug.Log($"Skipping Player {players[gameStateManager.currentPlayerIndex].playerName}");
            skipNextTurn = false;
            DetermineNextPlayer();
            return;
        }

        players[gameStateManager.currentPlayerIndex].EnableTurnIndicator();

        if (turnStartRoutine != null) StopCoroutine(turnStartRoutine);
        turnStartRoutine = StartCoroutine(ProcessTurnStart());
    }

    private IEnumerator ProcessTurnStart()
    {
        int turnIndex = gameStateManager.currentPlayerIndex;
        gameStateManager.IsPlayerInputEnabled = false;
        yield return new WaitForSeconds(turnStartDelay);

        if (gameStateManager.currentPlayerIndex != turnIndex) yield break;

        if (players[gameStateManager.currentPlayerIndex].isAI)
        {
            gameStateManager.ChangeState(GameStateManager.GameState.AITurn);
        }
        else
        {
            gameStateManager.ChangeState(GameStateManager.GameState.PlayerTurn);
            gameStateManager.IsPlayerInputEnabled = true;
        }
    }

    public IEnumerator HandleAITurn()
    {
        int aiIndex = gameStateManager.currentPlayerIndex;
        yield return new WaitForSeconds(1.5f);

        if (gameStateManager.currentState != GameStateManager.GameState.AITurn) yield break;
        if (gameStateManager.currentPlayerIndex != aiIndex) yield break;
        if (!players[aiIndex].isAI) yield break;

        PlayerController currentAI = players[aiIndex];
        CardData cardToPlay = currentAI.ChooseCard(currentTopCard, currentActiveColor, gameStateManager.aiDifficulty);

        if (cardToPlay != null)
        {
            yield return gameStateManager.StartCoroutine(gameStateManager.PlayCard(cardToPlay));
        }
        else
        {
            currentAI.AddCardToHandAnimated(deckController.DrawCard(), deckController.drawPileTransform);
            gameStateManager.ChangeState(GameStateManager.GameState.NextTurn);
        }
    }
}