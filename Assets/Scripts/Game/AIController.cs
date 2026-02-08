using UnityEngine;
using System.Collections.Generic;

public enum AiDifficulty
{
  Easy,
  Medium,
  Hard
}

public static class AIController
{
  public static CardData ChooseCard(List<CardData> hand, CardData topCard, CardColor activeColor, AiDifficulty difficulty)
  {
    if (hand == null || hand.Count == 0 || topCard == null) return null;

    List<CardData> playable = new List<CardData>();
    for (int i = 0; i < hand.Count; i++)
    {
      CardData card = hand[i];
      if (card != null && card.CanPlayOn(topCard, activeColor))
      {
        playable.Add(card);
      }
    }

    if (playable.Count == 0) return null;

    if (difficulty == AiDifficulty.Easy)
    {
      int randomIndex = Random.Range(0, playable.Count);
      return playable[randomIndex];
    }

    CardColor preferredColor = ChooseWildColor(hand);
    int bestScore = int.MinValue;
    List<CardData> bestCards = new List<CardData>();

    for (int i = 0; i < playable.Count; i++)
    {
      CardData card = playable[i];
      int score = ScoreCard(card, topCard, activeColor, preferredColor, difficulty);

      if (score > bestScore)
      {
        bestScore = score;
        bestCards.Clear();
        bestCards.Add(card);
      }
      else if (score == bestScore)
      {
        bestCards.Add(card);
      }
    }

    int pickIndex = Random.Range(0, bestCards.Count);
    return bestCards[pickIndex];
  }

  public static CardColor ChooseWildColor(List<CardData> hand)
  {
    if (hand == null || hand.Count == 0) return CardColor.Red;

    int[] counts = new int[4];
    for (int i = 0; i < hand.Count; i++)
    {
      CardData card = hand[i];
      if (card == null) continue;

      switch (card.color)
      {
        case CardColor.Red:
          counts[0]++;
          break;
        case CardColor.Blue:
          counts[1]++;
          break;
        case CardColor.Green:
          counts[2]++;
          break;
        case CardColor.Yellow:
          counts[3]++;
          break;
      }
    }

    int maxIndex = 0;
    for (int i = 1; i < counts.Length; i++)
    {
      if (counts[i] > counts[maxIndex]) maxIndex = i;
    }

    switch (maxIndex)
    {
      case 1:
        return CardColor.Blue;
      case 2:
        return CardColor.Green;
      case 3:
        return CardColor.Yellow;
      default:
        return CardColor.Red;
    }
  }

  private static int ScoreCard(CardData card, CardData topCard, CardColor activeColor, CardColor preferredColor, AiDifficulty difficulty)
  {
    int score = 0;
    bool isWild = card.type == CardType.Wild || card.type == CardType.WildDraw4;

    if (!isWild && card.color == activeColor) score += 3;

    if (card.type == topCard.type && card.type != CardType.Number) score += 2;
    if (card.type == CardType.Number && topCard.type == CardType.Number && card.value == topCard.value) score += 1;

    if (difficulty == AiDifficulty.Medium)
    {
      if (IsActionCard(card)) score += 1;
    }
    else if (difficulty == AiDifficulty.Hard)
    {
      score += GetActionWeight(card);
      if (!isWild && card.color == preferredColor) score += 1;
    }

    return score;
  }

  private static bool IsActionCard(CardData card)
  {
    return card.type != CardType.Number;
  }

  private static int GetActionWeight(CardData card)
  {
    switch (card.type)
    {
      case CardType.WildDraw4:
        return 6;
      case CardType.Draw2:
        return 4;
      case CardType.Skip:
        return 3;
      case CardType.Reverse:
        return 2;
      case CardType.Draw1:
        return 2;
      case CardType.Wild:
        return 1;
      default:
        return 0;
    }
  }
}
