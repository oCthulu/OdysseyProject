using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoulderSpawner : MonoBehaviour
{
    public float throwDelay;
    public float throwStartTime;
    public float inaccuracy;

    public float throwHeight;

    public float[] sidePositions;
    public float sideDistance;

    public GameObject boulder;
    public float extraTime;


    float nextThrowTime;

    // Start is called before the first frame update
    void Start()
    {
        nextThrowTime = throwStartTime;
    }

    // Update is called once per frame
    void Update()
    {
        if(throwDelay <= 0.01){
            Debug.LogError("throwDelay should not be set close to or below 0 to avoid too many objects being spawned");
            return;
        }

        while(Time.timeSinceLevelLoad > nextThrowTime){
            ThrowBoulder();
            nextThrowTime += throwDelay;
        }
    }

    Vector3 GetLaunchVelocity(Vector2 origin, Vector2 target, float height, out float landingTime){

        float upForce = Mathf.Sqrt(-2 * Physics.gravity.y * height);
        Vector2 lateralForce = target - origin;

        landingTime = GetLandingTime(upForce);

        lateralForce *= 1/landingTime;

        return new Vector3(lateralForce.x, upForce, lateralForce.y);
    }

    float GetLandingTime(float upForce){
        return -2*upForce/Physics.gravity.y;
    }

    void ThrowBoulder(){
        float side = sidePositions[Random.Range(0, sidePositions.Length)] * sideDistance;

        Vector2 origin = new Vector2(side, LevelManager.instance.playerDistance);

        Vector2 target = new Vector2(Ship.instance.transform.position.x, Ship.instance.transform.position.z);
        target += Random.insideUnitCircle*inaccuracy;

        Vector3 vel = GetLaunchVelocity(origin, target, throwHeight, out float landingTime);

        //shift origin and target by expected player position after landingTime
        Vector2 off = Vector2.up * Ship.instance.body.velocity.z * landingTime;

        target += off;
        origin += off;

        GameObject obstacle = Instantiate(boulder, new Vector3(origin.x, 0, origin.y), Quaternion.identity);

        //destroy the object after landingTime plus some extra, defined in the inspector
        Destroy(obstacle, landingTime + extraTime);

        Rigidbody rb = obstacle.GetComponent<Rigidbody>();

        if(rb == null){
            Debug.LogError("Boulder object should have a rigidbody");
            return;
        }

        rb.velocity = vel;
    }

    public void SetInaccuracy(float val){
        inaccuracy = val;
    }

    public void SetSpawnDelay(float val){
        throwDelay = val;
    }
}
