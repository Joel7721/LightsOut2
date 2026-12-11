using UnityEngine;
using Photon.Pun;
using HashTable = ExitGames.Client.Photon.Hashtable;
using Photon.Realtime;
using UnityEngine.UI;
using TMPro;
using System.Text;


public class PlayerController : MonoBehaviourPunCallbacks
{
    private Transform _transform;
    public PhotonView _pv;
    private Rigidbody2D _rb;

    public float speed;
    public float sprintMultiplier = 2f;
    public float jumpPower;

    public float bulletPower;
    public int hp;


    GameSceneManager _gm;

    [SerializeField]
    private Image hp_image;

    [SerializeField]

    private TextMeshProUGUI name_Text;

    





    void Start()
    {
        _transform = this.transform;
        _pv = this.gameObject.GetComponent<PhotonView>();
        _rb = this.gameObject.GetComponent<Rigidbody2D>();
        _gm = GameObject.Find("GameSceneManager").GetComponent<GameSceneManager>();

        // This check is slightly different in the video.
        // A better way to handle this is shown in the Update method.
        hp = 100;
        if (_pv.Owner != null && name_Text != null)
        {
            name_Text.text = _pv.Owner.NickName;
        }
        //makes camera follow player
        if (_pv.IsMine)
        {
            Camera.main.GetComponent<CameraFollow>().target = transform;
        }

    }

    void Update()
    {
        if (_pv.IsMine)
        {
            Control();
            /*if (_transform.position.y < -5)
            {
                Dead();
            }*/
        }
    }

    void Control()
    {
        
        //Sprint
        float currentSpeed = speed;
        if (Input.GetKey(KeyCode.LeftShift))
        {
            currentSpeed = speed * sprintMultiplier;
        }
        // --- Horizontal Movement ---
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            // Move the character left
            _transform.position += Vector3.left * currentSpeed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            // Move the character right
            _transform.position += Vector3.right * currentSpeed * Time.deltaTime;
        }

        // --- NEW: Vertical Movement ---
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            // Move the character up
            _transform.position += Vector3.up * currentSpeed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        {
            // Move the character down
            _transform.position += Vector3.down * currentSpeed * Time.deltaTime;
        }

        // --- JUMP: Changed from Z key to Space bar ---
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Apply an upward force for the jump. We only change the y-velocity.
            // Note: Using _rb.velocity is correct here instead of _rb.linearVelocity. They often do the same thing in 2D.
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpPower);
        }
        /*
        // Example Attack Key
        if (Input.GetKeyDown(KeyCode.X))

        {
            Vector3 offset = new Vector3(1f, 0, 0);
            GameObject bulletObj = PhotonNetwork.Instantiate("PhotonBullet", _transform.position + offset, Quaternion.identity);
            Rigidbody2D brb = bulletObj.GetComponent<Rigidbody2D>();
            brb.AddForce(new Vector2(bulletPower, 0));
        }*/

        if (Input.GetKeyDown(KeyCode.X) || Input.GetMouseButtonDown(0))
        {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(
                Input.mousePosition);

            mousePosition.z = _transform.position.z;

            Vector3 direction = (mousePosition - _transform.position).normalized;

            Vector3 offset = direction * 1f;

            GameObject bulletObj = PhotonNetwork.Instantiate(
                "PhotonBullet", _transform.position + offset,
                Quaternion.identity);

            Rigidbody2D brb = bulletObj.GetComponent<Rigidbody2D>();

            brb.AddForce(direction * bulletPower);
        }
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        // Only run this logic on the computer of the player who was hit
        if (_pv != null && _pv.IsMine)
        {
            // Check if the object we collided with is a bullet
            if (other.gameObject.CompareTag("Bullet"))
            {
                // Get the PhotonView directly from the bullet GameObject that hit us
                PhotonView bulletPV = other.gameObject.GetComponent<PhotonView>();

                // Make sure the bullet actually has a PhotonView before proceeding
                if (bulletPV != null)
                {
                    // We only take damage if the bullet is NOT ours
                    if (!bulletPV.IsMine)
                    {
                        HashTable table = new HashTable();
                        hp -= 10;
                        table.Add("hp", hp);
                        PhotonNetwork.LocalPlayer.SetCustomProperties(table);

                        bulletPV.RPC("DestroyBullet", bulletPV.Owner);

                        Debug.Log("Hit by an enemy bullet! HP is now " + hp);

                        // --- THIS IS THE CORRECTED LINE ---
                        // We use the bulletPV we found to get the attacker's name.
                        /*string attackerName = bulletPV.Owner.NickName;
                        string myName = _pv.Owner.NickName; // _pv is our own PhotonView
                        _gm.CallRpcSendMessageToAll($"{attackerName} hit {myName}");

                        if (hp <= 0)
                        {
                            PhotonNetwork.Destroy(this.gameObject);
                            Dead();
                        }*/

                        string attackerName = bulletPV.Owner.NickName;
                        string myName = _pv.Owner.NickName;

                        if (hp <= 0)
                        {
                            _gm.CallRpcSendMessageToAll($"{attackerName} eliminated {myName}");
                            Dead();
                        }
                        else
                        {
                            _gm.CallRpcSendMessageToAll($"{attackerName} hit {myName}");
                        }
                    }
                }
            }
        }
    }

    public void Dead()
    {
        PhotonNetwork.Destroy(this.gameObject);
        _gm.CallRpcLocalPlayerDead();

    }

    public void UpdateHpBar()
    {
        float percent = (float)hp / 100;
        hp_image.transform.localScale = new Vector3(percent, hp_image.transform.localScale.y, hp_image.transform.localScale.z);
    }
    /*
    public override void OnPlayerPropertiesUpdate(Player targetPlayer, HashTable changedProps)
    {
        if (targetPlayer == _pv.Owner)
        {

            hp = (int)changedProps["hp"];
            print(targetPlayer.NickName + ":" + hp.ToString());
            UpdateHpBar();
        }
    }*/

    public override void OnPlayerPropertiesUpdate(Player targetPlayer, HashTable changedProps)
    {
        if (_pv != null &&
            targetPlayer == _pv.Owner &&
            changedProps.ContainsKey("hp"))
        {
            hp = (int)changedProps["hp"];
            print(targetPlayer.NickName + ":" + hp.ToString());
            UpdateHpBar();
        }
    }

    /*
    public void AddScore()
    {
        int currentScore =
            LeaderboardManager.GetScore(PhotonNetwork.LocalPlayer);

        var properties = new ExitGames.Client.Photon.Hashtable();

        properties["eliminations"] = currentScore + 1;

        PhotonNetwork.LocalPlayer.SetCustomProperties(properties);
    }*/
    /*
    public void AddScore(Player scoringPlayer)
    {
        if (scoringPlayer == null)
            return;

        int currentScore =
            LeaderboardManager.GetScore(scoringPlayer);

        var properties = new ExitGames.Client.Photon.Hashtable();

        properties["eliminations"] = currentScore + 1;

        scoringPlayer.SetCustomProperties(properties);
    }*/

}

