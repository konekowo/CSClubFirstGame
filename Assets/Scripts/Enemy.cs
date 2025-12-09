using UnityEngine;

public class Enemy : MonoBehaviour
{
    public GameObject startPath;
    public GameObject endPath;
    public float pointReachTreshold = 0.5f;
    public float speed = 5;
    public float jumpForce = 5;
    private Rigidbody2D rb;
    public bool reachedEndPath = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!reachedEndPath)
        {
            if (Mathf.Abs(transform.position.x - endPath.transform.position.x) < pointReachTreshold)
            {
                reachedEndPath = true;
            } else {
                if (transform.position.x > endPath.transform.position.x)
                    rb.AddForce(Vector2.left * speed * Time.deltaTime, ForceMode2D.Impulse);
                else if (transform.position.x < endPath.transform.position.x)
                    rb.AddForce(Vector2.right * speed * Time.deltaTime, ForceMode2D.Impulse);
            }
        }
        else
        {
            if (Mathf.Abs(transform.position.x - startPath.transform.position.x) < pointReachTreshold)
            {
                reachedEndPath = false;
            } else {
                if (transform.position.x > startPath.transform.position.x)
                    rb.AddForce(Vector2.left * speed * Time.deltaTime, ForceMode2D.Impulse);
                else if (transform.position.x < startPath.transform.position.x)
                    rb.AddForce(Vector2.right * speed * Time.deltaTime, ForceMode2D.Impulse);
            }
        }
    }
}
