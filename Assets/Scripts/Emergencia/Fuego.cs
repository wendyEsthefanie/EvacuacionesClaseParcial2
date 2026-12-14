using System.Collections;
using UnityEngine;

public class Fuego : MonoBehaviour
{
    [Header("Partes del fuego")]
    [SerializeField] ParticleSystem llamas;
    [SerializeField] ParticleSystem humo;
    [SerializeField] Light luz;
    [SerializeField] AudioSource sonido;

    [Header("Tipo y Extinción")]
    [SerializeField] bool esFuegoGrande = false; // Si es true, el extintor NO lo apaga
    [SerializeField] float resistenciaExtintor = 2.5f;

    [Tooltip("Usa la resistencia como segundos de impacto y permite apagar el foco tras crecer.")]
    [SerializeField] bool extincionPorTiempo;

    [Header("Propagación")]
    [SerializeField] bool puedePropagarse = true;
    [SerializeField] float tiempoParaCrecer = 12f;
    [SerializeField] float escalaMaxima = 1.8f;
    [SerializeField] Fuego[] siguientesFocos; // Otros focos que encenderá después

    [Header("Luz")]
    [SerializeField] float intensidadLuz = 3f;
    [SerializeField] float velocidadParpadeo = 8f;

    bool encendido;
    float saludFuego;
    SaludJugador jugadorDentro;
    Collider col;

    void Awake()
    {
        col = GetComponent<Collider>();
        saludFuego = resistenciaExtintor;
        if (luz != null) luz.enabled = false;
    }

    public void Encender()
    {
        if (encendido) return;
        encendido = true;
        saludFuego = resistenciaExtintor;
        if (col != null) col.enabled = true;
        if (llamas != null) llamas.Play();
        if (humo != null) humo.Play();
        if (luz != null) luz.enabled = true;
        if (sonido != null) sonido.Play();

        if (puedePropagarse)
        {
            StartCoroutine(CorrutinaPropagacion());
        }
    }

    IEnumerator CorrutinaPropagacion()
    {
        Vector3 escalaInicial = transform.localScale;
        Vector3 escalaObjetivo = escalaInicial * escalaMaxima;
        float t = 0f;

        while (t < tiempoParaCrecer && encendido)
        {
            t += Time.deltaTime;
            transform.localScale = Vector3.Lerp(escalaInicial, escalaObjetivo, t / tiempoParaCrecer);
            yield return null;
        }

        if (!encendido) yield break;

        if (!extincionPorTiempo) esFuegoGrande = true;

        if (siguientesFocos != null)
        {
            foreach (Fuego foco in siguientesFocos)
            {
                if (foco != null) foco.Encender();
            }
        }
    }

    public bool AplicarExtintor(float potencia)
    {
        if (!encendido) return false;
        if (esFuegoGrande) return false; // Fuegos grandes no se apagan

        saludFuego -= (extincionPorTiempo ? 1f : potencia) * Time.deltaTime;
        if (!extincionPorTiempo) transform.localScale *= 0.992f;

        if (saludFuego <= 0f)
        {
            Apagar();
            return true;
        }
        return true;
    }

    public void Apagar()
    {
        encendido = false;
        StopAllCoroutines();
        if (llamas != null) llamas.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        if (humo != null) humo.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        if (luz != null) luz.enabled = false;
        if (sonido != null) sonido.Stop();
        if (col != null) col.enabled = false;
        jugadorDentro = null;
    }

    void Update()
    {
        if (!encendido) return;

        if (luz != null)
        {
            float ruido = Mathf.PerlinNoise(Time.time * velocidadParpadeo, 0f);
            luz.intensity = intensidadLuz * (0.6f + 0.4f * ruido);
        }

        if (jugadorDentro != null)
        {
            jugadorDentro.Prender();
        }
    }

    void OnTriggerEnter(Collider otro)
    {
        SaludJugador salud = otro.GetComponent<SaludJugador>();
        if (salud != null) jugadorDentro = salud;
    }

    void OnTriggerExit(Collider otro)
    {
        if (otro.GetComponent<SaludJugador>() != null) jugadorDentro = null;
    }
}