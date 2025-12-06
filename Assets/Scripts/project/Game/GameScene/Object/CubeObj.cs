using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CubeObj : MonoBehaviour
{
    public GameObject effObj;
    public GameObject[] rewardObj;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bullet"))
        {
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


            int random = Random.Range(0, 100);
            if(random < 50)
            {
                random = Random.Range(0, rewardObj.Length);
                Vector3 pos = this.transform.position;
                pos.y = rewardObj[random].transform.position.y;
                Instantiate(rewardObj[random].gameObject, pos, this.transform.rotation);
            }

            GamePanel.Instance.AddScore(5);
            Destroy(this.gameObject);
        }
    }
}
