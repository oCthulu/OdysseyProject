using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace ProcedualNoise
{
    [System.Serializable]
    public class InspectorNoise
    {
        public float frequeancy { get => noise.frequeancy; set => noise.frequeancy = value; }
        public float amplitude { get => noise.amplitude; set => noise.amplitude = value; }
        public int octaves { get => noise.octaves; set => noise.octaves = value; }
        public float lacunarity { get => noise.lacunarity; set => noise.lacunarity = value; }
        public float persistance { get => noise.persistance; set => noise.persistance = value; }

        //[SerializeReference]
        public FractalNoise noise = new FractalNoise(new PerlinNoise(1, 1), 1, 2, 0.5f);
        public float previewScale = 10;
    }

#if UNITY_EDITOR
    
    [CustomPropertyDrawer(typeof(InspectorNoise))]
    public class InspectorNoiseDrawer: PropertyDrawer {
        bool extended = false;
        bool previewExtended = false;
        
        Texture2D tex = new Texture2D(128, 128);

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return 18 + (extended? 18 * 6 : 0) + (previewExtended? 102 + (18 * 1) : 0);
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);
            var targetObject = property.serializedObject.targetObject;
            var targetObjectClassType = targetObject.GetType();
            var field = targetObjectClassType.GetField(property.propertyPath);
            if (field == null) return;
            
            InspectorNoise noise = (InspectorNoise)field.GetValue(targetObject);

            Rect pos = position;
            pos.height = 17;

            extended = EditorGUI.Foldout(pos, extended, label);
            pos.y += 18;

            EditorGUI.indentLevel++;

            if (extended)
            {
                EditorGUI.BeginChangeCheck();

                noise.frequeancy = EditorGUI.FloatField(pos, "Frequeancy", noise.frequeancy);
                pos.y += 18;

                noise.amplitude = EditorGUI.FloatField(pos, "Amplitude", noise.amplitude);
                pos.y += 18;

                noise.octaves = EditorGUI.IntSlider(pos, "Octaves", noise.octaves, 1, 16);
                pos.y += 18;

                noise.lacunarity = EditorGUI.FloatField(pos, "Lacunarity", noise.lacunarity);
                pos.y += 18;

                noise.persistance = EditorGUI.Slider(pos, "Persistance", noise.persistance, 0, 1);
                pos.y += 18;

                previewExtended = EditorGUI.Foldout(pos, previewExtended, "Preview");
                pos.y += 18;

                if(previewExtended){
                    Rect previewPos = pos;

                    EditorGUI.indentLevel++;
                    pos.y += 102;

                    noise.previewScale = EditorGUI.FloatField(pos, "Preview Scale", noise.previewScale);
                    bool changed = EditorGUI.EndChangeCheck();

                    if (changed)
                    {
                        Color[] colors = new Color[128 * 128];
                        for (int x = 0; x < 128; x++)
                        {
                            for (int y = 0; y < 128; y++)
                            {
                                float tx = (x / 128.0f) * noise.previewScale;
                                float ty = (y / 128.0f) * noise.previewScale;

                                float value = (noise.noise.Sample(tx, ty) + noise.amplitude) / (2 * noise.amplitude);

                                colors[(y * 128) + x] = new Color(value, value, value, 1);
                            }
                        }
                        tex.SetPixels(colors);
                        tex.Apply();
                    }

                    EditorGUI.DrawTextureTransparent(new Rect(previewPos.center.x - 50, previewPos.y, 100, 100), tex);

                    EditorGUI.indentLevel--;
                }
                else{
                    EditorGUI.EndChangeCheck();
                }
            }
            
            EditorGUI.indentLevel--;
            EditorGUI.EndProperty();
        }
    }

#endif

}