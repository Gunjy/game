using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class SaveGameButton : MonoBehaviour, IPointerClickHandler
{
    public Action saveClick;

    public void OnPointerClick(PointerEventData eventData)
    {
        saveClick.Invoke();
    }
}
