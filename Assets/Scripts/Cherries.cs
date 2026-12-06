using UnityEngine;

public class Cherries : MonoBehaviour
{

    private SpriteRenderer sr;
    private CircleCollider2D circle;

    public GameObject collected;
    private const int score = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        circle = GetComponent<CircleCollider2D>();
    }


    void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
        {
            if (sr != null) sr.enabled = false;
            if (circle != null) circle.enabled = false;

            if (collected != null) collected.SetActive(true);

            if (GameManager1.instance != null)
            {
                GameManager1.instance.AddScore(score);
            }

            Destroy(gameObject, 0.25f);
        }
    }
}
