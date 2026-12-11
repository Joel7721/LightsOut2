using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using Photon.Realtime;

public class GameSceneManager : MonoBehaviourPunCallbacks
{
    // FIX #3: Initialized the list to prevent null reference errors.
    [SerializeField]
    List<string> messageList = new List<string>();

    [SerializeField]
    TextMeshProUGUI messageText;

    private PhotonView _pv;

    public Dictionary<Player, bool> alivePlayerMap = new Dictionary<Player, bool>();


    //map bounderies
    public float minSpawnX = -8f;
    public float maxSpawnX = 8f;

    public float minSpawnY = -4f;
    public float maxSpawnY = 4f;

    private static string winnerMessage = "";

    /*void Start()
    {
        _pv = this.gameObject.GetComponent<PhotonView>();

        if (PhotonNetwork.CurrentRoom == null)
        {
            SceneManager.LoadScene("LobbyScene");
            return;
        }
        else
        {
            //InitGame();
            StartCoroutine(DelayInit(0.5f));
        }
    }*/

    //Updated start
    void Start()
    {
        _pv = this.gameObject.GetComponent<PhotonView>();

        if (PhotonNetwork.CurrentRoom == null)
        {
            SceneManager.LoadScene("LobbyScene");
            return;
        }
        else
        {
            if (!string.IsNullOrEmpty(winnerMessage))
            {
                messageList.Clear();
                messageList.Add(winnerMessage);
                UpdateMessage();

                winnerMessage = "";
            }

            StartCoroutine(DelayInit(0.5f));
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (PhotonNetwork.InRoom)
            {
                PhotonNetwork.LeaveRoom();
            }
        }
    }

    IEnumerator DelayInit(float sec)
    {
        yield return new WaitForSeconds(sec);
        InitGame();
    }

    public void InitGame()
    {
        alivePlayerMap.Clear(); // Clear old data for a new round
        foreach (var player in PhotonNetwork.CurrentRoom.Players.Values)
        {
            alivePlayerMap[player] = true;
        }

        //float spawnPointX = Random.Range(-5, 5);
        //float spawnPointY = 1;
        float spawnPointX = Random.Range(minSpawnX, maxSpawnX);
        float spawnPointY = Random.Range(minSpawnY, maxSpawnY);
        PhotonNetwork.Instantiate("PhotonPlayer", new Vector3(spawnPointX, spawnPointY, 0), Quaternion.identity);
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        alivePlayerMap[newPlayer] = true;
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        // FIX #5: Cleaned up the logic for when a player leaves.
        if (alivePlayerMap.ContainsKey(otherPlayer))
        {
            alivePlayerMap.Remove(otherPlayer);
        }

        if (PhotonNetwork.CurrentRoom.PlayerCount <= 1)
        {
            PhotonNetwork.LeaveRoom();
        }

        // The Master Client should check if the game is now over.
        if (PhotonNetwork.IsMasterClient)
        {
            CheckGameOver(); //updated
        }
    }

    /*public override void OnLeftRoom()
    {
        SceneManager.LoadScene("LobbyScene");
    }*/
    public override void OnLeftRoom()
    {
        winnerMessage = "";
        SceneManager.LoadScene("LobbyScene");
    }

    //addition

    // This is called from the PlayerController when that player dies.
    public void CallRpcLocalPlayerDead()
    {
        _pv.RPC("RpcLocalPlayerDead", RpcTarget.All);
    }

