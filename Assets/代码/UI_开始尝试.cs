using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class UI_开始尝试 : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public Animator 动画;
    public GameObject 实体层;
    public GameObject UI层;
    public void OnPointerEnter(PointerEventData eventData)
    {
        动画.SetBool("鼠标进入", true);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        动画.SetBool("鼠标进入", false);
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        实体层.SetActive(true);
        UI层.SetActive(false);
    }
}
