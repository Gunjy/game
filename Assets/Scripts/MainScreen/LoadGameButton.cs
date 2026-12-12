using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class LoadGameButton : MonoBehaviour, IPointerClickHandler
{
    public Action loadClick;

    public void OnPointerClick(PointerEventData eventData)
    {
        loadClick.Invoke();
    }
}
