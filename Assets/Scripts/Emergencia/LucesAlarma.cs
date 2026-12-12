using UnityEngine;

public class LucesAlarma : MonoBehaviour
{
    [SerializeField] Light[] lucesEmergencia;
    [SerializeField] Light[] lucesNormalesEdificio;
    [SerializeField] Light sol;
    [SerializeField] float intensidadMaxima = 4f;
    [SerializeField] float velocidad = 2f;
    [SerializeField] float intensidadSolEmergencia = 0.4f;
    [SerializeField] float intensidadCieloEmergencia = 0.3f;

    bool activas;

    void Awake()
    {
        if (lucesEmergencia != null)
        {
            foreach (Light luz in lucesEmergencia)
            {
                if (luz != null) luz.enabled = false;
            }
        }
    }

    public void Activar()
    {
        activas = true;
        if (sol != null) sol.intensity = intensidadSolEmergencia;

        RenderSettings.ambientIntensity = intensidadCieloEmergencia;
        DynamicGI.UpdateEnvironment();

        // Apagar luces normales del edificio
        if (lucesNormalesEdificio != null)
        {
            foreach (Light luzNormal in lucesNormalesEdificio)
            {
                if (luzNormal != null) luzNormal.enabled = false;
            }
        }

        // Encender luces de emergencia
        if (lucesEmergencia != null)
        {
            foreach (Light luz in lucesEmergencia)
            {
                if (luz != null) luz.enabled = true;
            }
        }
    }

    void Update()
    {
        if (!activas || lucesEmergencia == null) return;

        float latido = Mathf.PingPong(Time.time * velocidad, 1f);
        foreach (Light luz in lucesEmergencia)
        {
            if (luz != null) luz.intensity = latido * intensidadMaxima;
        }
    }
}