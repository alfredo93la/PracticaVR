using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using System.Collections.Generic;

public class lightSwitchScript : MonoBehaviour
{
    [Header("Luces")]
    [FormerlySerializedAs("light")]
    [SerializeField] List<GameObject> lights = new();
    [SerializeField] bool oscurecerAmbiente = true;
    [SerializeField, Range(0f, 1f)] float ambienteApagado = 0.05f;

    [Header("InputSystem")]
    [SerializeField] InputAction lightSwitchAction;
    [SerializeField] float distanciaInteraccion = 2.5f;

    [Header("AudiosFX")]
    [SerializeField] AudioClip screamClip;
    [SerializeField, Range(0f, 1f)] float volumenGrito = 1f;

    static readonly List<lightSwitchScript> todos = new();
    static float ambienteOriginal = -1f;
    static float reflejoOriginal;

    bool lightsOn = true;
    Transform player;
    AudioSource fxSource;

    // Necesario porque el proyecto tiene "Reload Domain" desactivado.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ReiniciarEstaticos()
    {
        todos.Clear();
        ambienteOriginal = -1f;
    }

    void Awake()
    {
        if (lightSwitchAction == null || lightSwitchAction.bindings.Count == 0)
        {
            lightSwitchAction = new InputAction("Light Switch", InputActionType.Button, "<Keyboard>/e");
        }

        fxSource = gameObject.AddComponent<AudioSource>();
        fxSource.playOnAwake = false;
        fxSource.spatialBlend = 0f;

        if (ambienteOriginal < 0f)
        {
            ambienteOriginal = RenderSettings.ambientIntensity;
            reflejoOriginal = RenderSettings.reflectionIntensity;
        }
    }

    void Start()
    {
        Script_0 jugador = FindAnyObjectByType<Script_0>();
        if (jugador != null) player = jugador.transform;

        if (lights.Count == 0)
            Debug.LogWarning($"{name}: no tiene luces asignadas en su lista.", this);
    }

    void OnEnable()
    {
        lightSwitchAction.Enable();
        todos.Add(this);
    }

    void OnDisable()
    {
        lightSwitchAction.Disable();
        todos.Remove(this);

        if (todos.Count == 0 && ambienteOriginal >= 0f)
        {
            RenderSettings.ambientIntensity = ambienteOriginal;
            RenderSettings.reflectionIntensity = reflejoOriginal;
        }
    }

    void Update()
    {
        bool presionoE = lightSwitchAction.WasPressedThisFrame() ||
                         (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame);
        if (!presionoE || player == null) return;

        float distancia = Vector3.Distance(player.position, transform.position);
        if (distancia > distanciaInteraccion || !SoyElMasCercano(distancia)) return;

        CambiarLuces(!lightsOn);
    }

    bool SoyElMasCercano(float miDistancia)
    {
        foreach (lightSwitchScript otro in todos)
        {
            if (otro == this) continue;
            if (Vector3.Distance(player.position, otro.transform.position) < miDistancia) return false;
        }
        return true;
    }

    public void CambiarLuces(bool encender)
    {
        lightsOn = encender;

        foreach (GameObject l in lights)
        {
            if (l != null) l.SetActive(encender);
        }

        if (oscurecerAmbiente) ActualizarAmbiente();

        if (!encender && screamClip != null)
        {
            fxSource.PlayOneShot(screamClip, volumenGrito);
        }
    }

    void ActualizarAmbiente()
    {
        int prendidos = 0;
        foreach (lightSwitchScript s in todos)
            if (s.lightsOn) prendidos++;

        float t = todos.Count > 0 ? (float)prendidos / todos.Count : 1f;
        RenderSettings.ambientIntensity = Mathf.Lerp(ambienteApagado, ambienteOriginal, t);
        RenderSettings.reflectionIntensity = Mathf.Lerp(ambienteApagado, reflejoOriginal, t);
        DynamicGI.UpdateEnvironment();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, distanciaInteraccion);
        Gizmos.color = Color.cyan;
        foreach (GameObject l in lights)
            if (l != null) Gizmos.DrawLine(transform.position, l.transform.position);
    }
}
