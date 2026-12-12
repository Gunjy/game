using UnityEngine;
using UnityEngine.SceneManagement;
using StateController;

public class ExitLevel : MonoBehaviour
{
    private readonly float _collisionDelta = 1.0f;

    private void OnTriggerEnter()
    {
        if (Mathf.Abs(transform.position.x - RootController.PlayerState.posX) < _collisionDelta && 
            Mathf.Abs(transform.position.z - RootController.PlayerState.posZ) < _collisionDelta)
        {
            PlayerEntity currentPlayerState = new PlayerEntity { presence = false };
            MainController.Levels[RootController.LevelID].Player = currentPlayerState;
            MainController.Levels[RootController.LevelID].Enemies = RootController.EnemiesState;
            MainController.Levels[RootController.LevelID].Elements = RootController.ElementsState;

            currentPlayerState.presence = true;
            currentPlayerState.health = RootController.PlayerState.health;
            currentPlayerState.stones = RootController.PlayerState.stones;
            currentPlayerState.takeoffs = RootController.PlayerState.takeoffs;
            currentPlayerState.posX = 0.0f;
            currentPlayerState.posZ = 1.2f;
            currentPlayerState.rotY = 180.0f;
            currentPlayerState.isFly = false;
            currentPlayerState.remainFly = 0.0f;
            MainController.Levels[RootController.LevelID + 1].Player = currentPlayerState;
            MainController.NextLevel = true;

            SceneManager.LoadScene("MainScreen");
        }
    }
}
