using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoDestroy : MonoBehaviour
{

    public float delayTime = 2;
    // Start is called before the first frame update
    void Start()
    {
        Destroy(this.gameObject, delayTime);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
