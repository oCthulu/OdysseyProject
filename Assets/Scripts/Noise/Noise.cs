using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

// #if UNITY_EDITOR
// using UnityEditor;
// #endif

namespace ProcedualNoise{
    [Serializable]
    public abstract class Noise
    {
        public float frequeancy;
        public float amplitude;

        public Noise(float frequeancy, float amplitude){
            this.frequeancy = frequeancy;
            this.amplitude = amplitude;
        }

        public abstract float SampleMain(float x, float y, float z);

        public virtual float Sample(float x, float y, float z){
            return SampleMain(x * frequeancy, y * frequeancy, z * frequeancy) * amplitude;
        }

        public virtual float Sample(float x, float y){
            return Sample(x, y, 0);
        }

        public virtual float Sample(float x){
            return Sample(x, 0, 0);
        }

        public virtual float Sample(Vector3 v){
            return Sample(v.x, v.y, v.z);
        }

        public virtual float Sample(Vector2 v){
            return Sample(v.x, v.y);
        }
    }
}

// #if UNITY_EDITOR

// [CustomPropertyDrawer(typeof(ProcedualNoise.Noise), true)]
// public class NoiseDrawer : PropertyDrawer{
//     public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
//     {
//         //EditorGUILayout.PropertyField(property);
//         EditorGUILayout.Popup(0, new[]{"test1", "test2"});
//     }
// }

// #endif