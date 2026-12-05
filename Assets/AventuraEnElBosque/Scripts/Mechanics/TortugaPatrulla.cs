
using UnityEngine;

public class TortugaPatrulla : MonoBehaviour
{
    public Transform jugador;
    public float velocidad = 1.5f;
    public float distanciaRecorrido = 3f;
    public float distanciaDeteccion = 2f;

    private Animator animator;
    private Vector3 posicionInicial;
    private bool escondida = false;
    private bool derecha = true;

    void Start()
    {
        animator = GetComponent<Animator>();
        posicionInicial = transform.position;
    }

    void Update()
    {
        if (escondida) return;

        if (jugador != null &&
            Vector2.Distance(transform.position, jugador.position) <= distanciaDeteccion)
        {
            escondida = true;
            animator.SetTrigger("Esconderse");
            return;
        }

        float limite = derecha
            ? posicionInicial.x + distanciaRecorrido
            : posicionInicial.x - distanciaRecorrido;

        transform.Translate(Vector3.right * (derecha ? 1 : -1) * velocidad * Time.deltaTime);

        if ((derecha && transform.position.x >= limite) ||
            (!derecha && transform.position.x <= limite))
        {
            derecha = !derecha;
            animator.SetTrigger(derecha ? "CaminarDerecha" : "CaminarIzquierda");
        }
    }
}

