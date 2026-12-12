using UnityEngine;

public class HumoAmbiente : MonoBehaviour
{
    public static HumoAmbiente Instancia { get; private set; }

    [SerializeField] Color colorHumo = new Color(0.35f, 0.35f, 0.35f);
    [SerializeField] float densidadMaxima = 0.06f;
    [SerializeField] float segundosHastaMaximo = 30f;

    bool activo;
    public bool EstaActivo => activo;

    void Awake()
    {
        Instancia = this;
    }

    public void Activar()
    {
        activo = true;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = colorHumo;
        RenderSettings.fogDensity = 0f;
    }

    void Update()
    {
        if (!activo) return;
        float paso = densidadMaxima / segundosHastaMaximo * Time.deltaTime;
        RenderSettings.fogDensity = Mathf.MoveTowards(RenderSettings.fogDensity, densidadMaxima, paso);
    }
}