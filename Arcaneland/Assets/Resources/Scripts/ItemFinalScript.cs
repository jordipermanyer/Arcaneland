using UnityEngine;
using UnityEngine.SceneManagement;

// Objeto que suelta el jefe del nivel 1. Al recogerlo desbloquea el siguiente nivel.
public class ItemFinalScript : MonoBehaviour
{
    public string sceneToLoad;

    private const int BossLevel = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        LevelProgression.RegisterBossItem(BossLevel);

        Destroy(gameObject);
        SceneManager.LoadScene(sceneToLoad);
    }
}
