using System;
using TMPro;
using UnityEngine;

/// <summary>
/// El mercader avisa al jugador de si puede cruzar la puerta del nivel a la que se acerca.
///
/// Por cada puerta se crea en tiempo de ejecución una zona de proximidad (CircleCollider2D
/// en modo trigger, en un GameObject propio para no interferir con el trigger que carga la
/// escena). Cuando el jugador entra en una zona, aparece sobre el mercader un "(!)" con el
/// mensaje correspondiente. El estado se consulta en LevelProgression, la misma regla que
/// usan las puertas, así que el aviso y el bloqueo real nunca se contradicen.
///
/// Opcionalmente sincroniza los paneles grises (BloquearNivelN): visibles solo mientras
/// la puerta está bloqueada.
/// </summary>
public class MerchantDoorAnnouncer : MonoBehaviour
{
    [Serializable]
    public class LevelDoor
    {
        [Range(1, LevelProgression.FinalBossLevel)] public int level = 1;
        [Tooltip("Puerta del nivel. Si se deja vacía se busca por su script de entrada.")]
        public Transform door;
        [Tooltip("Panel gris que tapa la puerta mientras está bloqueada (opcional).")]
        public GameObject lockedOverlay;
    }

    private enum DoorState { TalkFirst, Locked, CanPass }

    [Header("Puertas")]
    [SerializeField] private LevelDoor[] doors = Array.Empty<LevelDoor>();
    [SerializeField] private float zoneRadius = 1.5f;
    [SerializeField] private bool syncLockedOverlays = true;

    [Header("Mensajes")]
    [SerializeField] private string canPassText = "¡Puedes pasar!";
    [SerializeField] private string lockedText = "¡No puedes pasar!";
    [SerializeField] private string lockedHintText = "Derrota antes al jefe del nivel anterior.";
    [SerializeField] private string finalBossHintText = "Necesitas los tres objetos de los jefes.";
    [SerializeField] private string talkFirstText = "¡Habla conmigo primero!";

    [Header("Aspecto del aviso")]
    [SerializeField] private Vector3 bubbleOffset = new Vector3(0f, 1.6f, 0f);
    [SerializeField] private TMP_FontAsset font;
    [SerializeField] private float fontSize = 3f;
    [SerializeField] private int sortingOrder = 100;
    [SerializeField] private Color canPassColor = new Color(0.45f, 1f, 0.45f);
    [SerializeField] private Color lockedColor = new Color(1f, 0.35f, 0.35f);
    [SerializeField] private Color talkFirstColor = new Color(1f, 0.9f, 0.3f);
    [SerializeField] private float bobAmplitude = 0.08f;
    [SerializeField] private float bobSpeed = 4f;

    private TextMeshPro bubble;
    private int activeLevel = -1;

    private void Awake()
    {
        AutoAssignMissingDoors();
    }

    private void Start()
    {
        ValidateOverlayPositions();

        foreach (LevelDoor entry in doors)
        {
            if (entry.door == null)
            {
                Debug.LogWarning($"MerchantDoorAnnouncer: no se ha encontrado la puerta del nivel {entry.level}.", this);
                continue;
            }
            CreateZone(entry);
        }

        bubble = CreateBubble();
        bubble.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (activeLevel < 0) return;

        // Pequeño balanceo para llamar la atención sobre el aviso.
        float bob = Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;
        bubble.transform.localPosition = bubbleOffset + Vector3.up * bob;
    }

    // DialogueSystem desactiva todos los paneles grises al hablar con el mercader;
    // aquí se vuelven a mostrar los de las puertas que siguen bloqueadas.
    // LateUpdate garantiza que el estado final del frame sea el correcto.
    private void LateUpdate()
    {
        if (!syncLockedOverlays) return;

        foreach (LevelDoor entry in doors)
        {
            if (entry.lockedOverlay == null) continue;

            bool shouldShow = !LevelProgression.CanEnter(entry.level);
            if (entry.lockedOverlay.activeSelf != shouldShow)
                entry.lockedOverlay.SetActive(shouldShow);
        }
    }

    // ---------------------------------------------------------------------
    // Llamadas desde DoorHintZone
    // ---------------------------------------------------------------------

    public void OnPlayerApproachDoor(int level)
    {
        activeLevel = level;

        DoorState state = GetState(level);
        bubble.text = BuildMessage(level, state);
        bubble.color = state == DoorState.CanPass ? canPassColor
                     : state == DoorState.Locked ? lockedColor
                     : talkFirstColor;
        bubble.gameObject.SetActive(true);
    }

