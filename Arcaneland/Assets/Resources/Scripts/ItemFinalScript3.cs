using UnityEngine;
using UnityEngine.SceneManagement;

// Objeto que suelta el jefe del nivel 3. Al recogerlo desbloquea el siguiente nivel.
public class ItemFinalScript3 : MonoBehaviour
{
    public string sceneToLoad;

    private const int BossLevel = 3;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        // Avisa al controlador global para desbloquear el siguiente nivel.
        if (FullGameController.Instance != null)
            FullGameController.Instance.OnBossItemCollected(BossLevel);
        else
            LevelProgression.RegisterBossItem(BossLevel); // p. ej. al probar la escena del jefe suelta

        Destroy(gameObject);
        SceneManager.LoadScene(sceneToLoad);
    }
}
