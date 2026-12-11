using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using System.Linq;
using System.Text;
using Hashtable = ExitGames.Client.Photon.Hashtable;

public class LeaderboardManager : MonoBehaviourPunCallbacks
{
    public TextMeshProUGUI leaderboardText;

    public const string ScoreKey = "wins";

    void Start()
    {
        UpdateLeaderboard();
    }

    public static int GetScore(Player player)
    {
        if (player.CustomProperties.TryGetValue(
            ScoreKey, out object value) && value is int score)
        {
            return score;
        }

        return 0;
    }

    public void UpdateLeaderboard()
    {
        if (!PhotonNetwork.InRoom || leaderboardText == null)
            return;

        var rankedPlayers = PhotonNetwork.PlayerList
            .OrderByDescending(player => GetScore(player))
            .ThenBy(player => player.ActorNumber)
            .ToList();

        StringBuilder text = new StringBuilder();

        text.AppendLine("WINS LEADERBOARD");
        text.AppendLine();

        for (int i = 0; i < rankedPlayers.Count; i++)
        {
            Player player = rankedPlayers[i];

            text.AppendLine(
                $"{i + 1}. {player.NickName}: {GetScore(player)} Wins"
            );

        }

        leaderboardText.text = text.ToString();
    }

    public override void OnPlayerPropertiesUpdate(
        Player targetPlayer, Hashtable changedProps)
    {
        if (changedProps.ContainsKey(ScoreKey))
        {
            UpdateLeaderboard();
        }
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        UpdateLeaderboard();
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        UpdateLeaderboard();
    }
}