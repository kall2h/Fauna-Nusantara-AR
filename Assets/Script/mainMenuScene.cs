
using UnityEngine;
using UnityEngine.SceneManagement;

public class mainMenuScene : MonoBehaviour
{
    public void BackToMainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("mainMenu");
    }
}
