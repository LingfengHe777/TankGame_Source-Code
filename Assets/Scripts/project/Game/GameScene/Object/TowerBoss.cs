using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TowerBoss : TankBaseObj
{
    public Texture maxHPBK;
    public Texture nowHPBK;
    private Rect maxHPRect;
    private Rect nowHPRect;

    public Transform[] explosionPos;
    public GameObject explosion;
    public float OffsetTime = 3;

    void Update()
    {
        OffsetTime -= Time.deltaTime;
        if (OffsetTime <= 0 && explosion != null)
        {
            Fire();
            OffsetTime = 3;
        }        
    }

    public override void Fire()
    {
        for (int i = 0; i < explosionPos.Length; i++)
        {
            GameObject obj = Instantiate(explosion, explosionPos[i].position, explosionPos[i].rotation);
            AudioSource audioSource = obj.GetComponent<AudioSource>();
            audioSource.volume = GameDataMgr.Instance.voiceData.audioValue;
            audioSource.mute = !GameDataMgr.Instance.voiceData.isOpenAudio;
            ExplosionObj explosionObj = obj.GetComponent<ExplosionObj>();
            explosionObj.SetFather(this);
        }
    }

    public override void Dead()
    {
        base.Dead();
        GamePanel.Instance.AddScore(100);

        Time.timeScale = 0;
        WinPanel.Instance.ShowMe();
    }

    private void OnGUI()
    {
        if (nowHP < maxHP)
        {
            Vector3 screenPos = Camera.main.WorldToScreenPoint(this.transform.position);
            screenPos.y = Screen.height - screenPos.y;
            maxHPRect.x = screenPos.x - 100;
            maxHPRect.y = screenPos.y - 200;
            maxHPRect.width = 200;
            maxHPRect.height = 20;

            nowHPRect.x = screenPos.x - 100;
            nowHPRect.y = screenPos.y - 200;
            nowHPRect.width = (float)nowHP / maxHP * 200f;
            nowHPRect.height = 20;
            GUI.DrawTexture(maxHPRect, maxHPBK);
            GUI.DrawTexture(nowHPRect, nowHPBK);
        }
    }
}
