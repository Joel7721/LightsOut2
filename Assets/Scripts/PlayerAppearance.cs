using UnityEngine;
using Photon.Pun;

public class PlayerAppearance : MonoBehaviourPun
{
    public Sprite[] playerSprites;
    public SpriteRenderer spriteRenderer;

    void Start()
    {
        int playerIndex = photonView.Owner.ActorNumber - 1;

        playerIndex = playerIndex % playerSprites.Length;

        spriteRenderer.sprite = playerSprites[playerIndex];
    }
}