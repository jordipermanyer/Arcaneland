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

        LevelProgression.RegisterBossItem(BossLevel);

        Destroy(gameObject);
        SceneManager.LoadScene(sceneToLoad);
    }
}
