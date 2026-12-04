
using UnityEngine;

public class FlamingoFly : MonoBehaviour
{
    public Transform jugador;
    public float distanciaDeteccion = 3f;
    public float velocidadVuelo = 5f;
    public float distanciaVuelo = 15f;

    private bool volando = false;
    private Vector3 posicionInicial;
    private float recorrido = 0f;

    void Start()
    {
        posicionInicial = transform.position;
    }

    void Update()
    {
        if (!volando)
        {
            if (jugador != null &&
                Vector2.Distance(transform.position, jugador.position) <= distanciaDeteccion)
            {
                volando = true;
            }
            return;
        }

        float movimiento = velocidadVuelo * Time.deltaTime;
        transform.Translate(Vector3.right * movimiento);
        recorrido += movimiento;

        if (recorrido >= distanciaVuelo)
        {
            Destroy(gameObject);
        }
    }
}

