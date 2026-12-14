using System;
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
        bool interactuar = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
        var impactos = Physics.RaycastAll(camara.position, camara.forward, distanciaInteraccion,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);
        Array.Sort(impactos, (a, b) => a.distance.CompareTo(b.distance));

        foreach (var hit in impactos)
        {
            var col = hit.collider;
            if (col == null || col.transform.IsChildOf(transform)) continue;

            var persona = col.GetComponentInParent<PersonaEvacuando>();
            if (persona != null)
            {
                // Otras personas no ocultan al interactuable que se encuentra detras.
                if (!persona.PuedeSerAyudado) continue;
                aviso = persona.EsAtrapado ? "Presiona [E] para rescatar persona atrapada" :
                    "Presiona [E] para guiar persona desorientada";
                if (interactuar) persona.Rescatar();
                break;
            }
            if (col.CompareTag("Extintor") || col.name.Contains("Extintor"))
            {
                aviso = "Presiona [E] para recoger Extintor";
                if (interactuar && extintorJugador != null)
                {
                    extintorJugador.RecogerExtintor();
                    col.gameObject.SetActive(false);
                }
                break;
            }
            if (col.CompareTag("PulsadorAlarma") || col.name.Contains("Pulsador"))
            {
                aviso = "Presiona [E] para activar Alarma de Incendio";
                if (interactuar)
                {
                    var gestor = GestorEmergencia.Instancia ?? FindFirstObjectByType<GestorEmergencia>();
                    if (gestor != null) gestor.ActivarPulsadorAlarma();
                }
                break;
            }
            // Las paredes y otros obstaculos solidos impiden interactuar a traves de ellos.
            if (!col.isTrigger) break;
        }

        var gestorHUD = GestorEmergencia.Instancia ?? FindFirstObjectByType<GestorEmergencia>();
        if (gestorHUD != null) gestorHUD.MostrarMensajeInteraccion(aviso);
    }
}
