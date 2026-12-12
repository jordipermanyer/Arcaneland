using UnityEngine;

/// <summary>
/// Regla única de progresión entre niveles.
///
/// Nivel 1 -> siempre disponible (la puerta se habilita tras hablar con el mercader).
/// Nivel 2 -> requiere el objeto que suelta el jefe del nivel 1 (clave "Final").
/// Nivel 3 -> requiere el objeto que suelta el jefe del nivel 2 (clave "Final2").
/// Jefe final (nivel 4) -> requiere los tres objetos ("Final", "Final2", "Final3").
///
/// Se reutilizan las claves de PlayerPrefs ya existentes, así que las partidas
/// guardadas (FullGameController / BedSaveSystem) siguen siendo compatibles.
/// </summary>
public static class LevelProgression
{
    public const int FirstLevel = 1;
    public const int FinalBossLevel = 4;

    public const string GuideTalkedKey = "NPC";

    // Índice = nivel cuyo jefe suelta el objeto (1..3).
    private static readonly string[] BossItemKeys = { null, "Final", "Final2", "Final3" };

    /// <summary>El jugador ya ha hablado con el mercader (tutorial del mapa).</summary>
    public static bool HasTalkedToGuide => PlayerPrefs.GetInt(GuideTalkedKey, 0) > 0;

    /// <summary>El jugador tiene el objeto del jefe del nivel indicado (1..3).</summary>
    public static bool HasBossItem(int level)
    {
        if (level < 1 || level >= BossItemKeys.Length) return false;
        return PlayerPrefs.GetInt(BossItemKeys[level], 0) > 0;
    }

    /// <summary>¿Se puede entrar al nivel indicado (1..3 = mazmorras, 4 = jefe final)?</summary>
    public static bool IsLevelUnlocked(int level)
    {
        switch (level)
        {
            case 1: return true;
            case 2: return HasBossItem(1);
            case 3: return HasBossItem(2);
            case FinalBossLevel: return HasBossItem(1) && HasBossItem(2) && HasBossItem(3);
            default:
                Debug.LogWarning($"LevelProgression: nivel desconocido {level}.");
                return false;
        }
    }

    /// <summary>¿Puede el jugador cruzar ahora mismo la puerta del nivel? (mercader + progresión)</summary>
    public static bool CanEnter(int level) => HasTalkedToGuide && IsLevelUnlocked(level);

    public static bool IsFinalBossUnlocked => IsLevelUnlocked(FinalBossLevel);

    /// <summary>
    /// Registra la recogida del objeto del jefe del nivel indicado: desbloquea el
    /// siguiente nivel y marca el actual como completado (LevelNCompleted).
    /// </summary>
    public static void RegisterBossItem(int level)
    {
        if (level < 1 || level >= BossItemKeys.Length)
        {
            Debug.LogWarning($"LevelProgression: objeto de jefe para nivel inválido {level}.");
            return;
        }

        string key = BossItemKeys[level];
        PlayerPrefs.SetInt(key, PlayerPrefs.GetInt(key, 0) + 1);
        PlayerPrefs.SetInt($"Level{level}Completed", 1);
        PlayerPrefs.Save();

        Debug.Log($"LevelProgression: objeto del jefe {level} recogido. Nivel {level + 1} desbloqueado.");
    }
}
