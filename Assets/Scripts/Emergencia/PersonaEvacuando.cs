using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class PersonaEvacuando : MonoBehaviour
{
    public enum TipoPersona { Normal, Desorientado, Atrapado }

    [Header("Configuración")]
    [SerializeField] TipoPersona tipo = TipoPersona.Normal;
    [SerializeField] Transform puntoEncuentro;
    [SerializeField] Transform cuerpo;

    [Header("Patrulla previa a la alarma")]
    [SerializeField] Transform[] puntosPatrulla;
    [SerializeField] float velocidadPatrulla = 1.6f;
    [SerializeField] float velocidadEvacuacionMin = 2.6f;
    [SerializeField] float velocidadEvacuacionMax = 4.2f;

    [Header("Desorientado / Atrapado")]
    [SerializeField] float radioDeteccionJugador = 3.2f;

    [Header("Animación de pasos")]
    [SerializeField] float alturaRebote = 0.12f;
    [SerializeField] float pasosPorSegundo = 3f;

    NavMeshAgent agente;
    Vector3 posicionCuerpo;
    Transform jugador;
    int indicePatrulla;
    bool enEmergencia;
    bool guiadoOAyudado;
    bool salvado;

    public bool EsAtrapado => tipo == TipoPersona.Atrapado;
    public bool EstaSalvado => salvado;

    void Awake()
    {
        agente = GetComponent<NavMeshAgent>();
        if (cuerpo != null) posicionCuerpo = cuerpo.localPosition;
    }

    void Start()
    {
        var objJugador = GameObject.FindGameObjectWithTag("Player");
        if (objJugador == null)
        {
            var ctrl = FindFirstObjectByType<ControladorPrimeraPersona>();
            if (ctrl != null) objJugador = ctrl.gameObject;
        }
        if (objJugador != null) jugador = objJugador.transform;

        // Antes de la alarma: personas normales caminan por aulas y pasillos
        if (tipo == TipoPersona.Normal && puntosPatrulla != null && puntosPatrulla.Length > 0)
        {
            agente.speed = velocidadPatrulla;
            agente.SetDestination(puntosPatrulla[0].position);
        }
    }

    public void Evacuar()
    {
        enEmergencia = true;
        agente.speed = Random.Range(velocidadEvacuacionMin, velocidadEvacuacionMax);

        if (tipo == TipoPersona.Normal && puntoEncuentro != null)
        {
            agente.SetDestination(puntoEncuentro.position);
        }
    }

    // Llamado cuando el jugador presiona E frente a una persona atrapada
    public bool Rescatar()
    {
        if (tipo != TipoPersona.Atrapado || guiadoOAyudado) return false;
        guiadoOAyudado = true;
        enEmergencia = true;
        agente.speed = Random.Range(3.2f, 4.0f);
        return true;
    }

    void Update()
    {
        if (salvado) return;

        // 1. Patrulla antes de la alarma
        if (!enEmergencia && tipo == TipoPersona.Normal && puntosPatrulla != null && puntosPatrulla.Length > 0)
        {
            if (!agente.pathPending && agente.remainingDistance <= 0.6f)
            {
                indicePatrulla = (indicePatrulla + 1) % puntosPatrulla.Length;
                agente.SetDestination(puntosPatrulla[indicePatrulla].position);
            }
        }

        // 2. Persona desorientada: no evacúa sola hasta que el jugador se acerca a guiarla
        if (enEmergencia && tipo == TipoPersona.Desorientado && !guiadoOAyudado && jugador != null)
        {
            if (Vector3.Distance(transform.position, jugador.position) <= radioDeteccionJugador)
            {
                guiadoOAyudado = true;
                if (puntoEncuentro != null) agente.SetDestination(puntoEncuentro.position);
                if (GestorEmergencia.Instancia != null) GestorEmergencia.Instancia.RegistrarDesorientadoGuiado();
            }
        }

        // 3. Persona atrapada rescatada: sigue al jugador hasta la salida
        if (tipo == TipoPersona.Atrapado && guiadoOAyudado && jugador != null)
        {
            agente.SetDestination(jugador.position);
        }

        // 4. Comprobar si llegó al punto de encuentro
        if (enEmergencia && puntoEncuentro != null)
        {
            float distSalida = Vector3.Distance(transform.position, puntoEncuentro.position);
            if (distSalida <= 3.5f && (tipo == TipoPersona.Normal || guiadoOAyudado))
            {
                salvado = true;
                agente.isStopped = true;
                if (GestorEmergencia.Instancia != null)
                {
                    GestorEmergencia.Instancia.RegistrarPersonaSalvada(this);
                }
            }
        }

        // Animación de rebote al caminar
        if (cuerpo != null && agente.speed > 0.01f)
        {
            float rapidez = agente.velocity.magnitude / agente.speed;
            float rebote = Mathf.Abs(Mathf.Sin(Time.time * pasosPorSegundo * Mathf.PI)) * alturaRebote * rapidez;
            cuerpo.localPosition = posicionCuerpo + Vector3.up * rebote;
        }
    }
}