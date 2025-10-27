using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ProcedualNoise;

public class OceanManager : MonoBehaviour
{
    public static OceanManager instance;

    public float density;
    public float densityFloor;
    public float floorDensityIncreace;
    public float noiseFrequeancy;
    public float noiseAmplitude;
    public Vector2 noiseScrollSpeed;

    public Vector2 noiseOffset { get => Time.time * noiseScrollSpeed; }

    void Awake()
    {
        instance = this;
    }

    public float GetWaterDensity(Vector3 point){
        if(point.y < densityFloor){
            return (densityFloor - point.y) * floorDensityIncreace + density;
        }

        return point.y < GetHeight(point)? density : 0;
    }

    public float GetHeight(Vector3 point){
        return Mathf.PerlinNoise((point.x * noiseFrequeancy) + noiseOffset.y, (point.z * noiseFrequeancy) + noiseOffset.x) * noiseAmplitude;
    }
}