    [PunRPC]
    void RpcLocalPlayerDead(PhotonMessageInfo info)
    {
        // Use info.Sender to safely identify which player sent this "I'm dead" message.
        if (alivePlayerMap.ContainsKey(info.Sender))
        {
            alivePlayerMap[info.Sender] = false;
        }

        // Only the Master Client decides if the game is over.
        if (PhotonNetwork.IsMasterClient)
        {
            CheckGameOver();
            
        }
    }
    /*
    bool CheckGameOver()
    {
        int aliveCount = 0;
        foreach (bool isAlive in alivePlayerMap.Values)
        {
            if (isAlive) aliveCount++;
        }

        if (aliveCount <= 1)
        {
            Debug.Log("Game Over! Loading next level for everyone.");
            // FIX #2: Use PhotonNetwork.LoadLevel to sync scene changes for ALL players.
            //PhotonNetwork.LoadLevel("GameScene2"); // Assuming you have a "GameScene2"
            CallRpcReloadGame();
            return true;
        }




        return false;
    }*/

    //Updated bool checkgame over to reflect who won

    bool CheckGameOver()
    {
        int aliveCount = 0;
        string winnerName = "";
        Player winningPlayer = null;

        foreach (var player in alivePlayerMap)
        {
            if (player.Value)
            {
                aliveCount++;
                winnerName = player.Key.NickName;
                winningPlayer = player.Key;
            }
        }

        if (aliveCount <= 1)
        {
            Debug.Log("Game Over!");

            if (aliveCount == 1)
            {
                AddWin(winningPlayer);
            }

            CallRpcReloadGame(winnerName);

            return true;
        }

        return false;
    }


    // --- Chat Message Functions ---
    public void CallRpcSendMessageToAll(string message)
    {
        _pv.RPC("RpcSendMessage", RpcTarget.All, message);
    }

    [PunRPC]
    void RpcSendMessage(string message, PhotonMessageInfo info)
    {
        if (messageList.Count >= 4)
        {
            messageList.RemoveAt(0);
        }

        // Add the sender's name to the message for clarity.
        messageList.Add($"[{info.Sender.NickName}]: {message}");
        UpdateMessage();
    }

    void UpdateMessage()
    {
        if (messageText != null)
        {
            messageText.text = string.Join("\n", messageList);
        }
    }

    /*
    void CallRpcReloadGame()
    {
        _pv.RPC("ReloadGame", RpcTarget.All);

    }
    [PunRPC]
    void ReloadGame(PhotonMessageInfo info)
    {
        //SceneManager.LoadScene("GameScene");
        PhotonNetwork.LoadLevel("GameScene");
    }*/

    /*void CallRpcReloadGame(string winnerName)
    {
        _pv.RPC("ReloadGame", RpcTarget.All, winnerName);
    }*/

    void CallRpcReloadGame(string winnerName)
    {
        _pv.RPC("ReloadGame", RpcTarget.AllViaServer, winnerName);
    }
    /*
    [PunRPC]
    void ReloadGame(string winnerName)
    {
        if (!string.IsNullOrEmpty(winnerName))
        {
            winnerMessage = $"{winnerName} won the game!";
        }
        else
        {
            winnerMessage = "The game ended in a draw!";
        }

        PhotonNetwork.LoadLevel("GameScene");
    }*/

    [PunRPC]
    void ReloadGame(string winnerName)
    {
        if (!string.IsNullOrEmpty(winnerName))
        {
            winnerMessage = $"{winnerName} won the game!";
        }
        else
        {
            winnerMessage = "The game ended in a draw!";
        }

        Debug.Log("Saved winner message: " + winnerMessage);

        if (PhotonNetwork.IsMasterClient)
        {
            string currentScene = SceneManager.GetActiveScene().name;

            if (currentScene == "GameScene")
            {
                PhotonNetwork.LoadLevel("GameScene2");
            }
            else if (currentScene == "GameScene2")
            {
                PhotonNetwork.LoadLevel("GameScene");
            }
        }
    }

    public void AddWin(Player winningPlayer)
    {
        if (!PhotonNetwork.IsMasterClient)
            return;

        if (winningPlayer == null)
            return;

        int currentWins =
            LeaderboardManager.GetScore(winningPlayer);

        var properties = new ExitGames.Client.Photon.Hashtable();

        properties["wins"] = currentWins + 1;

        winningPlayer.SetCustomProperties(properties);
    }

}