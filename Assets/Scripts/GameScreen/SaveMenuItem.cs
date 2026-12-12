using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using StateController;

public class SaveMenuItem : MonoBehaviour, IPointerClickHandler
{
    public int ID;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.clickCount == 2)
        {
            MainController.Levels[RootController.LevelID].Player = RootController.PlayerState;
            MainController.Levels[RootController.LevelID].Enemies = RootController.EnemiesState;
            MainController.Levels[RootController.LevelID].Elements = RootController.ElementsState;

            if (MainController.SaveLoad.SaveGame(ID))
            {
                GetComponentInChildren<Text>().text = MainController.SaveLoad.ItemIDDate[ID];
            }
        }
    }
}
