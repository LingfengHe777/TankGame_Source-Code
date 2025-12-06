using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapCamera : MonoBehaviour
{
    //摄像机始终看向的目标
    public Transform target;
    //摄像机高度 允许调节
    public float height = 10;
    //创建位置变量 用来赋值
    private Vector3 pos;
    void LateUpdate()
    {
        //实时控制摄像机位置
        if (target == null)
        {
            return;
        }
        pos.x = target.position.x;
        pos.y = height;
        pos.z = target.position.z;
        this.transform.position = pos;
    }
}
