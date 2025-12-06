using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 坦克基类
/// </summary>
public abstract class TankBaseObj : MonoBehaviour
{
    //攻击力
    public int atk;
    //防御力
    public int def;
    //最大生命值
    public int maxHP;
    //当前生命值
    public int nowHP;
    //移动速度
    public int moveSpeed = 10;
    //坦克旋转速度
    public float bodyRotationSpeed = 100;
    //炮台旋转速度
    public float headRotationSpeed = 100;

    //死亡特效 关联预设体
    public GameObject deadEff;

    //坦克炮台
    public Transform tankHead;

    /// <summary>
    /// 开火API
    /// </summary>
    public abstract void Fire();

    /// <summary>
    /// 受伤API
    /// 被别人（other）攻击 造成受伤
    /// </summary>
    /// <param name="other"></param>
    public virtual void Wound(TankBaseObj other)
    {
        //伤害值 = 别人的攻击力 - 自身的防御力
        int dmg = other.atk - this.def;
        //伤害值不足 则免疫攻击
        if (dmg <= 0)
        {
            return;
        }
        //扣血
        this.nowHP -= dmg;
        //血量不足 则死亡
        if (this.nowHP <= 0)
        {
            this.nowHP = 0;
            this.Dead();
        }        
    }

    /// <summary>
    /// 死亡API
    /// </summary>
    public virtual void Dead()
    {
        //死亡：移除坦克
        Destroy(this.gameObject);
        //移除后 创建死亡特效：预设体实例化
        if (deadEff != null)
        {
            //实例化创建对象
            GameObject effObj = Instantiate(deadEff, this.transform.position, this.transform.rotation);
            //设置死亡特效中音乐特效的大小（设置面板控制）
            AudioSource audioSource = deadEff.GetComponent<AudioSource>();
            if (audioSource != null)
            {
                //音效大小
                audioSource.volume = GameDataMgr.Instance.voiceData.audioValue;
                //音效开关
                audioSource.mute = !GameDataMgr.Instance.voiceData.isOpenAudio;
            }
            
        }
    }
}
