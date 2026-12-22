using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class 自动售货机控制代码 : MonoBehaviour
{
    public BoxCollider2D 投币框, 取货框;
    [SerializeField] private BoxCollider2D[] 商品框 = new BoxCollider2D[8];
    public Animator 动画;
    [SerializeField] private GameObject 闪光总控;
    [SerializeField] private Animator[] 闪光动画 = new Animator[3];
    private const int 投币动画 = -2;
    private const int 取货动画 = -1;
    private const int 清除动画信号 = 0;
    // Start is called before the first frame update
    void Start()
    {
        设置商品框(false);
        取货框.enabled=false;
    }

    // Update is called once per frame
    void Update()
    {
        鼠标点击();
    }

    void 鼠标点击()
    {
        if (!Input.GetMouseButtonDown(0)) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
        Vector3 屏幕坐标 = Input.mousePosition;
        Vector3 世界坐标 = Camera.main.ScreenToWorldPoint(屏幕坐标);
        Vector2 鼠标点击坐标 = new Vector2(世界坐标.x, 世界坐标.y);
        Collider2D 点击 = Physics2D.OverlapPoint(鼠标点击坐标);
        处理点击(点击);
    }
    private void 处理点击(Collider2D 点击)
    {
        if (点击 == null && 投币框.enabled == true) 开启闪光();
        if (点击 == null) return;
        if (点击 == 投币框) { 动画.SetInteger("状态", 投币动画); return; }
        if (点击 == 取货框) { 动画.SetInteger("状态", 取货动画); return; }
        for (int i=0;i<商品框.Length;i++)
        {
            if (点击 == 商品框[i]) { 动画.SetInteger("状态", i+1); return; }
        }
    }
    
    public void 投币框开启() { 投币框.enabled = true; }
    public void 投币框关闭() { 投币框.enabled = false; }
    
    private void 设置商品框(bool 开关)
    {
        foreach (BoxCollider2D 框 in 商品框)
        {
            if (框 != null) 框.enabled = 开关;
        }
    }
    public void 点单框开启() { 设置商品框(true); }
    public void 点单框关闭() { 设置商品框(false); }
    public void 取货框开启(){ 取货框.enabled = true; }
    public void 取货框关闭(){ 取货框.enabled = false; }

    public void 回归常态(){ 动画.SetInteger("状态", 清除动画信号); }
    private void 开启闪光()
    {
        if (闪光总控 == null) return;
        闪光总控.SetActive(true);
        CancelInvoke(nameof(关闭闪光));
        Invoke(nameof(关闭闪光), 1.2f);
    }
    private void 关闭闪光() { 闪光总控.SetActive(false); }
}
