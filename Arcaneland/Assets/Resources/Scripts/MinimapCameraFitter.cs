using UnityEngine;

/// <summary>
/// Ajusta la cámara del minimapa a la mazmorra que ha generado DungeonGenerator.
///
/// La mazmorra es procedural, así que su forma cambia en cada partida (p. ej. una
/// línea recta de salas). Una cámara fija no la puede encuadrar siempre: aquí se
/// recentra en los Bounds de las salas y se calcula el zoom necesario teniendo en
/// cuenta el aspect del RenderTexture del minimapa.
///
/// Funciona tanto con cámara ortográfica (orthographicSize) como en perspectiva
/// (distancia al plano de juego a partir del field of view vertical).
/// </summary>
[RequireComponent(typeof(Camera))]
public class MinimapCameraFitter : MonoBehaviour
{
    [Tooltip("Generador de la escena. Si se deja vacío se busca automáticamente.")]
    [SerializeField] private DungeonGenerator dungeonGenerator;

    [Tooltip("Margen en unidades de mundo alrededor de la mazmorra.")]
    [SerializeField] private float padding = 2f;

    [Tooltip("Media altura mínima visible, para no hacer un zoom excesivo en mazmorras pequeñas.")]
    [SerializeField] private float minHalfHeight = 8f;

    [Tooltip("Z del plano donde están las salas.")]
    [SerializeField] private float gameplayPlaneZ = 0f;

    private Camera minimapCamera;

    private void Awake()
    {
        minimapCamera = GetComponent<Camera>();

        if (dungeonGenerator == null)
            dungeonGenerator = FindObjectOfType<DungeonGenerator>();
    }

    private void OnEnable()
    {
        if (dungeonGenerator == null)
        {
            Debug.LogWarning("MinimapCameraFitter: no hay DungeonGenerator en la escena.", this);
            return;
        }

        dungeonGenerator.DungeonGenerated += Fit;

        // Si la mazmorra ya estaba generada (orden de activación), se ajusta directamente.
        if (dungeonGenerator.IsGenerated)
            Fit(dungeonGenerator.DungeonBounds);
    }

    private void OnDisable()
    {
        if (dungeonGenerator != null)
            dungeonGenerator.DungeonGenerated -= Fit;
    }

    public void Fit(Bounds bounds)
    {
        float aspect = minimapCamera.aspect > 0f ? minimapCamera.aspect : 1f;

        // Media altura necesaria para que quepan alto y ancho a la vez.
        float halfHeight = Mathf.Max(bounds.extents.y, bounds.extents.x / aspect) + padding;
        halfHeight = Mathf.Max(halfHeight, minHalfHeight);

        Vector3 position = transform.position;
        position.x = bounds.center.x;
        position.y = bounds.center.y;

        if (minimapCamera.orthographic)
        {
            minimapCamera.orthographicSize = halfHeight;
        }
        else
        {
            float halfFovRad = minimapCamera.fieldOfView * 0.5f * Mathf.Deg2Rad;
            float distance = halfHeight / Mathf.Tan(halfFovRad);
            position.z = gameplayPlaneZ - distance;

            if (minimapCamera.farClipPlane < distance + 1f)
                minimapCamera.farClipPlane = distance + 10f;
        }

        transform.position = position;
    }
}
