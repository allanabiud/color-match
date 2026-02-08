using UnityEngine;

[CreateAssetMenu(fileName = "New Card", menuName = "ColorMatch/Card Data")]
public class CardData : ScriptableObject
{
  public CardColor color;
  public CardType type;
  public int value;
  public Sprite cardSprite;

  public bool CanPlayOn(CardData topCard, CardColor activeColor)
  {
    if (type == CardType.Wild || type == CardType.WildDraw4)
      return true;

    if (color == activeColor)
      return true;

    if (type == topCard.type && type != CardType.Number)
      return true;

    if (type == CardType.Number && topCard.type == CardType.Number && value == topCard.value)
      return true;

#if UNITY_EDITOR
    Debug.Log($"Card {this.name} ({this.color} {this.type} {this.value}) is NOT playable on {topCard.name} ({topCard.color} {topCard.type} {topCard.value}). Active Color: {activeColor}.");
#endif
    return false;
  }
}