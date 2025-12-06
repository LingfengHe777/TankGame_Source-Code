using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponObj : MonoBehaviour
{
    //用以实例化子弹
    public GameObject bullet;

    //子弹发射位置可能有多个 因此用数组装载位置
    public Transform[] shootPos;

    //记录发射子弹的炮管所对应的坦克对象 （谁发射 击中了谁） 用来确认坦克的受伤
    public TankBaseObj fatherObj;

    public void SetFather(TankBaseObj obj)
    {
        fatherObj = obj;
    }

    public void Fire()
    {
        for (int i = 0; i < shootPos.Length; i++)
        {
            //实例化子弹预设体
            GameObject obj = Instantiate(bullet, shootPos[i].position, shootPos[i].rotation);
            AudioSource audioSource = obj.GetComponent<AudioSource>();
            audioSource.volume = GameDataMgr.Instance.voiceData.audioValue;
            audioSource.mute = !GameDataMgr.Instance.voiceData.isOpenAudio;
            //控制子弹
            BulletObj bulletObj = obj.GetComponent<BulletObj>();
            bulletObj.SetFather(fatherObj);
        }
    }
}
