using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ProcedualNoise{
    [System.Serializable]
    public class PerlinNoise : Noise
    {
        public PerlinNoise(float frequeancy, float amplitude) : base(frequeancy, amplitude){}
        public override float SampleMain(float x, float y, float z)
        {
            float Interpolate(float a, float b, float t){
                float t0 = (-2 * (t * t * t)) + (3 * (t * t));

                return Mathf.Lerp(a, b, t0);
            }

            int x0 = Mathf.FloorToInt(x);
            int y0 = Mathf.FloorToInt(y);
            int z0 = Mathf.FloorToInt(z);

            int x1 = x0 + 1;
            int y1 = y0 + 1;
            int z1 = z0 + 1;

            float tx = x - x0;
            float ty = y - y0;
            float tz = z - z0;

            Vector3 p = new Vector3(x, y, z);

            float v    = Vector3.Dot(GetRandom(x0, y0, z0), p - new Vector3(x0, y0, z0));
            float vz   = Vector3.Dot(GetRandom(x0, y0, z1), p - new Vector3(x0, y0, z1));
            float vy   = Vector3.Dot(GetRandom(x0, y1, z0), p - new Vector3(x0, y1, z0));
            float vyz  = Vector3.Dot(GetRandom(x0, y1, z1), p - new Vector3(x0, y1, z1));
            float vx   = Vector3.Dot(GetRandom(x1, y0, z0), p - new Vector3(x1, y0, z0));
            float vxz  = Vector3.Dot(GetRandom(x1, y0, z1), p - new Vector3(x1, y0, z1));
            float vxy  = Vector3.Dot(GetRandom(x1, y1, z0), p - new Vector3(x1, y1, z0));
            float vxyz = Vector3.Dot(GetRandom(x1, y1, z1), p - new Vector3(x1, y1, z1));

            float v2   = Interpolate(v, vx, tx);
            float v2y  = Interpolate(vy, vxy, tx);
            float v2z  = Interpolate(vz, vxz, tx);
            float v2yz = Interpolate(vyz, vxyz, tx);

            float v3  = Interpolate(v2, v2y, ty);
            float v3z = Interpolate(v2z, v2yz, ty);

            float v4 = Interpolate(v3, v3z, tz);

            return (v4);
        }

        Vector3 GetRandom(int x, int y, int z){
            //I know this is not the best random number generator but it works
            Random.InitState(x);
            int s1 = Random.Range(int.MinValue, int.MaxValue);

            Random.InitState(s1 ^ y);
            int s2 = Random.Range(int.MinValue, int.MaxValue);

            Random.InitState(s2 ^ z);
            int s3 = Random.Range(int.MinValue, int.MaxValue);

            Random.InitState(s3);
            return Random.onUnitSphere;
        }
    }
}