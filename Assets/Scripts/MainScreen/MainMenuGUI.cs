using UnityEngine;
using UnityEngine.UI;
using StateController;

public class MainMenuGUI : MonoBehaviour
{
    public GameObject menuPanel_1280;
    public GameObject menuPanel_1920;
    public GameObject newGameButton;
    public GameObject loadGameButton;
    public GameObject exitGameButton;
    public GameObject emptyButton;


    private GameObject _menuPanel;
    private AudioSource _menuMusic;
    private float _SF;
    private bool _wideScreen;


    private void Awake()
    {
        if (!Application.isEditor && (float)Screen.width / (float)Screen.height < 1.5f)
        {
            Screen.SetResolution(1280, 1024, true);
            _wideScreen = false;
        }
        else if (!Application.isEditor && (float)Screen.width / (float)Screen.height > 1.5f)
        {
            Screen.SetResolution(1920, 1080, true);
            _wideScreen = true;
        }
        _SF = 1.0f;
    }
    private void Start()
    {
        _menuMusic = GetComponent<AudioSource>();
    }
    public void MainScreen()
    {
        if (_menuMusic.isPlaying == false) { _menuMusic.Play(); }
        Destroy(_menuPanel);

        if (Application.isEditor)
        {
            _SF = 0.5f;
            _menuPanel = Instantiate<GameObject>(menuPanel_1280, transform.position, transform.rotation,
                gameObject.transform);
        }
        else if (!_wideScreen)
        {
            _menuPanel = Instantiate<GameObject>(menuPanel_1280, transform.position, transform.rotation,
                gameObject.transform);
        }
        else if (_wideScreen)
        {
            _menuPanel = Instantiate<GameObject>(menuPanel_1920, transform.position, transform.rotation,
                gameObject.transform);
        }

        GameObject loadButtonPrefab;

        Instantiate<GameObject>(newGameButton, new Vector3(_menuPanel.transform.position.x,
            _menuPanel.transform.position.y + 150 * _SF, _menuPanel.transform.position.z + 1.0f),
            _menuPanel.transform.rotation, _menuPanel.transform);
        loadButtonPrefab = Instantiate<GameObject>(loadGameButton, new Vector3(_menuPanel.transform.position.x,
            _menuPanel.transform.position.y, _menuPanel.transform.position.z),
            _menuPanel.transform.rotation, _menuPanel.transform);
        Instantiate<GameObject>(exitGameButton, new Vector3(_menuPanel.transform.position.x,
            _menuPanel.transform.position.y - 150 * _SF, _menuPanel.transform.position.z),
            _menuPanel.transform.rotation, _menuPanel.transform);

        LoadGameButton _ = loadButtonPrefab.GetComponent<LoadGameButton>();
        _.loadClick = LoadMenu;
    }
    public void LoadMenu()
    {
        Destroy(_menuPanel);
        GameObject[] loadItems = new GameObject[3];

        if (Application.isEditor)
        {
            _SF = 0.5f;
            _menuPanel = Instantiate<GameObject>(menuPanel_1280, transform.position, transform.rotation,
                gameObject.transform);
        }
        else if (!_wideScreen)
        {
            _menuPanel = Instantiate<GameObject>(menuPanel_1280, transform.position, transform.rotation,
                gameObject.transform);
        }
        else if (_wideScreen)
        {
            _menuPanel = Instantiate<GameObject>(menuPanel_1920, transform.position, transform.rotation,
                gameObject.transform);
        }

        for (int i = 0; i <= 2; i++)
        {
            float offset;
            if (i == 0) { offset = 150 * _SF; }
            else if (i == 1) { offset = 0.0f; }
            else { offset = -150 * _SF; }

            loadItems[i] = Instantiate<GameObject>(emptyButton, new Vector3(_menuPanel.transform.position.x,
                _menuPanel.transform.position.y + offset, _menuPanel.transform.position.z),
                _menuPanel.transform.rotation, _menuPanel.transform);
            if (MainController.SaveLoad.ItemID[i] == true)
            {
                loadItems[i].GetComponentInChildren<Text>().text = MainController.SaveLoad.ItemIDDate[i];
            }
            LoadMenuItem _ = loadItems[i].GetComponent<LoadMenuItem>();
            _.ID = i;
        }
    }
}
