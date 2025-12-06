using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosionObj : MonoBehaviour
{
    public TankBaseObj fatherObj;


    public void SetFather(TankBaseObj obj)
    {
        fatherObj = obj;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && fatherObj.CompareTag("Monster"))
        {
            TankBaseObj obj = other.GetComponent<TankBaseObj>();
            if (obj != null)
            {
                obj.Wound(fatherObj);
            }
        }
    }
}
