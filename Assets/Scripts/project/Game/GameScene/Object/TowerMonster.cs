using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerMonster : TankBaseObj
{
    public float fireOffsetTime = 1;
    public float nowTime = 0;
    public Transform[] shootPos;
    public GameObject bullet;

    void Update()
    {
        nowTime += Time.deltaTime;
        if (nowTime >= fireOffsetTime)
        {
            Fire();
            nowTime = 0;
        }
    }

    public override void Fire()
    {
        for (int i = 0; i < shootPos.Length; i++)
        {
            GameObject obj = Instantiate(bullet, shootPos[i].position, shootPos[i].rotation);

            AudioSource audioSource = obj.GetComponent<AudioSource>();
            audioSource.volume = GameDataMgr.Instance.voiceData.audioValue;
            audioSource.mute = !GameDataMgr.Instance.voiceData.isOpenAudio;

            BulletObj bulletObj = obj.GetComponent<BulletObj>();
            bulletObj.SetFather(this);
        }
    }

    public override void Wound(TankBaseObj other)
    {
        
    }
}
