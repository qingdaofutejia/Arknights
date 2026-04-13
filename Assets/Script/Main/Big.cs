using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Big : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    Image img;

    private bool isHovering = false;

    void Start()
    {
        img = GetComponent<Image>();
    }

    void Update()
    {
        if(isHovering)
        {
            transform.DOScale(1.2f, 0.2f);
        }
        else
        {
            transform.DOScale(1f, 0.2f);
        }
    }

    // 鼠标进入
    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovering = true;
    }

    // 鼠标离开
    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
    }


}
