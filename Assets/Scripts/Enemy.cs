using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float Speed;
    private float direction = 0.09f;
    //private float directionX;

    public Transform pontoA;
    public Transform pontoB;

    private Rigidbody2D rig;
    private bool movingRight = true;
    private bool isDead = false;

    public int damage = 1;
    public int health = 2;
    public int scoreValue = 20;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rig = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Player player = collision.gameObject.GetComponent<Player>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }
        }
    }

    public void EnermyTakeDamage(int damage)
    {
        if (isDead) return;

        health -= damage;

        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        if (GameManager1.instance != null)
        {
            GameManager1.instance.AddScore(scoreValue);
        }

        if (GameManager1.instance != null)
        {
            GameManager1.instance.OnEnemyDefeated();
        }

        Destroy(gameObject);
    }

    void Move()
    {
    

        if (movingRight == true)
        {
            direction = 0.09f;
            if (transform.position.x >= pontoB.position.x)
            {
                movingRight = false;
                transform.eulerAngles = new Vector3(0f, 180f, 0f);
            }
        }

        if (movingRight == false)
        {
            direction = -0.09f;
            if (transform.position.x <= pontoA.position.x)
            {
                movingRight = true;
                transform.eulerAngles = new Vector3(0f, 0f, 0f);
            }
        }

        Vector3 movement = new Vector3(direction, 0f, 0f);
        transform.position += movement * Time.deltaTime * Speed;
    }
}

