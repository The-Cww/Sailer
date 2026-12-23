using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class 自动售货机控制代码 : MonoBehaviour
{
    public Collider2D 投币框, 取货框;
    [SerializeField] private Collider2D[] 商品框 = new Collider2D[8];
    Dictionary<Collider2D, int> 商品框下标 = new Dictionary<Collider2D, int>();
    private bool 点单开关;
    public Animator 动画;
    [SerializeField] private GameObject 闪光总控;
    private enum 交易阶段 { 待投币, 投币中, 已付待选, 出货中, 待取货, 取货中 };
    private 交易阶段 当前交易阶段;
    private const int 投币动画 = -2;
    private const int 取货动画 = -1;
    private const int 清除动画信号 = 0;
    void Start()
    {
        当前交易阶段 = 交易阶段.待投币;
        点单开关 = false;
        取货框.enabled=false;
        for (int i=0;i<商品框.Length;i++)
        {
            Collider2D 框 = 商品框[i];
            if (框 == null) continue;
            if (商品框下标.TryGetValue(框, out int 旧下标)) continue;
            商品框下标.Add(框, i);
        }
    }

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
        if (点击 == null) return;
        if (商品框下标.TryGetValue(点击, out int 下标))
        {
            if (投币框.enabled) { 开启闪光(); return; }
            if (点单开关)
            {
                点单开关关闭();
                动画.SetInteger("状态", 下标+1);
                return;
            }
        }
        if (点击 == 投币框)
        {
            动画.SetInteger("状态", 投币动画);
            CancelInvoke(nameof(关闭闪光));
            关闭闪光();
            return;
        }
        if (点击 == 取货框) { 动画.SetInteger("状态", 取货动画); return; }
    }
    
    public void 投币框开启() { 投币框.enabled = true; }
    public void 投币框关闭() { 投币框.enabled = false; }
    public void 点单开关开启() { 点单开关 = true; }
    public void 点单开关关闭() { 点单开关 = false; }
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
    private void 关闭闪光()
    {
        if (闪光总控 == null) return;
        闪光总控.SetActive(false);
    }
    private bool 尝试退款()
    {
        if (当前交易阶段 != 交易阶段.已付待选) return false;
        else
        {
            当前交易阶段 = 交易阶段.待投币;
            退款();
            return true;
        }
    }
    private void 退款()
    {
        投币框开启();
        点单开关关闭();
        回归常态();
    }
}
