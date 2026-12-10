using UnityEngine;

// Una segunda cámara se coloca como el reflejo de la cámara del jugador y su imagen se dibuja en el Quad.
[RequireComponent(typeof(Renderer))]
public class Espejo : MonoBehaviour
{
    [SerializeField] Camera camaraJugador;
    [SerializeField, Range(0.25f, 1f)] float resolucion = 1f;
    [SerializeField] float desfaseRecorte = 0.02f;

    Camera camaraEspejo;
    RenderTexture textura;
    Material material;

    // El Quad se ve desde su lado -Z.
    Vector3 Normal => -transform.forward;

    void Start()
    {
        if (camaraJugador == null) camaraJugador = Camera.main;
        if (camaraJugador == null)
        {
            Script_0 jugador = FindAnyObjectByType<Script_0>();
            if (jugador != null) camaraJugador = jugador.GetComponentInChildren<Camera>();
        }
        if (camaraJugador == null)
        {
            Debug.LogWarning("Espejo: no encontré la cámara del jugador.", this);
            enabled = false;
            return;
        }

        GameObject go = new GameObject("Camara Espejo") { hideFlags = HideFlags.DontSave };
        camaraEspejo = go.AddComponent<Camera>();
        camaraEspejo.depth = camaraJugador.depth - 1;
        camaraEspejo.cullingMask = camaraJugador.cullingMask;
        camaraEspejo.clearFlags = camaraJugador.clearFlags;
        camaraEspejo.backgroundColor = camaraJugador.backgroundColor;

        material = GetComponent<Renderer>().material;
    }

    void LateUpdate()
    {
        Transform cam = camaraJugador.transform;
        Vector3 p = transform.position;
        Vector3 n = Normal;

        float lado = Vector3.Dot(cam.position - p, n);
        camaraEspejo.enabled = lado > 0f;
        if (!camaraEspejo.enabled) return;

        PrepararTextura();

        Vector3 posicion = cam.position - 2f * lado * n;
        Vector3 adelante = Vector3.Reflect(cam.forward, n);
        Vector3 arriba = Vector3.Reflect(cam.up, n);
        camaraEspejo.transform.SetPositionAndRotation(posicion, Quaternion.LookRotation(adelante, arriba));

        camaraEspejo.fieldOfView = camaraJugador.fieldOfView;
        camaraEspejo.aspect = camaraJugador.aspect;
        camaraEspejo.nearClipPlane = camaraJugador.nearClipPlane;
        camaraEspejo.farClipPlane = camaraJugador.farClipPlane;

        // Recorte oblicuo para que la pared detrás del espejo no tape el reflejo.
        camaraEspejo.ResetProjectionMatrix();
        camaraEspejo.projectionMatrix = camaraEspejo.CalculateObliqueMatrix(PlanoEnEspacioCamara(p, n));
    }

    void PrepararTextura()
    {
        int ancho = Mathf.Max(16, (int)(camaraJugador.pixelWidth * resolucion));
        int alto = Mathf.Max(16, (int)(camaraJugador.pixelHeight * resolucion));
        if (textura != null && textura.width == ancho && textura.height == alto) return;

        if (textura != null) textura.Release();
        textura = new RenderTexture(ancho, alto, 24) { name = "Reflejo Espejo" };
        camaraEspejo.targetTexture = textura;
        material.SetTexture("_MainTex", textura);
    }

    Vector4 PlanoEnEspacioCamara(Vector3 punto, Vector3 normal)
    {
        Matrix4x4 m = camaraEspejo.worldToCameraMatrix;
        Vector3 cPunto = m.MultiplyPoint(punto + normal * desfaseRecorte);
        Vector3 cNormal = m.MultiplyVector(normal).normalized;
        return new Vector4(cNormal.x, cNormal.y, cNormal.z, -Vector3.Dot(cPunto, cNormal));
    }

    void OnDestroy()
    {
        if (camaraEspejo != null) Destroy(camaraEspejo.gameObject);
        if (textura != null) textura.Release();
        if (material != null) Destroy(material);
    }
}
