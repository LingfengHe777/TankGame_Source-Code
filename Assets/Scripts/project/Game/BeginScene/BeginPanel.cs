using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BeginPanel : BasePanel<BeginPanel>
{
    //声明成员变量 挂载面板按钮
    public CustomGUIButton btnBegin;
    public CustomGUIButton btnSettings;
    public CustomGUIButton btnExit;
    public CustomGUIButton btnRank;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Confined;

        //监听一次按钮点击过后要做什么

        //开始游戏 按钮
        btnBegin.clickEvent += () =>
        {
            //切换场景
            SceneManager.LoadScene("GameScene");
        };

        //游戏设置 按钮
        btnSettings.clickEvent += () =>
        {
            //打开设置面板
            SettingsPanel.Instance.ShowMe();
            HideMe();
        };

        //退出游戏 按钮
        btnExit.clickEvent += () =>
        {
            //退出游戏
            Application.Quit();
        };

        //排行榜 按钮
        btnRank.clickEvent += () =>
        {
            //打开排行榜面板
            RankPanel.Instance.ShowMe();
            HideMe();
        };
    }
}
