using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class ControladorPrimeraPersona : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] Transform camara;
    [SerializeField] InputActionReference accionMover;
    [SerializeField] InputActionReference accionMirar;
    [SerializeField] InputActionReference accionCorrer;

    [Header("Velocidades (m/s)")]
    [SerializeField] float velocidadCaminar = 3.2f;
    [SerializeField] float velocidadCorrer = 5.4f;
    [SerializeField] float velocidadAgachado = 1.8f;
    [SerializeField] float gravedad = -20f;

    [Header("Agacharse")]
    [SerializeField] float alturaDePie = 1.8f;
    [SerializeField] float alturaAgachado = 0.95f;
    [SerializeField] float velocidadAgachar = 10f;

    [Header("Mirada")]
    [SerializeField] float sensibilidad = 0.36f;
    [SerializeField] float limiteVertical = 85f;

    CharacterController controlador;
    float velocidadVertical;
    float giroVertical;
    float alturaCamaraDePie;
    float alturaCamaraAgachado;

    public bool EstaAgachado { get; private set; }

    void Awake()
    {
        controlador = GetComponent<CharacterController>();
        alturaDePie = controlador.height;
        alturaCamaraDePie = camara.localPosition.y;
        alturaCamaraAgachado = alturaCamaraDePie * (alturaAgachado / alturaDePie);
    }

    void OnEnable()
    {
        accionMover.action.Enable();
        accionMirar.action.Enable();
        accionCorrer.action.Enable();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        Mirar();
        ActualizarAgachado();
        Mover();
    }

    void Mirar()
    {
        Vector2 raton = accionMirar.action.ReadValue<Vector2>() * sensibilidad;
        transform.Rotate(0f, raton.x, 0f);
        giroVertical = Mathf.Clamp(giroVertical - raton.y, -limiteVertical, limiteVertical);
        camara.localRotation = Quaternion.Euler(giroVertical, 0f, 0f);
    }

    void ActualizarAgachado()
    {
        var teclado = Keyboard.current;
        EstaAgachado = teclado != null && (teclado.cKey.isPressed || teclado.leftCtrlKey.isPressed);

        float objetivoAltura = EstaAgachado ? alturaAgachado : alturaDePie;
        controlador.height = Mathf.Lerp(controlador.height, objetivoAltura, Time.deltaTime * velocidadAgachar);
        controlador.center = new Vector3(0f, controlador.height * 0.5f, 0f);

        float objetivoCam = EstaAgachado ? alturaCamaraAgachado : alturaCamaraDePie;
        Vector3 posCam = camara.localPosition;
        posCam.y = Mathf.Lerp(posCam.y, objetivoCam, Time.deltaTime * velocidadAgachar);
        camara.localPosition = posCam;
    }

    void Mover()
    {
        Vector2 entrada = accionMover.action.ReadValue<Vector2>();
        float velocidad = EstaAgachado
            ? velocidadAgachado
            : (accionCorrer.action.IsPressed() ? velocidadCorrer : velocidadCaminar);

        Vector3 direccion = transform.right * entrada.x + transform.forward * entrada.y;
        Vector3 movimiento = direccion * velocidad;

        if (controlador.isGrounded && velocidadVertical < 0f)
        {
            velocidadVertical = -2f;
        }
        velocidadVertical += gravedad * Time.deltaTime;
        movimiento.y = velocidadVertical;

        controlador.Move(movimiento * Time.deltaTime);
    }

    public void Teletransportar(Vector3 posicion)
    {
        controlador.enabled = false;
        transform.position = posicion;
        controlador.enabled = true;
        velocidadVertical = 0f;
    }
}