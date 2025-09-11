using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Vector2 direction;
    private float speed = 5f;
    private float jumpForce = 8f;
    private Rigidbody2D rb2d;
    public bool canJump;
    public int Health;
    private Vector3 originalScale;
    private bool isNearSword = false;
    private GameObject swordObject;

    void Start()
    {
        rb2d = gameObject.GetComponent<Rigidbody2D>();
        originalScale = transform.localScale;
    }

    void Update()
    {
        direction.x = Input.GetAxisRaw("Horizontal");
        direction.y = Input.GetAxisRaw("Vertical");
        transform.Translate(direction * (speed * Time.deltaTime));

        if (direction.x < 0)
        {
            transform.localScale = new Vector3(-(originalScale.x), originalScale.y, originalScale.z);
        }
        else if (direction.x > 0)
        {
            transform.localScale = new Vector3(originalScale.x, originalScale.y, originalScale.z);
        }

        if (Input.GetKeyDown(KeyCode.Space) && canJump == true)
        {
            rb2d.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            canJump = false;
        }

        if (isNearSword && Input.GetKeyDown(KeyCode.F))
        {
            PickUpSword();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            canJump = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Sword"))
        {
            isNearSword = true;
            swordObject = collision.gameObject;
        }

        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Health--;
            if (Health <= 0)
            {
                Application.LoadLevel(Application.loadedLevel);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Sword"))
        {
            isNearSword = false;
            swordObject = null;
        }
    }

    private void PickUpSword()
    {
        if (swordObject != null)
        {
            Destroy(swordObject);
        }
    }
}
