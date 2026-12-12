using UnityEngine;
using StateController;
using System.Collections;

public class EnemiesController : MonoBehaviour
{
    public GameObject enemyMesh;


    private GameObject[] _enemiesPrefabs;
    private EnemyEntity[] _updateEnemiesState;
    private EnemyAI[] _enemiesChips;
    private readonly float _enemyYCoordinate = -0.31f;
    private bool _init;


    void Update()
    {
        if (_init)
        {
            for (int i = 0; i < _updateEnemiesState.Length; i++)
            {
                _updateEnemiesState[i] = RootController.EnemiesState[i];
                if (_updateEnemiesState[i].isFrozen == true) { StartCoroutine(FreezingTime(i)); }

                _updateEnemiesState[i].posX = _enemiesPrefabs[i].transform.position.x;
                _updateEnemiesState[i].posZ = _enemiesPrefabs[i].transform.position.z;
                _updateEnemiesState[i].rotY = _enemiesPrefabs[i].transform.eulerAngles.y;
                RootController.EnemiesState[i] = _updateEnemiesState[i];
            }
        }
    }
    IEnumerator FreezingTime(int id)
    {
        float _ = _updateEnemiesState[id].remainFrozen;
        _enemiesChips[id].StateOfRestToggle = EnemyAI.StateOfRest.freeze;
        _updateEnemiesState[id].isFrozen = false;
        _updateEnemiesState[id].remainFrozen = 0.0f;
        RootController.EnemiesState[id] = _updateEnemiesState[id];
        yield return new WaitForSeconds(_);
        _enemiesChips[id].StateOfRestToggle = EnemyAI.StateOfRest.run;
    }
    public void StartPlay()
    {
        _enemiesPrefabs = new GameObject[RootController.EnemiesState.Length];
        _enemiesChips = new EnemyAI[RootController.EnemiesState.Length];
        _updateEnemiesState = new EnemyEntity[RootController.EnemiesState.Length];
        foreach (EnemyEntity i in RootController.EnemiesState)
        {
            _enemiesPrefabs[i.id] = Instantiate<GameObject>(enemyMesh, 
                new Vector3(i.posX, _enemyYCoordinate, i.posZ),
                Quaternion.Euler(new Vector3(0.0f, i.rotY, 0.0f)));
            _enemiesChips[i.id] = _enemiesPrefabs[i.id].GetComponent<EnemyAI>();
            _enemiesChips[i.id].StateOfRestToggle = EnemyAI.StateOfRest.run;
            _updateEnemiesState[i.id] = i;
        }
        _init = true;
    }
}
