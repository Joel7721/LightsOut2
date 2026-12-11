using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using System.Text;

public class RoomSceneManager : MonoBehaviourPunCallbacks
{
    [SerializeField]
    private TextMeshProUGUI textRoomName;

    [SerializeField]
    private TextMeshProUGUI textPlayerList;

    [SerializeField]
    private Button buttonStartGame;

    [SerializeField]
    private Image panelToChangeColor;

    void Start()
    {

        ResetScore();

        // If for some reason we are not in a room, go back to the lobby.
        if (PhotonNetwork.CurrentRoom == null)
        {
            SceneManager.LoadScene("LobbyScene");
            return; // THIS IS THE FIX. It stops the function here.
        }

        // If we are in a room, update the UI.
        textRoomName.text = "Room: " + PhotonNetwork.CurrentRoom.Name;
        UpdatePlayerList();
    }

    // This is called by Photon every time a player enters or leaves,
    // or when the Master Client changes.
    private void UpdatePlayerList()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Players:");

        // Loop through all players in the room and display their nickname.
        foreach (var player in PhotonNetwork.CurrentRoom.Players.Values)
        {
            sb.AppendLine("- " + player.NickName);
        }
        textPlayerList.text = sb.ToString();

        // Only the player who is the "Master Client" can start the game.
        if (buttonStartGame != null)
        {
            buttonStartGame.interactable = PhotonNetwork.IsMasterClient;
        }
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        UpdatePlayerList();
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        UpdatePlayerList();
    }

    public override void OnMasterClientSwitched(Player newMasterClient)
    {
        UpdatePlayerList();
    }

    // This is called by the "Start Game" button's OnClick event.
    public void OnClickStartGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    // This is called by the "Leave Room" button's OnClick event.
    public void OnClickLeaveRoom()
    {
        PhotonNetwork.LeaveRoom();
    }

    // This is automatically called by Photon after LeaveRoom() completes.
    public override void OnLeftRoom()
    {
        SceneManager.LoadScene("LobbyScene");
    }

    //Changes the color of the background
    public void OnClickChangeColor()
    {
        panelToChangeColor.color = Random.ColorHSV();
    }
    /*
    void ResetScore()
    {
        var properties = new ExitGames.Client.Photon.Hashtable();

        properties["eliminations"] = 0;

        PhotonNetwork.LocalPlayer.SetCustomProperties(properties);
    }*/

    void ResetScore()
    {
        var properties = new ExitGames.Client.Photon.Hashtable();

        properties["wins"] = 0;

        PhotonNetwork.LocalPlayer.SetCustomProperties(properties);
    }
}