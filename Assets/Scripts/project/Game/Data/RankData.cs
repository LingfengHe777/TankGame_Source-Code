using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 排行榜数据类 用于存储排行榜单行数据
/// </summary>
public class RankData
{
    //成员变量
    public string name;
    public int score;
    public float time;

    //无参构造
    public RankData()
    {

    }

    //有参构造
    public RankData(string name, int score, float time)
    {
        this.name = name;
        this.score = score;
        this.time = time;
    }
}

/// <summary>
/// 排行榜列表 用于存储整个排行榜信息
/// </summary>
public class RankList
{
    public List<RankData> list;
}