    public void OnPlayerLeaveDoor(int level)
    {
        if (activeLevel != level) return;

        activeLevel = -1;
        bubble.gameObject.SetActive(false);
    }

    // ---------------------------------------------------------------------

    private static DoorState GetState(int level)
    {
        if (!LevelProgression.HasTalkedToGuide) return DoorState.TalkFirst;
        return LevelProgression.IsLevelUnlocked(level) ? DoorState.CanPass : DoorState.Locked;
    }

    private string BuildMessage(int level, DoorState state)
    {
        const string mark = "<size=160%><b>(!)</b></size>\n";

        switch (state)
        {
            case DoorState.CanPass:
                return mark + canPassText;
            case DoorState.Locked:
                string hint = level == LevelProgression.FinalBossLevel ? finalBossHintText : lockedHintText;
                return string.IsNullOrEmpty(hint)
                    ? mark + lockedText
                    : $"{mark}{lockedText}\n<size=70%>{hint}</size>";
            default:
                return mark + talkFirstText;
        }
    }

    private void CreateZone(LevelDoor entry)
    {
        // GameObject independiente (no hijo de la puerta): así funciona aunque la puerta
        // esté inactiva (p. ej. la del jefe final) y no dispara el trigger de carga de escena.
        var zone = new GameObject($"MerchantHintZone_Level{entry.level}");
        zone.transform.SetParent(transform.parent, false);
        zone.transform.position = entry.door.position;

        var circle = zone.AddComponent<CircleCollider2D>();
        circle.isTrigger = true;
        circle.radius = zoneRadius;

        zone.AddComponent<DoorHintZone>().Init(this, entry.level);
    }

    private TextMeshPro CreateBubble()
    {
        var go = new GameObject("MerchantNotice");
        go.transform.SetParent(transform, false);
        go.transform.localPosition = bubbleOffset;

        var text = go.AddComponent<TextMeshPro>();
        if (font != null) text.font = font;
        text.fontSize = fontSize;
        text.alignment = TextAlignmentOptions.Center;
        text.enableWordWrapping = false;
        text.rectTransform.sizeDelta = new Vector2(8f, 3f);
        text.outlineWidth = 0.2f;
        text.outlineColor = Color.black;

        var ownRenderer = GetComponent<SpriteRenderer>();
        var textRenderer = text.GetComponent<MeshRenderer>();
        if (ownRenderer != null) textRenderer.sortingLayerID = ownRenderer.sortingLayerID;
        textRenderer.sortingOrder = sortingOrder;

        return text;
    }

    private void AutoAssignMissingDoors()
    {
        if (doors == null || doors.Length == 0)
        {
            doors = new[]
            {
                new LevelDoor { level = 1 },
                new LevelDoor { level = 2 },
                new LevelDoor { level = 3 },
                new LevelDoor { level = LevelProgression.FinalBossLevel }
            };
        }

        foreach (LevelDoor entry in doors)
        {
            if (entry.door == null)
                entry.door = FindDoorTransform(entry.level);
        }
    }

    // Los nombres de los paneles grises no coinciden con su puerta (BloquearNivel2 tapa la
    // puerta del nivel 3 y viceversa). Se avisa si un panel no está encima de su puerta.
    private void ValidateOverlayPositions()
    {
        foreach (LevelDoor entry in doors)
        {
            if (entry.door == null || entry.lockedOverlay == null) continue;

            float distance = Vector2.Distance(entry.door.position, entry.lockedOverlay.transform.position);
            if (distance > 1f)
            {
                Debug.LogWarning($"MerchantDoorAnnouncer: el panel '{entry.lockedOverlay.name}' está a {distance:F1} " +
                                 $"unidades de la puerta del nivel {entry.level}. Revisa la asignación.", this);
            }
        }
    }

    private static Transform FindDoorTransform(int level)
    {
        // includeInactive = true: la puerta del jefe final está desactivada hasta desbloquearla.
        Component door;
        switch (level)
        {
            case 1: door = FindObjectOfType<EnterLvl1DungeonSceneControllerScript>(true); break;
            case 2: door = FindObjectOfType<EnterLvl2DungeonSceneControllerScript>(true); break;
            case 3: door = FindObjectOfType<EnterLvl3DungeonSceneControllerScript>(true); break;
            case LevelProgression.FinalBossLevel: door = FindObjectOfType<EnterFinalBossDungeonSceneControllerScript>(true); break;
            default: door = null; break;
        }
        return door != null ? door.transform : null;
    }
}
