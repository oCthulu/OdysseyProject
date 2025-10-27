using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    public Fade steeringMessage;
    public float steeringThreshold;
    public Slider steeringDisplay;
    public Fade boostMessage;
    public float boostThreshold;
    public Slider boostDisplay;
    public Fade avoidanceMessage;
    public GameObject avoidanceObsticle;
    public Vector3 avoidanceObsticleOffset;
    public float avoidanceObsticleDistanceThreshold;

    //public Vector3 obsticleSpawnerOffset;
    //public ObjectSpawner obsticleSpawner;
    //public LevelManager levelManager;
    //public float levelLength;

    int state = 0;

    float steerAmount = 0;
    float boostAmount = 0;

    GameObject obsticle;

    // Start is called before the first frame update
    void Start()
    {
        steeringMessage.FadeIn();
    }

    // Update is called once per frame
    void Update()
    {
        if(state == 0){
            //game prompts user on how to steer
            steerAmount += Mathf.Abs(Input.GetAxisRaw("Horizontal")) * Time.deltaTime;
            steeringDisplay.value = steerAmount / steeringThreshold;
            //check if user has steered enough or pressed space, and if so, increment the state
            if(steerAmount > steeringThreshold || Input.GetButtonDown("Jump")){
                state = 1;
                steeringMessage.FadeOut();
                boostMessage.FadeIn();
            }
        }
        else if(state == 1){
            //game prompts user on how to boost
            boostAmount += Mathf.Max(0, Input.GetAxis("Vertical")) * Time.deltaTime;
            boostDisplay.value = boostAmount / boostThreshold;
            //check if user has boosted or pressed space, and if so, increment the state
            if(boostAmount > boostThreshold || Input.GetButtonDown("Jump")){
                state = 2;
                boostMessage.FadeOut();
                avoidanceMessage.FadeIn();

                //spawn obsticle
                obsticle = Instantiate(avoidanceObsticle, Ship.instance.transform.position + avoidanceObsticleOffset, Quaternion.identity);
                //obsticleSpawner.transform.position = Ship.instance.transform.position + obsticleSpawnerOffset;
                //obsticleSpawner.Generate();
                //levelManager.levelLength = Ship.instance.transform.position.z + levelLength;
            }
        }
         else if(state == 2){
            //game prompts user to avoid obsticles
            //check if user has steered far enough away from the obsticle, and if so, increment the state
            if(Vector3.Distance(Ship.instance.transform.position, obsticle.transform.position) > avoidanceObsticleDistanceThreshold){
                state = 3;
                avoidanceMessage.FadeOut();
                SceneTransition.instance.ChangeScene(1);
            }
        }
    }
}
