using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SaludJugador : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] float vidaMaxima = 100f;
    [SerializeField] float danoPorSegundo = 20f;
    [SerializeField] float segundosEnLlamas = 2f;

    [Header("Daño por Humo")]
    [SerializeField] float danoHumoDePie = 6f;
    [SerializeField] float danoHumoAgachado = 1.5f;

    [Header("Referencias")]
    [SerializeField] ControladorPrimeraPersona controlador;
    [SerializeField] Slider barraVida;
    [SerializeField] Image pantallaRoja;
    [SerializeField] ParticleSystem llamasEnVista;
    [SerializeField] AudioSource sonidoQuemadura;
    [SerializeField] GameObject mensajeFinal;

    float vida;
    float tiempoEnLlamas;
    bool derrotado;
    int zonasHumoDentro;

    public bool EstaVivo => !derrotado;

    void Start()
    {
        vida = vidaMaxima;
        if (barraVida != null)
        {
            barraVida.maxValue = vidaMaxima;
            barraVida.value = vida;
        }
        if (mensajeFinal != null) mensajeFinal.SetActive(false);
    }

    public void Prender()
    {
        tiempoEnLlamas = segundosEnLlamas;
    }

    public void EntrarZonaHumo() => zonasHumoDentro++;
    public void SalirZonaHumo() => zonasHumoDentro = Mathf.Max(0, zonasHumoDentro - 1);

    void Update()
    {
        if (derrotado)
        {
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            return;
        }

        bool ardiendo = tiempoEnLlamas > 0f;
        if (ardiendo)
        {
            tiempoEnLlamas -= Time.deltaTime;
            RecibirDano(danoPorSegundo * Time.deltaTime);
        }

        // Si hay humo ambiente activo o está dentro de una nube de humo
        bool enHumo = zonasHumoDentro > 0 || (HumoAmbiente.Instancia != null && HumoAmbiente.Instancia.EstaActivo);
        if (enHumo && !derrotado)
        {
            float tasaHumo = controlador.EstaAgachado ? danoHumoAgachado : danoHumoDePie;
            RecibirDano(tasaHumo * Time.deltaTime);
        }

        if (!derrotado)
        {
            MostrarQuemadura(ardiendo);
        }
    }

    void RecibirDano(float cantidad)
    {
        vida -= cantidad;
        if (barraVida != null) barraVida.value = Mathf.Max(0f, vida);
        if (vida <= 0f)
        {
            Perder();
        }
    }

    void MostrarQuemadura(bool ardiendo)
    {
        if (pantallaRoja != null)
        {
            float alfa = (1f - vida / vidaMaxima) * 0.5f;
            if (ardiendo) alfa += 0.15f + Mathf.PingPong(Time.time * 2f, 0.15f);
            Color color = pantallaRoja.color;
            color.a = alfa;
            pantallaRoja.color = color;
        }

        if (llamasEnVista != null && sonidoQuemadura != null)
        {
            if (ardiendo && !llamasEnVista.isPlaying)
            {
                llamasEnVista.Play();
                sonidoQuemadura.Play();
            }
            else if (!ardiendo && llamasEnVista.isPlaying)
            {
                llamasEnVista.Stop();
                sonidoQuemadura.Stop();
            }
        }
    }

    void Perder()
    {
        derrotado = true;
        vida = 0f;
        if (barraVida != null) barraVida.value = 0f;
        if (controlador != null) controlador.enabled = false;
        if (llamasEnVista != null) llamasEnVista.Stop();
        if (sonidoQuemadura != null) sonidoQuemadura.Stop();

        if (GestorEmergencia.Instancia != null)
        {
            GestorEmergencia.Instancia.FinalizarSimulacro(false);
        }
        else if (mensajeFinal != null)
        {
            mensajeFinal.SetActive(true);
        }
    }
}