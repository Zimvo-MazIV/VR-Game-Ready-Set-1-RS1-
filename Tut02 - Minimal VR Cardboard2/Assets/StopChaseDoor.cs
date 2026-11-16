using UnityEngine;
using UnityEngine.SceneManagement;

public class StopChaseDoor : MonoBehaviour
{
    public float triggerDistance = 3f;
    public GameObject gameOverScreen;
    public float gameOverDelay = 3f;

    private Transform player;
    private bool triggered = false;

    void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) player = p.transform;

        if (gameOverScreen != null)
            gameOverScreen.SetActive(false);
    }

    void Update()
    {
        if (triggered || player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);

        if (dist <= triggerDistance)
        {
            triggered = true;
            Debug.Log("Player reached StopChaseDoor - Game Over!");
            StartCoroutine(GameOverRoutine());
        }
    }

    System.Collections.IEnumerator GameOverRoutine()
    {
        if (gameOverScreen != null)
            gameOverScreen.SetActive(true);
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(3f);
        Time.timeScale = 1f;

        // Explicitly reload Prototype Map which will additively
        // reload Robot Animations Demo via SceneLoader
        SceneManager.LoadScene("Prototype Map", LoadSceneMode.Single);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, triggerDistance);
    }
}