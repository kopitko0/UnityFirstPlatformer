
using UnityEngine;

public class BirdController : MonoBehaviour
{
    private float birdSpeed = 0.06f;


    // Update is called once per frame
    private void FixedUpdate()
    {
        transform.Translate(Vector2.left * birdSpeed);

        if(transform.position.x < -15f)
        {
            Destroy(gameObject);
        }
    }
}
