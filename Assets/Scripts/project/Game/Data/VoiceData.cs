using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 音频数据类 用于存储音乐设置相关信息
/// </summary>
public class VoiceData
{
    //是否开启音乐
    public bool isOpenMusic;

    //是否开启音效
    public bool isOpenAudio;

    //音乐大小
    public float musicValue;

    //音效大小
    public float audioValue;

    //判读是否为第一次读取数据
    public bool notFirst;
}
