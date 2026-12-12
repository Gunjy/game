using System.Collections;
using UnityEngine;

public class EnemyAILv1 : MonoBehaviour
{
    public GameObject stoneMesh;
    public LayerMask playerRayCastLayer;
    public LayerMask wallsRayCastLayer;
    public LayerMask enemyRayCastLayer;
    public GameObject headlightGlass;

    public StateOfRest StateOfRestToggle { get; set; }
    public enum StateOfRest { run, turn, attack, freeze }


    private Rigidbody _enemyBody;
    private WaitForSeconds _reloadTime;
    private Material _headlightGlassColor;
    private AudioSource _enemySound;
    private bool _headlightGlassColorEnable;
    private readonly float _rayCastMaxDistance = 50.0f;
    private readonly float _minObstacleDistance = 0.85f;
    private readonly float _speed = 0.25f;
    private readonly float _angularSpeed = 25.0f;
    private readonly float _attackAngularSpeed = 0.5f;

    private float _targetPosX;
    private float _targetPosZ;
    private bool _attackAbility;

    private float _rotationY;
    private float _rotationSign;
    private float RotationY
    {
        get { return _rotationY; }
        set
        {
            float x = transform.localEulerAngles.y + value;
            if (x > 360.0f) { _rotationY = x - 360.0f; }
            else if (x < 0.0f) { _rotationY = 360.0f - Mathf.Abs(x); }
            else { _rotationY = x; }
        }
    }


    void Start()
    {
        _enemyBody = GetComponent<Rigidbody>();
        _enemyBody.freezeRotation = true;
        _headlightGlassColor = headlightGlass.GetComponent<Renderer>().material;
        _headlightGlassColorEnable = true;
        _enemySound = GetComponent<AudioSource>();
        _reloadTime = new WaitForSeconds(5.0f);
        _attackAbility = true;
    }
    void Update()
    {
        if (StateOfRestToggle == StateOfRest.run)
        {
            if (_enemySound.isPlaying == false) { _enemySound.Play(); }
            if (_headlightGlassColorEnable == false)
            {
                Color _ = _headlightGlassColor.GetColor("_EmissionColor");
                _headlightGlassColor.SetColor("_EmissionColor", _ * 10.0f);
                _headlightGlassColorEnable = true;
            }
            Ray lookAhead = new Ray(transform.position, transform.forward);
            if (Physics.SphereCast(lookAhead, 0.2f, out RaycastHit obstacleHit, _rayCastMaxDistance,
                wallsRayCastLayer) && obstacleHit.distance < _minObstacleDistance)
            {
                ChangeDirection();
                StateOfRestToggle = StateOfRest.turn;
            }
            else if (Physics.SphereCast(lookAhead, 0.2f, out obstacleHit, _rayCastMaxDistance,
                enemyRayCastLayer) && obstacleHit.distance < _minObstacleDistance)
            {
                ChangeDirection();
                StateOfRestToggle = StateOfRest.turn;
            }
            else if (Physics.SphereCast(lookAhead, 0.35f, out obstacleHit, _rayCastMaxDistance,
                playerRayCastLayer) && RootControllerLv1.PlayerState.isFly == true && obstacleHit.distance < 2.0f)
            {
                ChangeDirection();
                StateOfRestToggle = StateOfRest.turn;
            }
            else if (Physics.SphereCast(lookAhead, 0.25f, out RaycastHit narrowTargetHit, _rayCastMaxDistance,
                playerRayCastLayer) && RootControllerLv1.PlayerState.isFly == false)
            {
                if (!Physics.SphereCast(lookAhead, 0.1f, narrowTargetHit.distance, wallsRayCastLayer) &&
                    _attackAbility == true)
                {
                    Instantiate<GameObject>(stoneMesh,
                        transform.position + transform.TransformVector(0.0f, 0.5f, 0.4f), transform.rotation);
                    _attackAbility = false;
                    StartCoroutine(ReloadWeapon());
                }
                if (narrowTargetHit.distance > 1.0f)
                {
                    transform.Translate(Vector3.forward * Time.deltaTime * _speed);
                }
            }
            else if (Physics.SphereCast(lookAhead, 0.8f, out RaycastHit wideTargetHit, _rayCastMaxDistance,
                playerRayCastLayer) && RootControllerLv1.PlayerState.isFly == false)
            {
                _targetPosX = wideTargetHit.point.x;
                _targetPosZ = wideTargetHit.point.z;
                StateOfRestToggle = StateOfRest.attack;
            }
            else
            {
                transform.Translate(Vector3.forward * Time.deltaTime * _speed * 1.5f);
            }
        }
        else if (StateOfRestToggle == StateOfRest.attack)
        {
            Vector3 dirOfMovement = new Vector3(_targetPosX, 0.0f, _targetPosZ) -
                new Vector3(transform.position.x, 0.0f, transform.position.z);
            if (Mathf.Abs(transform.rotation.y - Quaternion.LookRotation(dirOfMovement).y) > 0.003 ||
                Mathf.Abs(transform.rotation.w - Quaternion.LookRotation(dirOfMovement).w) > 0.01)
            {
                Vector3 setDirection = Vector3.RotateTowards(transform.forward, dirOfMovement,
                    _attackAngularSpeed * Time.deltaTime, 0.0f);
                transform.rotation = Quaternion.LookRotation(setDirection);
            }
            else
            {
                StateOfRestToggle = StateOfRest.run;
            }
        }
        else if (StateOfRestToggle == StateOfRest.turn)
        {
            Ray lookAhead = new Ray(transform.position, transform.forward);
            if (Physics.SphereCast(lookAhead, 0.8f, out RaycastHit wideTargetHit, _rayCastMaxDistance,
                playerRayCastLayer) && !Physics.SphereCast(lookAhead, 0.1f, wideTargetHit.distance,
                wallsRayCastLayer) && RootControllerLv1.PlayerState.isFly == false)
            {
                StateOfRestToggle = StateOfRest.run;
            }
            else if (Mathf.Abs(RotationY - transform.localEulerAngles.y) > 1.0f)
            {
                transform.localEulerAngles = new Vector3(0.0f,
                    transform.localEulerAngles.y + _angularSpeed * Time.deltaTime * _rotationSign, 0.0f);
            }
            else
            {
                StateOfRestToggle = StateOfRest.run;
            }
        }
        else if (StateOfRestToggle == StateOfRest.freeze)
        {
            if (_headlightGlassColorEnable == true)
            {
                Color _ = _headlightGlassColor.GetColor("_EmissionColor");
                _headlightGlassColor.SetColor("_EmissionColor", _ / 10.0f);
                _headlightGlassColorEnable = false;
            }
            _enemySound.Pause();
        }
    }
    private void ChangeDirection()
    {
        float angle = Random.Range(45.0f, 135.0f);
        if (Random.Range(-1.0f, 1.0f) > 0) { RotationY = angle; _rotationSign = 1.0f; }
        else { RotationY = -angle; _rotationSign = -1.0f; }
    }
    IEnumerator ReloadWeapon()
    {
        yield return _reloadTime;
        _attackAbility = true;
    }
    private void OnCollisionEnter()
    {
        Ray lookAhead = new Ray(transform.position, transform.forward);
        if (Physics.SphereCast(lookAhead, 0.25f, out RaycastHit obstacleHit, _rayCastMaxDistance)
            && obstacleHit.distance < 1.0f)
        {
            ChangeDirection();
            StateOfRestToggle = StateOfRest.turn;
        }
        else
        {
            StateOfRestToggle = StateOfRest.run;
        }
    }
}
