using UnityEngine;
using UnityEngine.Playables;

// A behaviour that is attached to a playable
public class PlayerExample : MonoBehaviour
{
    // A reference to the player rigidbody (public so it can be set in the inspector)
    public Rigidbody rigidbody;
    // A reference to the player's mesh renderer (private so it can only be set in code)
    private MeshRenderer rendererRenderer;

    void Start() {
        rigidbody.useGravity = true;
        rendererRenderer = GetComponent<MeshRenderer>();
        rendererRenderer.enabled = false;
        Debug.Log("Hola Mundo!!!");
    } 
}
