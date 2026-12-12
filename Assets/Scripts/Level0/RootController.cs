using System.IO;
using UnityEngine;
using StateController;
using System.Collections;

public class RootController : MonoBehaviour
{
    public GameObject levelMesh;
    public Camera playerCamera;
    public PlayerController playerRoot;
    public EnemiesController enemiesRoot;
    public ElementsController elementsRoot;
    public GUIController levelGUI;
    public GameObject clickCursor;
    public LayerMask levelRayCastLayer;
    public LayerMask enemyRayCastLayer;
    public Camera debugCamera;
    public GameObject levelExit;

    public static int LevelID { get; set; }
    public static PlayerEntity PlayerState { get; set; }
    public static EnemyEntity[] EnemiesState { get; set; }
    public static ElementEntity[] ElementsState { get; set; }
    public static GUIState CurrentGUIState { private get; set; }
    public static GameState CurrentGameState { get; private set; }

    public enum GUIState { upDate, outOfDate }
    public enum GameState { onPause, onPlay }


    private WaitForSeconds _clickCursorVisibility;
    private float _currentPlayerX;
    private float _currentPlayerZ;
    private readonly float _rayCastMaxDistance = 50.0f;


    private void Awake()
    {
        debugCamera.enabled = false;
    }
    void Start()
    {
        CurrentGameState = GameState.onPlay;
        float b = Time.realtimeSinceStartup;
        Random.InitState((int)(b * 1000) - ((int)(b * 100)) * 10);
        _clickCursorVisibility = new WaitForSeconds(0.25f);

        LevelID = 0;
        PlayerState = MainController.Levels[LevelID].Player;
        EnemiesState = MainController.Levels[LevelID].Enemies;
        ElementsState = MainController.Levels[LevelID].Elements;
        Instantiate<GameObject>(levelMesh, Vector3.zero, Quaternion.Euler(Vector3.zero));
        Instantiate<GameObject>(levelExit, new Vector3(0.0f, -0.6f, -8.0f), Quaternion.Euler(Vector3.zero));
        playerRoot.StartPlay();
        enemiesRoot.StartPlay();
        elementsRoot.StartPlay();
        levelGUI.ScoreBoardUpdate();
        CurrentGUIState = GUIState.upDate;
        playerCamera.transform.position = new Vector3(playerRoot.PlayerPrefab.transform.position.x + 2.5f,
            playerRoot.PlayerPrefab.transform.position.y + 7.0f, 
            playerRoot.PlayerPrefab.transform.position.z - 2.0f);
        playerCamera.transform.LookAt(playerRoot.PlayerPrefab.transform);
        _currentPlayerX = playerRoot.PlayerPrefab.transform.position.x;
        _currentPlayerZ = playerRoot.PlayerPrefab.transform.position.z;
    }
    void Update()
    {
        if (!Application.isEditor && Input.GetKeyDown(KeyCode.S))
        {
            ScreenCapture.CaptureScreenshot(Application.persistentDataPath + Path.DirectorySeparatorChar + "screen.png");
        }
        if (CurrentGUIState == GUIState.outOfDate) { levelGUI.ScoreBoardUpdate(); CurrentGUIState = GUIState.upDate; }
        
        if (Input.GetKey(KeyCode.Tab)) { playerCamera.enabled = false; debugCamera.enabled = true; }
        else if (playerCamera.enabled == false) { playerCamera.enabled = true; debugCamera.enabled = false; }
        
        if (Input.GetKeyDown(KeyCode.Escape) && CurrentGameState == GameState.onPlay)
        {
            levelGUI.PauseMenu();
            Time.timeScale = 0;
            AudioListener.pause = true;
            CurrentGameState = GameState.onPause;
        }
        else if (Input.GetKeyDown(KeyCode.Escape) && CurrentGameState == GameState.onPause)
        {
            Time.timeScale = 1;
            AudioListener.pause = false;
            levelGUI.ScoreBoardUpdate();
            CurrentGameState = GameState.onPlay;
        }
        else if (Input.GetKeyDown(KeyCode.Space) && CurrentGameState == GameState.onPlay &&
            PlayerState.isFly == false && PlayerState.takeoffs != 0)
        {
            playerRoot.StateOfRestToggle = PlayerController.StateOfRest.fly;
        }
        else if (Input.GetKey(KeyCode.Mouse1) && CurrentGameState == GameState.onPlay &&
            PlayerState.isFly == false)
        {
            playerCamera.transform.RotateAround(playerRoot.PlayerPrefab.transform.position,
                Vector3.up, Input.GetAxis("Mouse X") * 3.5f);
            playerCamera.transform.RotateAround(playerRoot.PlayerPrefab.transform.position,
                playerCamera.transform.right, Input.GetAxis("Mouse Y") * -2.3f);
        }
        else if (Input.GetKeyDown(KeyCode.Mouse0) && CurrentGameState == GameState.onPlay && 
            PlayerState.isFly == false)
        {
            Ray clickPoint = playerCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(clickPoint, out RaycastHit hitClick, _rayCastMaxDistance, enemyRayCastLayer))
            {
                playerRoot.HitClick = hitClick.point;
                playerRoot.HitClickType = PlayerController.HitType.enemy;
                playerRoot.StateOfRestToggle = PlayerController.StateOfRest.run;
            }
            else if (Physics.Raycast(clickPoint, out hitClick, _rayCastMaxDistance, levelRayCastLayer))
            {
                playerRoot.HitClick = hitClick.point;
                playerRoot.HitClickType = PlayerController.HitType.level;
                playerRoot.StateOfRestToggle = PlayerController.StateOfRest.run;
                StartCoroutine(MouseClickCursor(hitClick.point));
            }
        }
    }
    private void LateUpdate()
    {
        if (CurrentGameState == GameState.onPlay)
        {
            float deltaX = PlayerState.posX - _currentPlayerX;
            float deltaZ = PlayerState.posZ - _currentPlayerZ;
            if (deltaX != 0 && deltaZ != 0)
            {
                playerCamera.transform.position += new Vector3(deltaX, 0.0f, deltaZ);
                _currentPlayerX = PlayerState.posX;
                _currentPlayerZ = PlayerState.posZ;
            }
        }
    }
    IEnumerator MouseClickCursor(Vector3 clickPoint)
    {
        GameObject _ = Instantiate<GameObject>(clickCursor, clickPoint, 
            Quaternion.Euler(0.0f, Random.value * 90.0f, 0.0f));
        yield return _clickCursorVisibility;
        Destroy(_);
    }
}
