using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Fade : MonoBehaviour
{
    public float fadeSpeed;
    public bool fadeChildren;

    public bool startHidden;

    public Dictionary<Graphic, float> defualtAlpha = new Dictionary<Graphic, float>();

    private void Awake() {
        Graphic[] graphics = GetComponentsInChildren<Graphic>();
        foreach(Graphic graphic in graphics){
            defualtAlpha.Add(graphic, graphic.color.a);
        }

        if(startHidden)
            fade = 0;
        else
            fade = 1;
    }

    //[HideInInspector]
    public float fade;

    //[HideInInspector]
    public float fadeDir;

    public void FadeIn(){
        fadeDir = 1;
    }

    public void FadeOut(){
        fadeDir = -1;
    }

    private void Update() {
        fade += fadeDir * fadeSpeed * Time.deltaTime;

        if(fade > 1){
            fade = 1;
            fadeDir = 0;
        }
        if(fade < 0){
            fade = 0;
            fadeDir = 0;
        }
        
        Graphic[] graphics = GetComponentsInChildren<Graphic>();
        foreach (Graphic graphic in graphics)
        {
            Color color = graphic.color;
            color.a = fade * GetDefualtAlpha(graphic);
            graphic.color = color;
        }
    }

    float GetDefualtAlpha(Graphic graphic){
        bool hasDefualt = defualtAlpha.TryGetValue(graphic, out float defaultVal);

        if(!hasDefualt){
            defualtAlpha.Add(graphic, graphic.color.a);
            return graphic.color.a;
        }
        return defaultVal;
    }
}
