using UnityEngine;
using System.Collections;

public partial class GameStateManager
{
  [Header("Wild Color UI")]
  public GameObject wildColorPanel;

  private bool isWaitingForWildColor;

  public IEnumerator WaitForWildColorChoice()
  {
    if (wildColorPanel == null)
    {
      activeColor = CardColor.Red;
      yield break;
    }

    isWaitingForWildColor = true;
    wildColorPanel.SetActive(true);
    IsPlayerInputEnabled = false;

    while (isWaitingForWildColor)
    {
      yield return null;
    }
  }

  public void ChooseWildColorRed() => SetWildColor(CardColor.Red);
  public void ChooseWildColorBlue() => SetWildColor(CardColor.Blue);
  public void ChooseWildColorGreen() => SetWildColor(CardColor.Green);
  public void ChooseWildColorYellow() => SetWildColor(CardColor.Yellow);

  private void SetWildColor(CardColor color)
  {
    activeColor = color;
    isWaitingForWildColor = false;
    if (wildColorPanel != null)
    {
      wildColorPanel.SetActive(false);
    }
  }
}
