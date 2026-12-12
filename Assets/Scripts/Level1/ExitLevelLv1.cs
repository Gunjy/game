using UnityEngine;
using UnityEngine.SceneManagement;
using StateController;

public class ExitLevelLv1 : MonoBehaviour
{
    private readonly float _collisionDelta = 1.0f;

    private void OnTriggerEnter()
    {
        if (Mathf.Abs(transform.position.x - RootControllerLv1.PlayerState.posX) < _collisionDelta &&
            Mathf.Abs(transform.position.z - RootControllerLv1.PlayerState.posZ) < _collisionDelta)
        {
            PlayerEntity currentPlayerState = new PlayerEntity { presence = false };
            MainController.Levels[RootControllerLv1.LevelID].Player = currentPlayerState;
            MainController.Levels[RootControllerLv1.LevelID].Enemies = RootControllerLv1.EnemiesState;
            MainController.Levels[RootControllerLv1.LevelID].Elements = RootControllerLv1.ElementsState;

            currentPlayerState.presence = true;
            currentPlayerState.health = RootControllerLv1.PlayerState.health;
            currentPlayerState.stones = RootControllerLv1.PlayerState.stones;
            currentPlayerState.takeoffs = RootControllerLv1.PlayerState.takeoffs;
            currentPlayerState.posX = 0.0f;
            currentPlayerState.posZ = -6.5f;
            currentPlayerState.rotY = 0.0f;
            currentPlayerState.isFly = false;
            currentPlayerState.remainFly = 0.0f;
            MainController.Levels[RootControllerLv1.LevelID - 1].Player = currentPlayerState;
            MainController.NextLevel = true;

            SceneManager.LoadScene("MainScreen");
        }
    }
}
