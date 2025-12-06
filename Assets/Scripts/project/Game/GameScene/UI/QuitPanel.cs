using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuitPanel : BasePanel<QuitPanel>
{
    public CustomGUIButton btnYes;
    public CustomGUIButton btnNo;

    void Start()
    {
        HideMe();

        //按钮 确认退出
        btnYes.clickEvent += () =>
        {
            SceneManager.LoadScene("BeginScene");
        };

        //按钮 不退出 回到游戏
        btnNo.clickEvent += () =>
        {
            GamePanel.Instance.ShowMe();
            HideMe();
        };
    }

    //重写隐藏函数 关闭面板时取消时间暂停
    public override void HideMe()
    {
        base.HideMe();
        Time.timeScale = 1;
    }
}
