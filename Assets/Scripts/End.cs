using UnityEngine;
using UnityEngine.SceneManagement;

public class End : MonoBehaviour
{
    [SerializeField] private string nextSceneName;
    private bool isLoadingNextLevel = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isLoadingNextLevel) return;

        if (other.CompareTag("Player"))
        {
            if (string.IsNullOrEmpty(nextSceneName))
            {
                Debug.LogWarning("Next Scene Name não foi preenchido no LevelExit!");
                return;
            }

            isLoadingNextLevel = true;

            if (GameManager1.instance != null)
            {
                GameManager1.instance.CompleteLevel(nextSceneName);
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneName);
            }
        }
    }
}