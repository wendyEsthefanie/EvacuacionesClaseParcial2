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

    void Update()
    {
        if (!tieneExtintor) return;

        bool disparando = Mouse.current != null && Mouse.current.leftButton.isPressed;

        if (disparando)
        {
            if (chorroEspuma != null && !chorroEspuma.isPlaying) chorroEspuma.Play();
            if (sonidoExtintor != null && !sonidoExtintor.isPlaying) sonidoExtintor.Play();

            if (Physics.Raycast(camara.position, camara.forward, out RaycastHit hit, alcance))
            {
                Fuego fuego = hit.collider.GetComponentInParent<Fuego>();
                if (fuego != null)
                {
                    fuego.AplicarExtintor(potencia);
                }
            }
        }
        else
        {
            if (chorroEspuma != null && chorroEspuma.isPlaying) chorroEspuma.Stop();
            if (sonidoExtintor != null && sonidoExtintor.isPlaying) sonidoExtintor.Stop();
        }
    }
}
