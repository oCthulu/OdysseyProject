using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuoyancyObject : MonoBehaviour
{
    public struct BuoyancyPoint{
        public float volume;
        public Vector3 pos;

        public BuoyancyObject obj;
        public Vector3 globalPos { get => obj.transform.TransformPoint(pos); }
        public float upForce { get => volume * OceanManager.instance.GetWaterDensity(globalPos) * -Physics.gravity.y; }
    }

    public BuoyancyPoint[] points;

    public Bounds bounds;
    public float resoulition;

    public Rigidbody body;

    public float totalVolume;
    public float submergedVolume;
    public float submergance { get => submergedVolume / totalVolume; }

    float seperation {get => 1/resoulition;}

    void BakePoints(){
        List<BuoyancyPoint> points = new List<BuoyancyPoint>();

        Vector3Int numPoints = Vector3Int.FloorToInt(bounds.size / seperation);

        Bounds trueBounds = new Bounds(bounds.center, (Vector3)numPoints * seperation);

        for (int x = 0; x <= numPoints.x; x++)
        {
            for (int y = 0; y <= numPoints.y; y++)
            {
                for (int z = 0; z <= numPoints.z; z++)
                {
                    float px = Mathf.Lerp(trueBounds.min.x, trueBounds.max.x, x / (float)numPoints.x);
                    float py = Mathf.Lerp(trueBounds.min.y, trueBounds.max.y, y / (float)numPoints.y);
                    float pz = Mathf.Lerp(trueBounds.min.z, trueBounds.max.z, z / (float)numPoints.z);

                    points.Add(new BuoyancyPoint(){
                        volume = seperation * seperation * seperation,
                        pos = new Vector3(px, py, pz),
                        obj = this
                    });
                }
            }
        }

        this.points = points.ToArray();
    }

    // Start is called before the first frame update
    void Start()
    {
        BakePoints();
    }

    void OnDrawGizmos()
    {
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(bounds.center, bounds.size);

        if(points != null){
            foreach(BuoyancyPoint point in points){
                if(point.upForce < 0){
                    Gizmos.color = Color.blue;
                    Gizmos.DrawSphere(point.pos, seperation / 3);
                }
                else{
                    Gizmos.color = Color.white;
                    Gizmos.DrawSphere(point.pos, seperation / 3);
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate()
    {
        totalVolume = 0;
        submergedVolume = 0;

        foreach(BuoyancyPoint point in points){
            if(point.upForce > 0){
                submergedVolume += point.volume;
            }
            totalVolume += point.volume;
            
            body.AddForceAtPosition(Vector3.up * point.upForce, point.globalPos);
        }
    }
}
