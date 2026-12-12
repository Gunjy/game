using UnityEngine;
using UnityEngine.EventSystems;

public class NewGameButton : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        LevelsController.MenuSelectItem = LevelsController.MenuSelect.newGame;
    }
}
