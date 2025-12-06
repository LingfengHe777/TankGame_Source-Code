using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamePanel : BasePanel<GamePanel>
{
    //获取控件
    public CustomGUILabel labScore;
    public CustomGUILabel labTime;
    //public CustomGUITexture texMap;
    public CustomGUITexture texHP;
    public CustomGUIButton btnQuit;
    public CustomGUIButton btnSetting;

    //当前得分 外部可调用 面板不显示
    [HideInInspector]
    public int nowScore = 0;
    
    //当前时间 外部可调用 面板不显示
    [HideInInspector]
    public float nowTime = 0;
    private int time;

    //血条总长度
    public int HPWidth = 400;

    void Start()
    {
        //监听控件事件
        btnQuit.clickEvent += () =>
        {
            QuitPanel.Instance.ShowMe();
            HideMe();

            //暂停时间
            Time.timeScale = 0;
        };

        btnSetting.clickEvent += () =>
        {
            SettingsPanel.Instance.ShowMe();
            HideMe();

            //暂停时间
            Time.timeScale = 0;
        };
    }

    void Update()
    {
        //计时器
        nowTime += Time.deltaTime;

        //时间单位换算公式 （ 秒 --> 时分秒 ）
        time = (int)nowTime;
        labTime.content.text = "";
        if (time / 3600 > 0)
        {
            labTime.content.text += time / 3600 + " 时 ";
        }
        if (time % 3600 / 60 > 0 || labTime.content.text != "")
        {
            labTime.content.text += time % 3600 / 60 + " 分 ";
        }
        labTime.content.text += time % 60 + " 秒";
    }

    //加分方法 API
    public void AddScore(int score)
    {
        //累加
        nowScore += score;
        //更新界面显示
        labScore.content.text = nowScore.ToString();
    }

    public void UpdateHP(int maxHP, int HP)
    {
        texHP.guiPos.width = (float)HP / maxHP * HPWidth;
    }
}
