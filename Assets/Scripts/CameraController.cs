using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public static CameraController instance;

    [Range(0, 1)]
    public float smoothing;
    public Transform targetTransform;
    public Vector3 offset;

    public bool followPlayerX = true;
    public bool followPlayerY = true;
    public bool followPlayerZ = true;

    public bool lookAtPlayerX = true;
    public bool lookAtPlayerY = true;
    public bool lookAtPlayerZ = true;

    [HideInInspector]
    public bool persueTarget = true;

    Vector3 target;

    private void Awake() {
        instance = this;
    }

    void FixedUpdate()
    {
        if(persueTarget) target = targetTransform.position;
        Vector3 moveToTarget = target;

        if(!followPlayerX) moveToTarget.x = 0;
        if(!followPlayerY) moveToTarget.y = 0;
        if(!followPlayerZ) moveToTarget.z = 0;

        moveToTarget += offset;

        Vector3 off = transform.position - moveToTarget;

        off *= Mathf.Pow(smoothing, Time.deltaTime);

        transform.position = moveToTarget + off;

        Vector3 lookAtTarget = target;

        if(!lookAtPlayerX) lookAtTarget.x = 0;
        if(!lookAtPlayerY) lookAtTarget.y = 0;
        if(!lookAtPlayerZ) lookAtTarget.z = 0;

        transform.LookAt(lookAtTarget);
    }
}
