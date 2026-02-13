using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;      // arrastra aquí el jugador
    public float velocidad_suave = 0.125f;


    void Update()
    {
        if (player != null)
        {
            // queremos seguir solo el eje X (horizontal)
            Vector3 posicion_jugador = new Vector3(player.position.x, transform.position.y, transform.position.z);
            Vector3 posicion_suave = Vector3.Lerp(transform.position, posicion_jugador, velocidad_suave);
            transform.position = posicion_suave;
        }
    }
}