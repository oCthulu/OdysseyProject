using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//core PID class
[System.Serializable]
public abstract class PidCore<T>
{
    public float kp;
    public float ki;
    public float kd;
    
    public float min = -Mathf.Infinity;
    public float max = Mathf.Infinity;

    [HideInInspector]
    public T target;
    [HideInInspector]
    public T value;

    float totalError;
    float prevError;

    public T Update(T current, float dt)
    {
        float error = GetError(current);
        totalError += error * dt;
        float derivative = (prevError - error)/dt;

        float p = error * kp;
        float i = totalError * ki;
        float d = -derivative * kd;

        prevError = error;

        SetValue(Mathf.Clamp(p + i + d, min, max));
        return value;
    }

    public abstract float GetError(T current);
    public abstract void SetValue(float f);
}

//standard PID
[System.Serializable]
public class Pid : PidCore<float>{
    public override float GetError(float current)
    {
        return current - target;
    }

    public override void SetValue(float f)
    {
        value = f;
    }
}

//pid but can handle circular sytems (such as rotation)
//i.e. if the target is 340 degrees, and the current is 10 degrees, the pid will decreace the value so it loops instead of increacing to 340
[System.Serializable]
public class CircularPid : PidCore<float>{
    public float circleMin;
    public float circleMax;

    float circleSize {get => circleMax - circleMin;}

    public override float GetError(float current)
    {
        //error value if the PID tried increace to the target
        float e1 = (circleMax - current) + (target - circleMin);
        e1 %= circleSize;

        //error valur id the PID tried to decreace to the target
        float e2 = (current - circleMin) + (circleMax - target);
        e2 %= circleSize;

        if(e1 < e2){
            return e1;
        }
        else{
            //e2 must be inverted as e2 will always be positive.
            return -e2;
        }
    }

    public override void SetValue(float f)
    {
        value = f;
    }
}