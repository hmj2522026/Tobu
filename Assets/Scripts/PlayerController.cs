using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [SerializeField] Rigidbody2D player;
    [SerializeField] float jumpForce = 100.0f;
    [SerializeField] float speed;
    [SerializeField] float backSpeed;
    [SerializeField] AudioSource playerAudio;
    [SerializeField] AudioClip jumpSE;

    private void Jump(float jumpForce)
    {
        player.AddForce(new Vector2(0, jumpForce));
        this.playerAudio.PlayOneShot(this.jumpSE);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Wall"))
        {
            this.transform.localScale = new Vector3(this.transform.localScale.x * -1,1,1);
            if (this.transform.localScale.x == 1)
            {
                player.velocity = new Vector2(speed, 0);
            }
            if (this.transform.localScale.x == -1)
            {
                player.velocity = new Vector2(backSpeed, 0);
            }
            Jump(jumpForce);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Thumbnail")
        {
            SceneManager.LoadScene("GameScene");
        }

        if(collision.tag == "Goal")
        {
            SceneManager.LoadScene("ClearScene");
        }
    }


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.D))
        {
            player.velocity = new Vector2(speed, 0);
            Jump(jumpForce);
            this.transform.localScale = new Vector3(1, 1, 1);
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            player.velocity = new Vector2(backSpeed, 0);
            Jump(jumpForce);
            this.transform.localScale = new Vector3(-1, 1, 1);
        }
    }
}
