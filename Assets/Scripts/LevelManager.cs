using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public enum LevelState{
        Normal,
        Lost
}

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;

    [System.Serializable]
    public struct PropertyOverride{
        [System.Serializable]
        public class SetPropertyEvent : UnityEvent<float> { }
        public float startValue;
        public float endValue;

        public AnimationCurve propertyCurve;

        public SetPropertyEvent setEvent;
    }
    public float levelLength;
    public int nextSceneIndex;

    public LevelState curState;

    public PropertyOverride[] overrides;

    public Fade lossScreen;

    public float playerDistance { get => Ship.instance.transform.position.z; }
    public float playerProgress { get => playerDistance / levelLength; }

    private void Awake() {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        foreach (PropertyOverride propertyOverride in overrides)
        {
            propertyOverride.setEvent.Invoke(Mathf.Lerp(propertyOverride.startValue, propertyOverride.endValue, propertyOverride.propertyCurve.Evaluate(playerProgress)));
        }
        //process PropertyOverrides
        if(playerProgress >= 1){
            LoadNextScene();
        }

        lossScreen.gameObject.SetActive(lossScreen.fade != 0 || lossScreen.fadeDir != 0);
    }

    public void LoadNextScene(){
        SceneTransition.instance.ChangeScene(nextSceneIndex);
    }

    public void RestartLevel() {
        //change the scene to the current scene, resetting it
        SceneTransition.instance.ChangeScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Lose(){
        //have the camera stop persuing the boat
        CameraController.instance.persueTarget = false;

        //set the player state to lost
        //this will disable input
        curState = LevelState.Lost;

        //fade in loss screen
        lossScreen.gameObject.SetActive(true);
        lossScreen.FadeIn();
    }
}
