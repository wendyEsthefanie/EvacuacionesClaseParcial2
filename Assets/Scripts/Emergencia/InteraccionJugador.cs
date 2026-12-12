using UnityEngine;
using UnityEngine.InputSystem;

public class InteraccionJugador : MonoBehaviour
{
    [SerializeField] Transform camara;
    [SerializeField] float distanciaInteraccion = 3f;
    [SerializeField] ExtintorJugador extintorJugador;

    void Update()
    {
        if (camara == null) return;

        string aviso = "";
        if (Physics.Raycast(camara.position, camara.forward, out RaycastHit hit, distanciaInteraccion))
        {
            // 1. Extintor en el escenario
            if (hit.collider.CompareTag("Extintor") || hit.collider.name.Contains("Extintor"))
            {
                aviso = "Presiona [E] para recoger Extintor";
                if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                {
                    if (extintorJugador != null) extintorJugador.RecogerExtintor();
                    hit.collider.gameObject.SetActive(false);
                }
            }
            // 2. Pulsador de alarma
            else if (hit.collider.CompareTag("PulsadorAlarma") || hit.collider.name.Contains("Pulsador"))
            {
                aviso = "Presiona [E] para activar Alarma de Incendio";
                if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                {
                    if (GestorEmergencia.Instancia != null) GestorEmergencia.Instancia.ActivarPulsadorAlarma();
                }
            }
            // 3. Persona atrapada
            else
            {
                PersonaEvacuando persona = hit.collider.GetComponentInParent<PersonaEvacuando>();
                if (persona != null && persona.EsAtrapado)
                {
                    aviso = "Presiona [E] para rescatar persona atrapada";
                    if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                    {
                        if (persona.Rescatar() && GestorEmergencia.Instancia != null)
                        {
                            GestorEmergencia.Instancia.RegistrarAtrapadoRescatado();
                        }
                    }
                }
            }
        }

        if (GestorEmergencia.Instancia != null)
        {
            GestorEmergencia.Instancia.MostrarMensajeInteraccion(aviso);
        }
    }
}
