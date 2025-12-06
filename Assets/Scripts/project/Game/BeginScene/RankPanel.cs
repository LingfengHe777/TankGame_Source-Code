using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RankPanel : BasePanel<RankPanel>
{
    //挂载 控件对象
    public CustomGUIButton btnClose;

    //把排行榜中的信息lable 存储为list形式
    private List<CustomGUILabel> lableName = new();
    private List<CustomGUILabel> lableScore = new();
    private List<CustomGUILabel> lableTime = new();

    void Start()
    {
        //往list中循环添加控件
        for (int i = 1; i <= 7; i++)
        {
            //注意：“ / ” 斜杠可以用来Find子对象的子对象
            lableName.Add(this.transform.Find("texBody/Name/lableName" + i).GetComponent<CustomGUILabel>());
            lableScore.Add(this.transform.Find("texBody/Score/lableScore" + i).GetComponent<CustomGUILabel>());
            lableTime.Add(this.transform.Find("texBody/Time/lableTime" + i).GetComponent<CustomGUILabel>());
        }

        //开始游戏 隐藏排行榜
        HideMe();

        btnClose.clickEvent += () =>
        {
            //关闭排行榜
            HideMe();
            //显示开始游戏面板
            BeginPanel.Instance.ShowMe();
        };

        GameDataMgr.Instance.AddRankInfo("Eureka11", 199, 185);
    }

    public override void ShowMe()
    {
        base.ShowMe();
        UpdatePanelInfo();
    }

    //处理排行榜 数据更新
    public void UpdatePanelInfo()
    {
        //获取GameDataMgr中的排行榜列表
        List<RankData> list = GameDataMgr.Instance.rankList.list;
        //根据获取的值 更新数据
        for (int i = 0; i < list.Count; i++)
        {
            //名字
            lableName[i].content.text = list[i].name;
            //分数
            lableScore[i].content.text = list[i].score.ToString();
            //时间 (秒 --> 时 分 秒
            int time = (int)list[i].time;
            lableTime[i].content.text = "";
            if (time / 3600 > 0)
            {
                lableTime[i].content.text += time / 3600 + "时";
            }
            if (time % 3600 / 60 > 0 || lableTime[i].content.text != "")
            {
                lableTime[i].content.text += time % 3600 / 60 + "分";
            }
            lableTime[i].content.text += time % 60 + "秒";
        }
    }
}
