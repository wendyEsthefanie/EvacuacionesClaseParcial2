using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GestorEmergencia : MonoBehaviour
{
    public static GestorEmergencia Instancia { get; private set; }

    [Header("Inicio de Emergencia")]
    [SerializeField] float segundosAntesDeEmpezar = 10f;
    [SerializeField] float tiempoLimiteEvacuacion = 180f;
    [SerializeField] UnityEvent alIniciarEmergencia;

    [Header("Bloqueo Dinámico de Ruta (NavMeshObstacle Carve)")]
    [SerializeField] GameObject bloqueoSalidaPrincipal;
    [SerializeField] NavMeshObstacle obstaculoCarveSalida;

    [Header("Señales de Salida (Material Shader Graph)")]
    [SerializeField] Renderer[] letrerosSalidaNormal;
    [SerializeField] Renderer[] letrerosSalidaBloqueada;

    [Header("HUD en Juego")]
    [SerializeField] TextMeshProUGUI textoHUD;
    [SerializeField] TextMeshProUGUI textoInteraccion;

    [Header("Pantalla de Resultados")]
    [SerializeField] GameObject panelResultados;
    [SerializeField] TextMeshProUGUI textoEstadoFinal;
    [SerializeField] TextMeshProUGUI textoTiempoFinal;
    [SerializeField] TextMeshProUGUI textoSalvadosFinal;
    [SerializeField] TextMeshProUGUI textoMisionesFinal;
    [SerializeField] Button botonReiniciar;

    bool emergenciaIniciada;
    bool partidaTerminada;
    float tiempoTranscurrido;
    int personasSalvadas;
    int atrapadosRescatados;
    bool pulsadorActivado;
    bool desorientadoGuiado;

    static readonly int PropEstado = Shader.PropertyToID("_Estado");

    void Awake()
    {
        Instancia = this;
        if (panelResultados != null) panelResultados.SetActive(false);
        if (textoInteraccion != null) textoInteraccion.gameObject.SetActive(false);

        if (bloqueoSalidaPrincipal != null) bloqueoSalidaPrincipal.SetActive(false);
        if (obstaculoCarveSalida != null)
        {
            obstaculoCarveSalida.carving = true;
            obstaculoCarveSalida.enabled = false;
        }

        if (botonReiniciar != null)
        {
            botonReiniciar.onClick.AddListener(ReiniciarEscena);
        }

        ActualizarShadersSenales(false);
    }

    void Start()
    {
        Invoke(nameof(IniciarEmergencia), segundosAntesDeEmpezar);
    }

    public void IniciarEmergencia()
    {
        if (emergenciaIniciada) return;
        emergenciaIniciada = true;
        CancelInvoke(nameof(IniciarEmergencia));

        // Activar bloqueo dinámico con NavMeshObstacle Carve
        if (bloqueoSalidaPrincipal != null) bloqueoSalidaPrincipal.SetActive(true);
        if (obstaculoCarveSalida != null)
        {
            obstaculoCarveSalida.enabled = true;
            obstaculoCarveSalida.carving = true;
        }

        // Hacer evacuar a todas las personas de la escena
        PersonaEvacuando[] personas = FindObjectsByType<PersonaEvacuando>(FindObjectsSortMode.None);
        foreach (var p in personas)
        {
            p.Evacuar();
        }

        ActualizarShadersSenales(true);
        alIniciarEmergencia.Invoke();
    }

    void ActualizarShadersSenales(bool emergencia)
    {
        int estadoNormal = emergencia ? 1 : 0;   // 0 = verde fijo, 1 = verde parpadeando
        int estadoBloq = emergencia ? 2 : 0;     // 2 = rojo bloqueado

        if (letrerosSalidaNormal != null)
        {
            foreach (var r in letrerosSalidaNormal)
            {
                if (r != null) r.material.SetFloat(PropEstado, estadoNormal);
            }
        }
        if (letrerosSalidaBloqueada != null)
        {
            foreach (var r in letrerosSalidaBloqueada)
            {
                if (r != null) r.material.SetFloat(PropEstado, estadoBloq);
            }
        }
    }

    public void ActivarPulsadorAlarma()
    {
        pulsadorActivado = true;
        IniciarEmergencia();
    }

    public void RegistrarAtrapadoRescatado() => atrapadosRescatados++;
    public void RegistrarDesorientadoGuiado() => desorientadoGuiado = true;

    public void RegistrarPersonaSalvada(PersonaEvacuando persona)
    {
        personasSalvadas++;
    }

    public void MostrarMensajeInteraccion(string mensaje)
    {
        if (textoInteraccion == null) return;
        if (string.IsNullOrEmpty(mensaje))
        {
            textoInteraccion.gameObject.SetActive(false);
        }
        else
        {
            textoInteraccion.text = mensaje;
            textoInteraccion.gameObject.SetActive(true);
        }
    }

    void Update()
    {
        if (partidaTerminada) return;

        if (emergenciaIniciada)
        {
            tiempoTranscurrido += Time.deltaTime;
            if (tiempoTranscurrido >= tiempoLimiteEvacuacion)
            {
                FinalizarSimulacro(false);
                return;
            }
        }

        if (textoHUD != null)
        {
            string estado = emergenciaIniciada ? $"TIEMPO: {tiempoTranscurrido:F1}s / {tiempoLimiteEvacuacion:F0}s" : "ESTADO: NORMAL";
            textoHUD.text = $"{estado}\nSalvados: {personasSalvadas} | Atrapados rescatados: {atrapadosRescatados}/3\nAlarma activada: {(pulsadorActivado ? "SÍ" : "NO")}";
        }
    }

    public void FinalizarSimulacro(bool exito)
    {
        if (partidaTerminada) return;
        partidaTerminada = true;

        var ctrl = FindFirstObjectByType<ControladorPrimeraPersona>();
        if (ctrl != null) ctrl.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (panelResultados != null)
        {
            panelResultados.SetActive(true);
            if (textoEstadoFinal != null)
            {
                textoEstadoFinal.text = exito ? "EVACUACIÓN EXITOSA" : "EVACUACIÓN FALLIDA";
                textoEstadoFinal.color = exito ? Color.green : Color.red;
            }
            if (textoTiempoFinal != null) textoTiempoFinal.text = $"Tiempo de evacuación: {tiempoTranscurrido:F1} s";
            if (textoSalvadosFinal != null) textoSalvadosFinal.text = $"Personas salvadas: {personasSalvadas}";
            if (textoMisionesFinal != null)
            {
                int misiones = (pulsadorActivado ? 1 : 0) + (atrapadosRescatados >= 3 ? 1 : 0) + (desorientadoGuiado ? 1 : 0);
                textoMisionesFinal.text = $"Misiones: Rescate ({atrapadosRescatados}/3) | Alarma ({(pulsadorActivado ? "OK" : "Pendiente")}) | Total: {misiones}/3";
            }
        }
    }

    public void ReiniciarEscena()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}