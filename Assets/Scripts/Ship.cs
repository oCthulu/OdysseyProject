using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ship : MonoBehaviour
{

    public static Ship instance;
    public Rigidbody body;
    public float speed;
    public float boostSpeed;
    public Transform rudder;
    public float rudderForce = 1;
    public CircularPid headingLock;
    public float headingMax;
    public float headingMin { get => 360-headingMax; }
    public float movementSubmersionThreshold;
    public BuoyancyObject buoyancyObject;

    float headingTarget;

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
        
    }

    private void OnCollisionEnter(Collision other) {
        if(other.gameObject.tag == "Obstacle"){
            LevelManager.instance.Lose();
        }
    }

    void FixedUpdate()
    {
        //only process inputs if the player hasn't lost, and is underwater
        if (LevelManager.instance.curState != LevelState.Lost && buoyancyObject.submergance > movementSubmersionThreshold)
        {
            float boost = Input.GetAxisRaw("Vertical") * boostSpeed;
            Vector3 f1 = transform.forward * (speed + boost);
            body.AddForce(f1);

            float turn = Input.GetAxisRaw("Horizontal");

            float heading = transform.rotation.eulerAngles.y;

            headingLock.target = headingTarget;
            headingLock.Update(heading, Time.deltaTime);

            if (heading > 180 && heading < headingMin)
            {
                turn = Mathf.Max(headingLock.value, turn);
                headingTarget = headingMin;
            }
            else if (heading < 180 && heading > headingMax)
            {
                turn = Mathf.Min(headingLock.value, turn);
                headingTarget = headingMax;
            }
            else if (turn == 0)
            {
                turn = headingLock.value;
            }
            else
            {
                //if the ship is not turning and is in the valid turning bounds, set the heading lock
                headingTarget = heading;
            }

            Vector3 f2 = rudder.right * body.velocity.magnitude * body.mass * rudderForce * turn;
            body.AddForceAtPosition(-f2, rudder.position);
        }
    }

    public void SetSpeed(float val){
        speed = val;
    }
}
