using UnityEngine;

public class GameMapSceneControllerScript : MonoBehaviour
{
    [Header("Final Boss Activation")]
    public GameObject finalBossScene; // GameObject que representa la entrada al jefe final
    public GameObject xFinalBoss; // GameObject adicional relacionado con el jefe final

    private void Start()
    {
        CheckLevelCompletion(); // Comprueba si los niveles están completados
    }

    private void CheckLevelCompletion()
    {
        // Misma regla que ActivateObjectOnLoad y la puerta del jefe final (LevelProgression),
        // así ambos scripts ya no compiten activando/desactivando el mismo objeto.
        bool finalBossUnlocked = LevelProgression.IsFinalBossUnlocked;

        Debug.Log($"Final boss unlocked: {finalBossUnlocked}");

        if (finalBossUnlocked)
        {
            Debug.Log("All required levels completed. Activating Final Boss.");

            // Activa los objetos del jefe final
            if (finalBossScene != null)
                finalBossScene.SetActive(true);
            else
                Debug.LogWarning("FinalBossScene GameObject is not assigned.");

            if (xFinalBoss != null)
                xFinalBoss.SetActive(true);
            else
                Debug.LogWarning("XFinalBoss GameObject is not assigned.");
        }
        else
        {
            Debug.Log("Not all levels completed. Final Boss remains inactive.");

            // Desactiva los objetos del jefe final por seguridad
            if (finalBossScene != null)
                finalBossScene.SetActive(false);
            else
                Debug.LogWarning("FinalBossScene GameObject is not assigned.");

            if (xFinalBoss != null)
                xFinalBoss.SetActive(false);
            else
                Debug.LogWarning("XFinalBoss GameObject is not assigned.");
        }
    }
}
