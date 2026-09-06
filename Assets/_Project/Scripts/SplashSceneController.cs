using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class SplashSceneController : MonoBehaviour
{
    [SerializeField, Min(0f)]
    private float duration = 5f;

    private IEnumerator Start()
    {
        yield return new WaitForSecondsRealtime(duration);

        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;
        SceneManager.LoadScene(nextScene);
    }
}