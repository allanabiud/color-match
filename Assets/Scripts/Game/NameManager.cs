using UnityEngine;
using System.Collections.Generic;
using TMPro;
using System.Linq;

public class NameManager : MonoBehaviour
{
    private static readonly string[] PossibleAINames = new string[]
    {
        "Alice", "Bob", "Charlie", "Diana", "Eve", "Frank", "Grace", "Heidi", "Ivan", "Judy",
        "Kevin", "Linda", "Mike", "Nancy", "Oscar", "Peggy", "Quinn", "Rachel", "Steve", "Tina",
        "Uma", "Vance", "Wendy", "Xavier", "Yara", "Zoe"
    };

    [Header("UI References")]
    public TextMeshProUGUI aiLeftNameText;
    public TextMeshProUGUI aiRightNameText;
    public TextMeshProUGUI aiTopNameText;

    public void AssignAINames(List<PlayerController> players)
    {
        List<string> availableAINames = new List<string>(PossibleAINames);
        availableAINames = availableAINames.OrderBy(x => Random.value).ToList();

        int aiNameIndex = 0;
        for (int i = 0; i < players.Count; i++)
        {
            if (players[i].isAI)
            {
                if (aiNameIndex < availableAINames.Count)
                {
                    players[i].playerName = availableAINames[aiNameIndex];
                    if (i == 1 && aiLeftNameText != null) aiLeftNameText.text = players[i].playerName;
                    else if (i == 2 && aiTopNameText != null) aiTopNameText.text = players[i].playerName;
                    else if (i == 3 && aiRightNameText != null) aiRightNameText.text = players[i].playerName;
                    else
                    {
                        Debug.LogWarning($"AI player at index {i} (name: {players[i].playerName}) does not have a specific UI TextMeshProUGUI reference assigned in NameManager.");
                    }
                    aiNameIndex++;
                }
                else
                {
                    Debug.LogWarning($"Not enough unique AI names for all AI players. AI player {i} will not have a random name.", players[i]);
                    players[i].playerName = "AI " + i;
                }
            }
            else
            {
                if (string.IsNullOrEmpty(players[i].playerName))
                {
                     players[i].name = "Player";
                     players[i].playerName = "Player";
                }
            }
        }
    }
}