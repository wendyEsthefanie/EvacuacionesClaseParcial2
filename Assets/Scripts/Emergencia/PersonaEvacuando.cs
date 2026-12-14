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
    [SerializeField] CharacterController controladorJugador;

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
    bool rescatePendiente;
    bool guiaPendiente;
    GestorEmergencia gestorEmergencia;

    public bool EsAtrapado => tipo == TipoPersona.Atrapado;
    public bool EstaSalvado => salvado;
    public bool PuedeSerAyudado => !salvado && !guiadoOAyudado &&
        (tipo == TipoPersona.Atrapado || tipo == TipoPersona.Desorientado);

    public static void ConfigurarAgente(NavMeshAgent agente)
    {
        agente.radius = 0.28f;
        agente.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;
    }

    void Awake()
    {
        agente = GetComponent<NavMeshAgent>();
        ConfigurarAgente(agente);
        // Solo debe animarse una pieza visual; mover el transform raiz desplaza al agente.
        if (cuerpo == transform || (cuerpo != null && !cuerpo.IsChildOf(transform)))
            cuerpo = transform.Find("ModeloHumano");
        if (cuerpo != null) posicionCuerpo = cuerpo.localPosition;
    }

    void Start()
    {
        if (!agente.isOnNavMesh)
            Debug.LogWarning(name + " esta fuera del NavMesh de su piso.", this);
        else
            agente.isStopped = false;
        var objJugador = GameObject.FindGameObjectWithTag("Player");
        if (objJugador == null)
        {
            var ctrl = FindFirstObjectByType<ControladorPrimeraPersona>();
            if (ctrl != null) objJugador = ctrl.gameObject;
        }
        if (controladorJugador == null && objJugador != null)
            controladorJugador = objJugador.GetComponentInParent<CharacterController>();
        if (controladorJugador == null)
        {
            var ctrl = FindFirstObjectByType<ControladorPrimeraPersona>();
            if (ctrl != null) controladorJugador = ctrl.GetComponent<CharacterController>();
        }
        if (controladorJugador != null)
        {
            jugador = controladorJugador.transform;
            IgnorarColisionesConJugador();
        }
        else if (objJugador != null) jugador = objJugador.transform;

        // Antes de la alarma: personas normales caminan por aulas y pasillos
        if (puntosPatrulla != null && puntosPatrulla.Length > 0 && agente.isOnNavMesh)
        {
            agente.speed = velocidadPatrulla;
            agente.SetDestination(puntosPatrulla[0].position);
        }
    }

    public void Evacuar()
    {
        enEmergencia = true;
        agente.speed = Random.Range(velocidadEvacuacionMin, velocidadEvacuacionMax);

        if ((tipo == TipoPersona.Normal || (tipo == TipoPersona.Desorientado && guiadoOAyudado)) && puntoEncuentro != null && agente.isOnNavMesh)
        {
            agente.SetDestination(puntoEncuentro.position);
        }
    }

    // La ayuda se registra una sola vez, incluso si se presta antes de la alarma.
    public bool Rescatar()
    {
        if (!PuedeSerAyudado) return false;
        guiadoOAyudado = true;
        if (tipo == TipoPersona.Atrapado)
        {
            enEmergencia = true;
            agente.speed = Random.Range(3.2f, 4.0f);
            agente.stoppingDistance = 2.2f;
            agente.avoidancePriority = 60;
            rescatePendiente = true;
            if (jugador == null)
            {
                var controlador = FindFirstObjectByType<ControladorPrimeraPersona>();
                if (controlador != null) jugador = controlador.transform;
            }
        }
        else
        {
            guiaPendiente = true;
            if (enEmergencia && puntoEncuentro != null && agente.isOnNavMesh)
                agente.SetDestination(puntoEncuentro.position);
        }
        RegistrarAyudaPendiente();
        return true;
    }

    void IgnorarColisionesConJugador()
    {
        // Los triggers siguen activos para el humo, el fuego y otras zonas.
        var colisionesPersona = GetComponentsInChildren<Collider>(true);
        var colisionesJugador = controladorJugador.GetComponentsInChildren<Collider>(true);
        foreach (var persona in colisionesPersona)
        {
            if (persona == null || persona.isTrigger || !persona.enabled || !persona.gameObject.activeInHierarchy) continue;
            foreach (var colisionJugador in colisionesJugador)
            {
                if (colisionJugador == null || colisionJugador.isTrigger || !colisionJugador.enabled || !colisionJugador.gameObject.activeInHierarchy) continue;
                Physics.IgnoreCollision(persona, colisionJugador, true);
            }
        }
    }

    void RegistrarAyudaPendiente()
    {
        if (!rescatePendiente && !guiaPendiente) return;
        if (gestorEmergencia == null)
            gestorEmergencia = GestorEmergencia.Instancia ?? FindFirstObjectByType<GestorEmergencia>();
        if (gestorEmergencia == null) return;
        if (rescatePendiente) { gestorEmergencia.RegistrarAtrapadoRescatado(); rescatePendiente = false; }
        if (guiaPendiente) { gestorEmergencia.RegistrarDesorientadoGuiado(); guiaPendiente = false; }
    }

    void Update()
    {
        RegistrarAyudaPendiente();
        if (salvado) return;

        // 1. Patrulla antes de la alarma
        if (!enEmergencia && agente.isOnNavMesh && puntosPatrulla != null && puntosPatrulla.Length > 0)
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
                Rescatar();
            }
        }

        // 3. Persona atrapada rescatada: sigue al jugador hasta la salida
        if (tipo == TipoPersona.Atrapado && guiadoOAyudado && jugador != null && agente.isOnNavMesh)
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
                if (agente.isOnNavMesh) agente.isStopped = true;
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