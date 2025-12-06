using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletObj : MonoBehaviour
{
    //子弹速度
    public float moveSpeed = 100;

    //谁发射的子弹
    public TankBaseObj fatherObj;

    //子弹销毁时的特效
    public GameObject effObj;

    public void SetFather(TankBaseObj obj)
    {
        fatherObj = obj;
    }

    void Update()
    {
        this.transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Cube") || 
            other.CompareTag("Player") && fatherObj.CompareTag("Monster") || 
            other.CompareTag("Monster") && fatherObj.CompareTag("Player"))
        {
            TankBaseObj obj = other.GetComponent<TankBaseObj>();
            if (obj != null)
            {
                obj.Wound(fatherObj);
            }

            if (effObj != null)
            {
                GameObject eff = Instantiate(effObj, this.transform.position, this.transform.rotation);
                AudioSource audioSource = eff.GetComponent<AudioSource>();
                if (audioSource != null)
                {
                    audioSource.volume = GameDataMgr.Instance.voiceData.audioValue;
                    audioSource.mute = !GameDataMgr.Instance.voiceData.isOpenAudio;
                }

            }
            Destroy(this.gameObject);
        }
    }
}
