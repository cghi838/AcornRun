using UnityEngine;
using UnityEngine.SceneManagement;

public class TimelineManager : MonoBehaviour
{
    public GameObject enemy;

    public void OnHideSlimes()
    {
        enemy.SetActive(false);
    }

    public void OnEndIntro()
    {
        SceneManager.LoadScene("StartScene");
    }
}
