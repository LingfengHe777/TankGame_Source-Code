using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 游戏数据管理类 单例模式
/// </summary>
public class GameDataMgr
{
    //单例模式
    private static readonly GameDataMgr instance = new();
    public static GameDataMgr Instance => instance;

    //音频数据对象
    public VoiceData voiceData;

    //排行榜数据对象
    public RankList rankList;

    //构造函数，只要外部调用GameDataMgr，便执行该函数进行数据读取
    private GameDataMgr()
    {
        //读取音频数据
        voiceData = PlayerPrefsDataMgr.Instance.LoadData(typeof(VoiceData), "Music") as VoiceData;

        //判断是否为首次读取音频 （原因：若为首次读取，则无数据，unity默认音频开关为false、音频大小为0）
        if( !voiceData.notFirst)
        {
            //首次读取数据 进行数据初始化
            voiceData.notFirst = true;
            voiceData.isOpenMusic = true;
            voiceData.isOpenAudio = true;
            voiceData.musicValue = 0.5f;
            voiceData.audioValue = 0.5f;
            //存储初始化的数据
            PlayerPrefsDataMgr.Instance.SaveData(voiceData, "Music");
        }

        //读取排行榜数据
        rankList = PlayerPrefsDataMgr.Instance.LoadData(typeof(RankList), "Rank") as RankList;
    }

    //音乐开关 数据存储API
    public void OpenOrCloseMusic(bool isOpen)
    {
        voiceData.isOpenMusic = isOpen;

        //控制场景上的背景音乐开关
        BKVoice.Instance.ChangeOpen(isOpen);

        //存储改变后的数据
        PlayerPrefsDataMgr.Instance.SaveData(voiceData, "Music");
    }

    //音效开关 数据存储API
    public void OpenOrCloseAudio(bool isOpen)
    {
        voiceData.isOpenAudio = isOpen;

        //控制场景上的背景音效开关


        //存储改变后的数据
        PlayerPrefsDataMgr.Instance.SaveData(voiceData, "Music");
    }

    //音乐大小 数据存储API
    public void ChangeMusicValue(float value)
    {
        voiceData.musicValue = value;

        //控制场景上的背景音乐大小
        BKVoice.Instance.ChangeValue(value);

        //存储改变后的数据
        PlayerPrefsDataMgr.Instance.SaveData(voiceData, "Music");
    }

    //音效大小 数据存储API
    public void ChangeAudioValue(float value)
    {
        voiceData.audioValue = value;

        //控制场景上的音效大小



        //存储改变后的数据
        PlayerPrefsDataMgr.Instance.SaveData(voiceData, "Music");
    }

    //排行榜中 添加数据API
    public void AddRankInfo(string name, int score, float time)
    {
        //添加
        rankList.list.Add(new RankData(name, score, time));
        //排序
        rankList.list.Sort((a, b) => a.time < b.time ? -1 : 1);
        //排行榜位置有限 只保留七条数据
        for (int i = rankList.list.Count - 1; i >= 7; i--)
        {
            rankList.list.RemoveAt(i);
        }
        //存储
        PlayerPrefsDataMgr.Instance.SaveData(rankList, "Rank");
    }
}
