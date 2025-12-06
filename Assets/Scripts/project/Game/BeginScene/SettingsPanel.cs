using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingsPanel : BasePanel<SettingsPanel>
{
    //声明成员变量
    public CustomGUIToggle toggleMusic;
    public CustomGUIToggle toggleAudio;

    public CustomGUISlider sliderMusic;
    public CustomGUISlider sliderAudio;

    public CustomGUIButton btnClose;

    void Start()
    {
        //开始游戏时 隐藏设置面板
        HideMe();

        //处理 音乐开关 变化
        toggleMusic.changeValue += (value) => GameDataMgr.Instance.OpenOrCloseMusic(value);

        //处理 音效开关 变化
        toggleAudio.changeValue += (value) => GameDataMgr.Instance.OpenOrCloseAudio(value);

        //处理 音乐大小 变化
        sliderMusic.changeValue += (value) => GameDataMgr.Instance.ChangeMusicValue(value);

        //处理 音效大小 变化
        sliderAudio.changeValue += (value) => GameDataMgr.Instance.ChangeAudioValue(value);

        //处理 关闭按钮 变化
        btnClose.clickEvent += () =>
        {
            //隐藏设置面板
            HideMe();
            //用于设置面板存在复用 需要对不同情况进行判断场景
            if(SceneManager.GetActiveScene().name == "BeginScene")
            {
                //显示开始面板
                BeginPanel.Instance.ShowMe();
            }
            else if(SceneManager.GetActiveScene().name == "GameScene")
            {
                //显示游戏面板
                GamePanel.Instance.ShowMe();
            }
        };
    }

    //根据数据 更新面板
    public void UpdatePanelInfo()
    {
        //得到更新后的数据
        VoiceData data = GameDataMgr.Instance.voiceData;

        //设置面板内容
        toggleMusic.isSel = data.isOpenMusic;
        toggleAudio.isSel = data.isOpenAudio;
        sliderMusic.nowValue = data.musicValue;
        sliderAudio.nowValue = data.audioValue;
    }

    //显示更新后的数据
    public override void ShowMe()
    {
        base.ShowMe();
        UpdatePanelInfo();
    }

    //重写隐藏函数 关闭面板时取消时间暂停
    public override void HideMe()
    {
        base.HideMe();
        Time.timeScale = 1;
    }
}
