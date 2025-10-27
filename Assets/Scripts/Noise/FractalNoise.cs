using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ProcedualNoise
{
    [System.Serializable]
    public class FractalNoise : Noise
    {
        public Noise baseNoise;
        public int octaves;
        public float lacunarity;
        public float persistance;

        public FractalNoise(Noise baseNoise, int octaves, float lacunarity, float persistance) : base(1,1){
            this.baseNoise = baseNoise;
            this.octaves = octaves;
            this.lacunarity = lacunarity;
            this.persistance = persistance;
        }

        public override float SampleMain(float x, float y, float z)
        {
            float value = 0;

            float f = frequeancy;
            float a = amplitude;

            for (int i = 0; i < octaves; i++){
                f *= lacunarity;
                a *= persistance;

                value += baseNoise.Sample(x * f, y * f, z * f) * a;
            }

            return value;
        }

        // void ResetRawMax(){
        //     rawMax = 0;
        //     float d = 1;

        //     for (int i = 0; i < octaves; i++){
        //         d *= Persistance;
        //         rawMax += d;
        //     }
        // }
    }
}