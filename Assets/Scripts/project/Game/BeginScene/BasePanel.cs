using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasePanel<T> : MonoBehaviour where T : class
{
    //静态成员
    private static T instance;
    public static T Instance => instance;

    private void Awake()
    {
        instance = this as T;
    }

    /// <summary>
    /// 显示面板
    /// </summary>
    public virtual void ShowMe()
    {
        this.gameObject.SetActive(true);
    }

    /// <summary>
    /// 隐藏面板
    /// </summary>
    public virtual void HideMe()
    {
        this.gameObject.SetActive(false);
    }
}
