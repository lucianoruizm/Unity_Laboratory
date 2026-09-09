using UnityEngine;
using UnityEngine.Playables;

// A behaviour that is attached to a playable
public class Player : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody rb;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        Debug.Log("Player Awake");
    }

    private void Update()
    {
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(moveHorizontal*speed, rb.velocity.y, moveVertical*speed);
        rb.velocity = movement;
    }
}
