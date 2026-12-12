using UnityEngine;
using UnityEngine.SceneManagement;
using StateController;

public class StoneLv1 : MonoBehaviour
{
    public LayerMask playerRayCastLayer;
    public LayerMask enemyRayCastLayer;
    public AudioClip playerHitSound;

    private PlayerEntity _playerTarget;
    private EnemyEntity[] _enemyTarget;
    private readonly float _deltaTarget = 0.7f;
    private readonly float _rayCastMaxDistance = 50.0f;
    private readonly float _destroyingDistance = 0.05f;


    void Start()
    {
        _enemyTarget = new EnemyEntity[RootControllerLv1.EnemiesState.Length];
    }
    void Update()
    {
        Ray lookAhead = new Ray(transform.position, transform.forward);
        if (Physics.SphereCast(lookAhead, 0.07f, out RaycastHit stoneHit, _rayCastMaxDistance, enemyRayCastLayer) &&
                    stoneHit.distance < _destroyingDistance)
        {
            for (int i = 0; i < _enemyTarget.Length; i++)
            {
                _enemyTarget[i] = RootControllerLv1.EnemiesState[i];
                if (_enemyTarget[i].isFrozen == false &&
                    Mathf.Abs(_enemyTarget[i].posX - stoneHit.point.x) < _deltaTarget &&
                    Mathf.Abs(_enemyTarget[i].posZ - stoneHit.point.z) < _deltaTarget)
                {
                    _enemyTarget[i].isFrozen = true;
                    _enemyTarget[i].remainFrozen = 4.0f;
                    RootControllerLv1.EnemiesState[i] = _enemyTarget[i];
                }
            }
            Destroy(gameObject);
        }
        else if (Physics.SphereCast(lookAhead, 0.07f, out stoneHit, _rayCastMaxDistance, playerRayCastLayer) &&
                    stoneHit.distance < _destroyingDistance)
        {
            _playerTarget = RootControllerLv1.PlayerState;
            if (_playerTarget.health > 1)
            {
                AudioSource.PlayClipAtPoint(playerHitSound, transform.position, 0.7f);
                _playerTarget.health--;
                RootControllerLv1.PlayerState = _playerTarget;
                RootControllerLv1.CurrentGUIState = RootControllerLv1.GUIState.outOfDate;
                Destroy(gameObject);
            }
            else
            {
                MainController.NextLevel = false;
                SceneManager.LoadScene("MainScreen");
            }
        }
        else if (Physics.SphereCast(lookAhead, 0.07f, out stoneHit, _rayCastMaxDistance) &&
            stoneHit.distance < _destroyingDistance)
        {
            Destroy(gameObject);
        }
        else
        {
            transform.Translate(Vector3.forward * Time.deltaTime * 1.5f);
        }
    }
}
