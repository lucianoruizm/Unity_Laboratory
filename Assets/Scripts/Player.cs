using UnityEngine;
using UnityEngine.Playables;

// A behaviour that is attached to a playable
public class Player : MonoBehaviour
{
    public Rigidbody rigidbody;

    void Start() {
        rigidbody.useGravity = true;
        Debug.Log("Hola Mundo!!!");
    }
}
