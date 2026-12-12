using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using StateController;

public class SaveMenuItemLv1 : MonoBehaviour, IPointerClickHandler
{
    public int ID;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.clickCount == 2)
        {
            MainController.Levels[RootControllerLv1.LevelID].Player = RootControllerLv1.PlayerState;
            MainController.Levels[RootControllerLv1.LevelID].Enemies = RootControllerLv1.EnemiesState;
            MainController.Levels[RootControllerLv1.LevelID].Elements = RootControllerLv1.ElementsState;

            if (MainController.SaveLoad.SaveGame(ID))
            {
                GetComponentInChildren<Text>().text = MainController.SaveLoad.ItemIDDate[ID];
            }
        }
    }
}
