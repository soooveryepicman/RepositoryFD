using UnityEngine;

public class MenuScript : MonoBehaviour
{
    public GameObject optionsCanvas;
    public GameObject menuCanvas;
    public static float fov = 30f;
    public Camera Camera;
    public void PlayGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("TutorialScene");
    }
    public void QuitGame()
    {
        Application.Quit();
    }
    public void Options()
    {
        menuCanvas.SetActive(false);
        optionsCanvas.SetActive(true);
       
    }
    public void slider()
    {
        Camera.fieldOfView = fov;
    }
    private void Update()
    {
        slider();
    }
}
