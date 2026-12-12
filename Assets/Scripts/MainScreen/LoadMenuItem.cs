using UnityEngine;
using UnityEngine.EventSystems;
using StateController;

public class LoadMenuItem : MonoBehaviour, IPointerClickHandler
{
    public int ID;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.clickCount == 2)
        {
            MainController.SaveLoad.LoadGame(ID);
        }
    }
}
