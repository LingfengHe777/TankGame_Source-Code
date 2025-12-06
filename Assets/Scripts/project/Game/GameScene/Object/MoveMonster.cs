using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveMonster : TankBaseObj
{
    public Transform target;
    public Transform[] targetPos;
    public float targetDis = 0.05f;
    public Transform lookAtTarget;
    public float fireDis = 10;
    public float fireOffsetTime = 1;
    public float nowTime = 0;
    public Transform[] shootPos;
    public GameObject bullet;
    public Texture maxHPBK;
    public Texture nowHPBK;
    private Rect maxHPRect;
    private Rect nowHPRect;
    private float showTime = 0;
    void Start()
    {
        RandomTarget();
    }


    void Update()
    {
        this.transform.LookAt(target);
        this.transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
        if (Vector3.Distance(this.transform.position, target.position) <= targetDis)
        {
            RandomTarget();
        }


        if (lookAtTarget != null)
        {
            tankHead.LookAt(lookAtTarget);

            if (Vector3.Distance(lookAtTarget.position, this.transform.position) <= fireDis)
            {
                nowTime += Time.deltaTime;
                if (nowTime >= fireOffsetTime)
                {
                    Fire();
                    nowTime = 0;
                }
            }
        }       
    }

    private void RandomTarget()
    {
        if (targetPos.Length == 0)
        {
            return;
        }
        target = targetPos[Random.Range(0, targetPos.Length)];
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

    public override void Dead()
    {
        base.Dead();
        GamePanel.Instance.AddScore(10);
    }

    private void OnGUI()
    {
        if (showTime > 0)
        {
            showTime -= Time.deltaTime;

            Vector3 screenPos = Camera.main.WorldToScreenPoint(this.transform.position);
            screenPos.y = Screen.height - screenPos.y;
            maxHPRect.x = screenPos.x - 50;
            maxHPRect.y = screenPos.y - 70;
            maxHPRect.width = 100;
            maxHPRect.height = 15;

            nowHPRect.x = screenPos.x - 50;
            nowHPRect.y = screenPos.y - 70;
            nowHPRect.width = (float)nowHP / maxHP * 100f;
            nowHPRect.height = 15;
            GUI.DrawTexture(maxHPRect, maxHPBK);
            GUI.DrawTexture(nowHPRect, nowHPBK);
        }       
    }

    public override void Wound(TankBaseObj other)
    {
        base.Wound(other);
        showTime = 5;
    }
}
