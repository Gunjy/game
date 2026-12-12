using UnityEngine;
using StateController;
using System.Collections;

public class EnemiesControllerLv1 : MonoBehaviour
{
    public GameObject enemyMesh;


    private GameObject[] _enemiesPrefabs;
    private EnemyEntity[] _updateEnemiesState;
    private EnemyAILv1[] _enemiesChips;
    private readonly float _enemyYCoordinate = -0.31f;
    private bool _init;


    void Update()
    {
        if (_init)
        {
            for (int i = 0; i < _updateEnemiesState.Length; i++)
            {
                _updateEnemiesState[i] = RootControllerLv1.EnemiesState[i];
                if (_updateEnemiesState[i].isFrozen == true) { StartCoroutine(FreezingTime(i)); }

                _updateEnemiesState[i].posX = _enemiesPrefabs[i].transform.position.x;
                _updateEnemiesState[i].posZ = _enemiesPrefabs[i].transform.position.z;
                _updateEnemiesState[i].rotY = _enemiesPrefabs[i].transform.eulerAngles.y;
                RootControllerLv1.EnemiesState[i] = _updateEnemiesState[i];
            }
        }
    }
    IEnumerator FreezingTime(int id)
    {
        float _ = _updateEnemiesState[id].remainFrozen;
        _enemiesChips[id].StateOfRestToggle = EnemyAILv1.StateOfRest.freeze;
        _updateEnemiesState[id].isFrozen = false;
        _updateEnemiesState[id].remainFrozen = 0.0f;
        RootControllerLv1.EnemiesState[id] = _updateEnemiesState[id];
        yield return new WaitForSeconds(_);
        _enemiesChips[id].StateOfRestToggle = EnemyAILv1.StateOfRest.run;
    }
    public void StartPlay()
    {
        _enemiesPrefabs = new GameObject[RootControllerLv1.EnemiesState.Length];
        _enemiesChips = new EnemyAILv1[RootControllerLv1.EnemiesState.Length];
        _updateEnemiesState = new EnemyEntity[RootControllerLv1.EnemiesState.Length];
        foreach (EnemyEntity i in RootControllerLv1.EnemiesState)
        {
            _enemiesPrefabs[i.id] = Instantiate<GameObject>(enemyMesh,
                new Vector3(i.posX, _enemyYCoordinate, i.posZ),
                Quaternion.Euler(new Vector3(0.0f, i.rotY, 0.0f)));
            _enemiesChips[i.id] = _enemiesPrefabs[i.id].GetComponent<EnemyAILv1>();
            _enemiesChips[i.id].StateOfRestToggle = EnemyAILv1.StateOfRest.run;
            _updateEnemiesState[i.id] = i;
        }
        _init = true;
    }
}
