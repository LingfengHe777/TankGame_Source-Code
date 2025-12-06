using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum E_PropType
{
    Atk,
    Def,
    NowHP,
    MoveSpeed,
    Stun
}

public class PropReward : MonoBehaviour
{
    public E_PropType type = E_PropType.Atk;

    public GameObject effObj;


    public int atkBuff = 5;
    public int defBuff = 3;
    public int HPBuff = 20;
    public int speedBuff = 50;
    public int stunSpeed =2;
    public float stunDuration = 5f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerObj playerObj = other.GetComponent<PlayerObj>();
            switch (type)
            {
                case E_PropType.Atk:
                    playerObj.atk += atkBuff;
                    break;
                case E_PropType.Def:
                    playerObj.def += defBuff;
                    break;
                case E_PropType.NowHP:
                    playerObj.nowHP += HPBuff;
                    if (playerObj.nowHP > 100)
                    {
                        playerObj.nowHP = 100;
                    }
                    GamePanel.Instance.UpdateHP(playerObj.maxHP, playerObj.nowHP);
                    break;
                case E_PropType.MoveSpeed:
                    playerObj.moveSpeed += speedBuff;
                    break;
                case E_PropType.Stun:
                    playerObj.StartCoroutine(TemporaryStun(playerObj));
                    break;
            }
            GameObject eff = Instantiate(effObj, this.transform.position, this.transform.rotation);
            AudioSource audioSource = eff.GetComponent<AudioSource>();
            audioSource.volume = GameDataMgr.Instance.voiceData.audioValue;
            audioSource.mute = !GameDataMgr.Instance.voiceData.isOpenAudio;

            Destroy(this.gameObject);
        }
    }
    private IEnumerator TemporaryStun(PlayerObj playerObj)
    {
        int originalSpeed = playerObj.moveSpeed;
        playerObj.moveSpeed = stunSpeed;

        yield return new WaitForSeconds(stunDuration);

        playerObj.moveSpeed = originalSpeed;
    }
}
