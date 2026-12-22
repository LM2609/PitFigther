using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public float speed = 2f;
    public Transform[] points;

    private int i;

    void Start()
    {
        //sets the platform to the first poit
        transform.position = points[0].position;
    }

    void Update()
    {
        //checks if the platform has arrived at the next point
        if (Vector2.Distance(transform.position, points[i].position) < 0.01f)
        {
            //adds 1 to i
            i++;

            //checks if it has reached the final point
            if (i == points.Length)
            {
                //resets the point
                i = 0;
            }
        }

        //moves the platform from its current position towards its next point
        transform.position = Vector2.MoveTowards(transform.position, points[i].position, speed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //checks if the object is the player
        if (collision.gameObject.tag == "Player")
        {
            //makes the player a child of the platform
            collision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        //checks if the object is the player
        if (collision.gameObject.tag == "Player")
        {
            //removes the player as a child
            collision.transform.SetParent(null);
        }
    }
}
