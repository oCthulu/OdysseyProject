using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    public static SceneTransition instance;
    public enum State{
        Standby,
        FadeOut,
        Loading,
        FadeIn,
        Finished
    }
    public Fade transition;

    [HideInInspector]
    public int nextSceneIndex;

    [HideInInspector]
    public State state;

    [HideInInspector]
    public bool destroyOnStandby;

    AsyncOperation sceneLoad;



    private void Awake() {
        if(instance != null){
            instance.destroyOnStandby = true;
        }

        instance = this;
    }

    void Start()
    {
        transform.SetParent(null, false);
    }

    // void Update()
    // {
    //     if(state == State.Standby) return;

    //     AnimatorTransitionInfo info = transition.GetAnimatorTransitionInfo(0)

    //     if(state == State.FadeOut){
    //         if(.IsUserName("FadeIn")){
    //             state = State.Loading;
    //             sceneLoad = SceneManager.LoadSceneAsync(nextSceneIndex);
    //         }
    //     }
    //     else if(state == State.Loading){
    //         if(transition.GetAnimatorTransitionInfo(0).IsUserName("Exit")){
    //             state = State.FadeIn;
    //             transition.SetTrigger("FadeIn");
    //         }
    //     }
    //     else if(state == State.FadeIn){
    //         if(transition.GetAnimatorTransitionInfo(0).IsUserName("Exit")){
    //             state = State.FadeIn;
    //             transition.SetTrigger("FadeIn");
    //         }
    //     }
    // }

    public void ChangeScene(int sceneIndex){
        if(state != State.Standby) return;
        DontDestroyOnLoad(gameObject);
        nextSceneIndex = sceneIndex;
        transition.FadeIn();
        state = State.FadeOut;
    }

    private void Update() {
        switch(state){
            case State.Standby:
                if(destroyOnStandby) Destroy(gameObject);
                break;
            case State.FadeOut:
                if(transition.fade == 1){
                    state = State.Loading;
                    sceneLoad = SceneManager.LoadSceneAsync(nextSceneIndex);
                }
                break;
            case State.Loading:
                if(sceneLoad.isDone){
                    state = State.FadeIn;
                    transition.FadeOut();
                }
                break;
            case State.FadeIn:
                if(transition.fade == 0){
                    state = State.Finished;
                }
                break;
            case State.Finished:
                state = State.Standby;
                break;
        }
    }
}
