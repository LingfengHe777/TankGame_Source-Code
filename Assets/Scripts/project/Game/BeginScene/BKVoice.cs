using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BKVoice : MonoBehaviour
{
    private static BKVoice instance;

    public static BKVoice Instance => instance;

    private AudioSource audioSource;

    void Awake()
    {
        instance = this;
        //得到自身依附的脚本上 挂载的 音频源
        audioSource = this.GetComponent<AudioSource>();

        //初始化时 使用上一次存储过的音频设置数据
        ChangeValue(GameDataMgr.Instance.voiceData.musicValue);
        ChangeOpen(GameDataMgr.Instance.voiceData.isOpenMusic);

    }

    public void ChangeValue(float value)
    {
        audioSource.volume = value;
    }

    public void ChangeOpen(bool isOpen)
    {
        audioSource.mute = !isOpen;
    }
}
