using UnityEngine;

public class ZonaPuntoEncuentro : MonoBehaviour
{
    void OnTriggerEnter(Collider otro)
    {
        if (otro.GetComponent<ControladorPrimeraPersona>() != null)
        {
            if (GestorEmergencia.Instancia != null)
            {
                GestorEmergencia.Instancia.FinalizarSimulacro(true);
            }
        }
    }
}
