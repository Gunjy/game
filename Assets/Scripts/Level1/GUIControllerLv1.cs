using StateController;
using UnityEngine;
using UnityEngine.UI;

public class GUIControllerLv1 : MonoBehaviour
{
    public GameObject scoreBoard;
    public GameObject countingRod;
    public GameObject emptyCountingRod;
    public GameObject healthBoard;
    public GameObject healthHeart;
    public GameObject emptyHealthHeart;
    public GameObject pausePanel;
    public GameObject saveGameButton;
    public GameObject mainMenuButton;
    public GameObject emptyButton;

    private GameObject _scoreBoard;
    private GameObject _pausePanel;
    private AudioSource _menuSound;
    private int[] _countRodX;
    private int[] _countRodY;
    private int[] _countHeartX;
    private int[] _countHeartY;
    private float _SF;


    void Awake()
    {
        _countRodX = new int[] { -4, 16, 36, 56, 76 };
        _countRodY = new int[] { -36, 36 };
        _countHeartX = new int[] { -106, -134 };
        _countHeartY = new int[] { -56, -28, 0, 28, 56 };
        _SF = 1.0f;
        _menuSound = GetComponent<AudioSource>();
        _menuSound.ignoreListenerPause = true;
    }
    public void ScoreBoardUpdate()
    {
        _menuSound.Pause();
        Destroy(_pausePanel);
        Destroy(_scoreBoard);

        if (Application.isEditor) { _SF = 0.5f; }

        _scoreBoard = Instantiate<GameObject>(scoreBoard, transform.position, transform.rotation, transform);
        RectTransform guiPosition = _scoreBoard.GetComponent<RectTransform>();
        guiPosition.anchoredPosition = new Vector2(-130.0f, -120.0f);

        Instantiate<GameObject>(healthBoard,
            new Vector3(_scoreBoard.transform.position.x - 120 * _SF, _scoreBoard.transform.position.y,
            _scoreBoard.transform.position.z), _scoreBoard.transform.rotation, _scoreBoard.transform);

        int[] countItems = new int[] { RootControllerLv1.PlayerState.stones, RootControllerLv1.PlayerState.takeoffs };
        int row = 0;
        foreach (int i in _countRodY)
        {
            foreach (int j in _countRodX)
            {
                if (countItems[row] != 0)
                {
                    Instantiate<GameObject>(countingRod, new Vector3(_scoreBoard.transform.position.x + j * _SF,
                        _scoreBoard.transform.position.y + i * _SF, _scoreBoard.transform.position.z),
                        _scoreBoard.transform.rotation, _scoreBoard.transform);
                    countItems[row]--;
                }
                else
                {
                    Instantiate<GameObject>(emptyCountingRod, new Vector3(_scoreBoard.transform.position.x + j * _SF,
                        _scoreBoard.transform.position.y + i * _SF, _scoreBoard.transform.position.z),
                        _scoreBoard.transform.rotation, _scoreBoard.transform);
                }
            }
            row++;
        }
        int healthIndex = RootControllerLv1.PlayerState.health;
        foreach (int i in _countHeartY)
        {
            foreach (int j in _countHeartX)
            {
                if (healthIndex != 0)
                {
                    Instantiate<GameObject>(healthHeart, new Vector3(_scoreBoard.transform.position.x + j * _SF,
                        _scoreBoard.transform.position.y + i * _SF, _scoreBoard.transform.position.z),
                        _scoreBoard.transform.rotation, _scoreBoard.transform);
                    healthIndex--;
                }
                else
                {
                    Instantiate<GameObject>(emptyHealthHeart, new Vector3(_scoreBoard.transform.position.x + j * _SF,
                        _scoreBoard.transform.position.y + i * _SF, _scoreBoard.transform.position.z),
                        _scoreBoard.transform.rotation, _scoreBoard.transform);
                }
            }
        }
    }
    public void PauseMenu()
    {
        _menuSound.Play();
        Destroy(_scoreBoard);
        GameObject _saveButtonPrefab;

        _pausePanel = Instantiate<GameObject>(pausePanel, transform.position, transform.rotation,
            gameObject.transform);
        _saveButtonPrefab = Instantiate<GameObject>(saveGameButton, new Vector3(_pausePanel.transform.position.x,
            _pausePanel.transform.position.y + 75 * _SF, _pausePanel.transform.position.z),
            _pausePanel.transform.rotation, _pausePanel.transform);
        Instantiate<GameObject>(mainMenuButton, new Vector3(_pausePanel.transform.position.x,
            _pausePanel.transform.position.y - 75 * _SF, _pausePanel.transform.position.z),
            _pausePanel.transform.rotation, _pausePanel.transform);

        SaveGameButton _ = _saveButtonPrefab.GetComponent<SaveGameButton>();
        _.saveClick = SaveMenu;
    }
    public void SaveMenu()
    {
        Destroy(_pausePanel);
        GameObject[] saveItems = new GameObject[3];

        _pausePanel = Instantiate<GameObject>(pausePanel, transform.position, transform.rotation,
            gameObject.transform);

        for (int i = 0; i <= 2; i++)
        {
            float offset;
            if (i == 0) { offset = 100 * _SF; }
            else if (i == 1) { offset = 0.0f; }
            else { offset = -100 * _SF; }

            saveItems[i] = Instantiate<GameObject>(emptyButton, new Vector3(_pausePanel.transform.position.x,
                _pausePanel.transform.position.y + offset, _pausePanel.transform.position.z),
                _pausePanel.transform.rotation, _pausePanel.transform);
            if (MainController.SaveLoad.ItemID[i] == true)
            {
                saveItems[i].GetComponentInChildren<Text>().text = MainController.SaveLoad.ItemIDDate[i];
            }
            SaveMenuItemLv1 _ = saveItems[i].GetComponent<SaveMenuItemLv1>();
            _.ID = i;
        }
    }
}
