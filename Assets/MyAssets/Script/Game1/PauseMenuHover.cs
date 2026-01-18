using UnityEngine;
using UnityEngine.EventSystems;

public class PauseMenuHover : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler

{
   public PauseSelector menu;
    public int index;

    public void OnPointerEnter(PointerEventData eventData)
    {
        menu.SetIndex(index);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        menu.ActivateItem(index);
    }
}
