using UnityEngine;
using StateController;
using System.Collections;

public class PlayerControllerLv1 : MonoBehaviour
{
    public GameObject playerMesh;
    public GameObject stoneMesh;

    public GameObject PlayerPrefab { get; private set; }
    public Vector3 HitClick { private get; set; }
    public HitType HitClickType { private get; set; }
    public StateOfRest StateOfRestToggle { private get; set; }

    public enum HitType { level, enemy, element }
    public enum StateOfRest { stay, run, fly }


    private PlayerEntity _updatePlayerState;
    private PlayerBody _playerBody;
    private float _playerScrewRotation = 0.0f;
    private WaitForSeconds _flyingModeTick;
    private readonly float _speed = 0.5f;
    private readonly float _angularSpeed = 0.5f;
    private readonly float _playerYCoordinate = -0.31f;


    void Update()
    {
        if (StateOfRestToggle == StateOfRest.run && RootControllerLv1.PlayerState.isFly == false)
        {
            _updatePlayerState = RootControllerLv1.PlayerState;

            Vector3 dirOfMovement = new Vector3(HitClick.x, 0.0f, HitClick.z) -
                new Vector3(PlayerPrefab.transform.position.x, 0.0f, PlayerPrefab.transform.position.z);

            if (Mathf.Abs(PlayerPrefab.transform.rotation.y - Quaternion.LookRotation(dirOfMovement).y) > 0.003 ||
                Mathf.Abs(PlayerPrefab.transform.rotation.w - Quaternion.LookRotation(dirOfMovement).w) > 0.01)
            {
                Vector3 setDirection = Vector3.RotateTowards(PlayerPrefab.transform.forward, dirOfMovement,
                _angularSpeed * Time.deltaTime, 0.0f);
                PlayerPrefab.transform.rotation = Quaternion.LookRotation(setDirection);
            }
            else if (HitClickType == HitType.level &&
                (Mathf.Abs(dirOfMovement.x) > 0.05 || Mathf.Abs(dirOfMovement.z) > 0.05))
            {
                PlayerPrefab.transform.position = Vector3.MoveTowards(PlayerPrefab.transform.position,
                    new Vector3(HitClick.x, _playerYCoordinate, HitClick.z), _speed * Time.deltaTime);
                ScrewRotationFrame(1250.0f);
            }
            else if (HitClickType == HitType.enemy)
            {
                if (RootControllerLv1.PlayerState.stones != 0)
                {
                    Instantiate<GameObject>(stoneMesh,
                        PlayerPrefab.transform.position + PlayerPrefab.transform.TransformVector(0.0f, 0.5f, 0.4f),
                        PlayerPrefab.transform.rotation);
                    _updatePlayerState.stones--;
                    RootControllerLv1.CurrentGUIState = RootControllerLv1.GUIState.outOfDate;
                }
                StateOfRestToggle = StateOfRest.stay;
            }
            else
            {
                StateOfRestToggle = StateOfRest.stay;
            }
            _updatePlayerState.posX = PlayerPrefab.transform.position.x;
            _updatePlayerState.posZ = PlayerPrefab.transform.position.z;
            _updatePlayerState.rotY = PlayerPrefab.transform.eulerAngles.y;
            RootControllerLv1.PlayerState = _updatePlayerState;
        }
        else if (StateOfRestToggle == StateOfRest.fly && RootControllerLv1.PlayerState.isFly == false)
        {
            _updatePlayerState = RootControllerLv1.PlayerState;

            _updatePlayerState.isFly = true;
            _updatePlayerState.remainFly = 3.0f;
            _updatePlayerState.takeoffs--;
            RootControllerLv1.PlayerState = _updatePlayerState;
            RootControllerLv1.CurrentGUIState = RootControllerLv1.GUIState.outOfDate;
            StartCoroutine(FlyingMode());
        }
        else if (StateOfRestToggle == StateOfRest.stay && RootControllerLv1.PlayerState.isFly == false)
        {
            _updatePlayerState = RootControllerLv1.PlayerState;

            ScrewRotationFrame(250.0f);
        }
    }
    IEnumerator FlyingMode()
    {
        _updatePlayerState = RootControllerLv1.PlayerState;

        _playerScrewRotation = 0.0f;
        _playerBody.playerScrew.localEulerAngles = new Vector3(0.0f, 0.0f, _playerScrewRotation);
        for (int i = 0; i < 20; i++)
        {
            _playerBody.playerScrew.position += _playerBody.playerScrew.TransformVector(0.0f, 0.0f, -0.005f);
            yield return _flyingModeTick;
        }
        Vector3 pointOfRotation = _playerBody.playerScrew.position +
            _playerBody.playerScrew.TransformVector(0.0f, 0.0f, 0.33f);
        for (int i = 0; i < 20; i++)
        {
            _playerBody.playerScrew.RotateAround(pointOfRotation, _playerBody.playerScrew.right, 4.5f);
            yield return _flyingModeTick;
        }
        float verticalScrewRotation = 0.0f;
        float halfTime = _updatePlayerState.remainFly / 2.0f;
        Vector3 currentPlayerposition = PlayerPrefab.transform.position;
        while (_updatePlayerState.remainFly > 0.0f)
        {
            verticalScrewRotation += 50.0f;
            _playerBody.playerScrew.localEulerAngles = new Vector3(90.0f, 0.0f, verticalScrewRotation);
            if (_updatePlayerState.remainFly > halfTime)
            {
                PlayerPrefab.transform.position += new Vector3(0.0f, 0.02f, 0.0f);
            }
            else
            {
                PlayerPrefab.transform.position -= new Vector3(0.0f, 0.02f, 0.0f);
            }
            yield return _flyingModeTick;
            _updatePlayerState.remainFly -= 0.015f; // value equal _flyingModeTick
        }
        _updatePlayerState.remainFly = 0.0f;
        RootControllerLv1.PlayerState = _updatePlayerState;
        _playerBody.playerScrew.localEulerAngles = new Vector3(90.0f, 0.0f, 0.0f);
        PlayerPrefab.transform.position = currentPlayerposition;
        for (int i = 0; i < 20; i++)
        {
            _playerBody.playerScrew.RotateAround(pointOfRotation, _playerBody.playerScrew.right, -4.5f);
            yield return _flyingModeTick;
        }
        for (int i = 0; i < 20; i++)
        {
            _playerBody.playerScrew.position += _playerBody.playerScrew.TransformVector(0.0f, 0.0f, 0.005f);
            yield return _flyingModeTick;
        }
        _updatePlayerState.isFly = false;
        RootControllerLv1.PlayerState = _updatePlayerState;
        StateOfRestToggle = StateOfRest.stay;
    }
    void ScrewRotationFrame(float speed)
    {
        _playerScrewRotation += speed * Time.deltaTime;
        _playerBody.playerScrew.localEulerAngles = new Vector3(0.0f, 0.0f, _playerScrewRotation);
    }
    public void StartPlay()
    {
        PlayerPrefab = Instantiate<GameObject>(playerMesh,
            new Vector3(RootControllerLv1.PlayerState.posX, _playerYCoordinate, RootControllerLv1.PlayerState.posZ),
            Quaternion.Euler(new Vector3(0.0f, RootControllerLv1.PlayerState.rotY, 0.0f)));
        _playerBody = PlayerPrefab.GetComponent<PlayerBody>();
        _playerBody.collisionHandler = PlayerBodyCollision;
        _updatePlayerState = RootControllerLv1.PlayerState;
        _updatePlayerState.isFly = false;
        _updatePlayerState.remainFly = 0.0f;
        RootControllerLv1.PlayerState = _updatePlayerState;
        StateOfRestToggle = StateOfRest.stay;
        _flyingModeTick = new WaitForSeconds(0.015f);
    }
    public void PlayerBodyCollision() { StateOfRestToggle = StateOfRest.stay; }
}
