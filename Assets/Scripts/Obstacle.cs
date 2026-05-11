using UnityEngine;
//hi
public class Obstacle : MonoBehaviour
{
    public float minSize = 0.7f;
    public float maxSize = 2f;
    Rigidbody2D rb;
    public float minSpeed = 150f;
    public float maxSpeed = 350f;
    public float maxSpin = 10f;
    public float minVelocity = 10f;
    public float maxVelocity = 100;
    public GameObject BounceEffect;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Random obstacle size
        float RandomSize = Random.Range(minSize, maxSize);
        transform.localScale = new Vector3(RandomSize, RandomSize, 1);

        //random speed and spin
        float RandomSpeed = Random.Range(minSpeed, maxSpeed) / RandomSize;
        float RandomSpin = Random.Range(-maxSpin, maxSpin);
        Vector2 RandomDirection = Random.insideUnitCircle;
        rb = GetComponent<Rigidbody2D>();
        rb.AddForce(RandomDirection * RandomSpeed);
        rb.AddTorque(RandomSpin);
    }

    // Update is called once per frame
    void Update()
    {
        //min max velocity
        if (rb.linearVelocity.magnitude >= maxVelocity)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxVelocity;
        }
        if (rb.linearVelocity.magnitude <= minVelocity)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * minVelocity;
        }


    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Rigidbody2D otherBounce = collision.rigidbody;

        //avoid error
        if (otherBounce == null)
            return;

        //make effear appear at contact point
        Vector2 contactPoint = collision.contacts[0].point;

        //make size of effect depent on velocity
        float scale = rb.linearVelocity.magnitude * 0.1f;
        BounceEffect.transform.localScale = Vector3.one * scale;

        //choose effect
        if (rb.linearVelocity.magnitude > otherBounce.linearVelocity.magnitude)
        {
            // create effect,gameobject and destroy
            GameObject effect = Instantiate(BounceEffect, contactPoint, Quaternion.identity);
            Destroy(effect, 1f);
        }
        
    }
}
