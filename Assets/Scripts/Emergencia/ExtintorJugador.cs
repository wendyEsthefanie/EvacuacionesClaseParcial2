using UnityEngine;
using UnityEngine.InputSystem;

public class ExtintorJugador : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] Transform camara;
    [SerializeField] GameObject modeloExtintorEnMano;
    [SerializeField] ParticleSystem chorroEspuma;
    [SerializeField] AudioSource sonidoExtintor;

    [Header("Ajustes")]
    [SerializeField] float alcance = 6f;
    [SerializeField] float potencia = 1.5f;

    bool tieneExtintor;

    void Start()
    {
        if (modeloExtintorEnMano != null) modeloExtintorEnMano.SetActive(false);
        if (chorroEspuma != null) chorroEspuma.Stop();
    }

    public void RecogerExtintor()
    {
        tieneExtintor = true;
        if (modeloExtintorEnMano != null) modeloExtintorEnMano.SetActive(true);
    }

    bool EsPropio(Collider col)
    {
        return col.transform.IsChildOf(transform) ||
            (modeloExtintorEnMano != null && col.transform.IsChildOf(modeloExtintorEnMano.transform));
    }

    Fuego BuscarFuego()
    {
        if (camara == null) return null;
        Vector3 origen = camara.position;
        float distancia = Mathf.Max(6f, alcance);
        var impactos = Physics.SphereCastAll(origen, 0.3f, camara.forward, distancia,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);
        System.Array.Sort(impactos, (a, b) => a.distance.CompareTo(b.distance));

        foreach (var hit in impactos)
        {
            if (EsPropio(hit.collider)) continue;
            var fuego = hit.collider.GetComponentInParent<Fuego>();
            if (fuego == null) continue;

            // La tolerancia del chorro no debe permitir disparar a traves de paredes.
            Vector3 destino = hit.distance > 0f ? hit.point : hit.collider.ClosestPoint(origen);
            Vector3 direccion = destino - origen;
            bool bloqueado = false;
            foreach (var obstaculo in Physics.RaycastAll(origen, direccion.normalized, direccion.magnitude,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide))
            {
                var col = obstaculo.collider;
                if (col.isTrigger || EsPropio(col) || col.GetComponentInParent<Fuego>() == fuego) continue;
                bloqueado = true;
                break;
            }
            if (!bloqueado) return fuego;
        }
        return null;
    }

    void Update()
    {
        if (!tieneExtintor) return;

        bool disparando = Mouse.current != null && Mouse.current.leftButton.isPressed;

        if (disparando)
        {
            if (chorroEspuma != null && !chorroEspuma.isPlaying) chorroEspuma.Play();
            if (sonidoExtintor != null && !sonidoExtintor.isPlaying) sonidoExtintor.Play();

            BuscarFuego()?.AplicarExtintor(potencia);
        }
        else
        {
            if (chorroEspuma != null && chorroEspuma.isPlaying) chorroEspuma.Stop();
            if (sonidoExtintor != null && sonidoExtintor.isPlaying) sonidoExtintor.Stop();
        }
    }
}
