using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boulder : MonoBehaviour
{
    public GameObject splash;
    public float splashTime;

    bool isUnderwater {get => transform.position.y < 0;}
    bool isUnderwaterPrev;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(!isUnderwaterPrev && isUnderwater){
            Instantiate(splash, transform.position, Quaternion.identity);
        }

        isUnderwaterPrev = isUnderwater;
    }
}
