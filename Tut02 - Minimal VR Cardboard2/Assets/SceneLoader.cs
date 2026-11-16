using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    void Start()
    {
        // Load Robot Animations Demo additively so both scenes
        // are active simultaneously and can interact
        if (!SceneManager.GetSceneByName("Robot Animations Demo").isLoaded)
        {
            SceneManager.LoadScene("Robot Animations Demo", LoadSceneMode.Additive);
        }
    }
}