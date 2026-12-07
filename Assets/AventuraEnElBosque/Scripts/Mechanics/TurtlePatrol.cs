using UnityEngine;

public class TortugaPatrulla : MonoBehaviour
{
    public Transform jugador;
    public float velocidad = 1.5f;
    public float distanciaRecorrido = 3f;
    public float distanciaDeteccion = 2f;

    private Animator animator;
    private Vector3 posicionInicial;
    private bool mirandoDerecha = false;
    private bool escondida = false;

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

        float limite = mirandoDerecha
            ? posicionInicial.x + distanciaRecorrido
            : posicionInicial.x - distanciaRecorrido;

        float direccion = mirandoDerecha ? 1f : -1f;

        transform.Translate(Vector3.right * direccion * velocidad * Time.deltaTime);

        if ((mirandoDerecha && transform.position.x >= limite) ||
            (!mirandoDerecha && transform.position.x <= limite))
        {
            mirandoDerecha = !mirandoDerecha;

            animator.SetTrigger(mirandoDerecha
                ? "CaminarDerecha"
                : "CaminarIzquierda");
        }
    }
}

