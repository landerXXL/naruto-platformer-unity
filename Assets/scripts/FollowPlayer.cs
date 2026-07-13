using Unity.VisualScripting;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    private Transform miTransform;
    public Transform posJugador;
    public float difJugador;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        miTransform = this.transform;
    }

    // Update is called once per frame
    void Update()
    {
        miTransform.position = new Vector3(posJugador.position.x + difJugador, posJugador.position.y, -10);
    }
}
