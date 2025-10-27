using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LockFovHorizontal : MonoBehaviour
{
    public Camera cam;
    public float fov;

    // Update is called once per frame
    void Update()
    {
        //stolen from https://forum.unity.com/threads/how-to-calculate-horizontal-field-of-view.16114/ 
        cam.fieldOfView = 2 * Mathf.Atan(Mathf.Tan(fov * Mathf.Deg2Rad * 0.5f) / cam.aspect) * Mathf.Rad2Deg;
    }
}
