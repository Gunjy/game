using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using StateController;

public class MainMenuButton : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        Time.timeScale = 1;
        AudioListener.pause = false;
        MainController.NextLevel = false;
        SceneManager.LoadScene("MainScreen");
    }
}
