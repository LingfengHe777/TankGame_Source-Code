using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinPanel : BasePanel<WinPanel>
{
    public CustomGUIInput input;
    public CustomGUIButton btnOK;

    void Start()
    {
        btnOK.clickEvent += () =>
        {
            Time.timeScale = 1;

            GameDataMgr.Instance.AddRankInfo(input.content.text, GamePanel.Instance.nowScore, GamePanel.Instance.nowTime);
            SceneManager.LoadScene("BeginScene");
        };
        HideMe();
    }

}
