using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using StateController;
using System.Collections;

public class LevelsController : MonoBehaviour
{
    public MainMenuGUI menuScreen;


    public static MenuSelect MenuSelectItem;
    public enum MenuSelect { wait, newGame, loadGame }

    
    private void Awake()
    {
        MainController.Init();
        MenuSelectItem = MenuSelect.wait;
    }
    IEnumerator Start()
    {
        yield return new WaitForSeconds(0.5f);
        if (MainController.NextLevel == true)
        {
            StartGame();
        }
        else
        {
            menuScreen.MainScreen();
        }
    }
    private void Update()
    {
        if (!Application.isEditor && Input.GetKeyDown(KeyCode.S))
        {
            ScreenCapture.CaptureScreenshot(Application.persistentDataPath + Path.DirectorySeparatorChar + "screen.png");
        }
        if (Input.GetKeyDown(KeyCode.Escape)) { menuScreen.MainScreen(); }
        if (MenuSelectItem == MenuSelect.newGame)
        {
            MainController.NewGame();
            StartGame();
        }
        else if(MenuSelectItem == MenuSelect.loadGame)
        {
            StartGame();
        }
    }
    private void StartGame()
    {
        int statusOK = 0;
        int currentSceneID = 500;
        foreach (ILevel i in MainController.Levels)
        {
            PlayerEntity _ = i.Player;
            if (_.presence == true) { statusOK++; currentSceneID = i.ID; }
        }
        if (statusOK == 1 && currentSceneID == 0) { SceneManager.LoadScene("LevelZero"); }
        else if (statusOK == 1 && currentSceneID == 1) { SceneManager.LoadScene("FutureScene"); }
        else { Debug.LogError("Incorrect data..."); }
    }
}
