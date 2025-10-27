using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    public GameObject[] objects;
    public RectInt spawnCount;
    public float spawnSeperation;
    public float randomness;
    [Range(0, 1)]
    public float spawnChance;

#if UNITY_EDITOR

    public bool preview;
    public int previewSeed;
    public float previewHandleSize;

#endif

    public bool generateOnStart = true;

    // Start is called before the first frame update
    void Start()
    {
        if(generateOnStart) Generate();
    }

    public void Generate(){
        foreach(Vector2Int v in spawnCount.allPositionsWithin){
            if(Random.value > spawnChance) continue;

            Vector2 p = (Vector2)v;
            p += Random.insideUnitCircle * randomness;

            Vector3 pos = new Vector3(p.x, 0, p.y);
            pos *= spawnSeperation;

            GameObject obj = Instantiate(objects[Random.Range(0, objects.Length)], transform, false);
            obj.transform.localPosition = pos;
            obj.transform.localRotation = Quaternion.identity;
        }
    }

    private void OnDrawGizmos() {
        #if UNITY_EDITOR

        if(preview){
            Random.InitState(previewSeed);
            GL.PushMatrix();
            GL.MultMatrix(transform.localToWorldMatrix);

            foreach(Vector2Int v in spawnCount.allPositionsWithin){

                Vector2 p0 = (Vector2)v;
                Vector2 p1 = p0 + Random.insideUnitCircle * randomness;

                p0 *= spawnSeperation;
                p1 *= spawnSeperation;

                Vector3 pos0 = new Vector3(p0.x, 0, p0.y);
                Vector3 pos1 = new Vector3(p1.x, 0, p1.y);



                if(Random.value > spawnChance){
                    Gizmos.color = new Color(1, 0, 0, 0.5f);
                    Gizmos.DrawSphere(pos0, previewHandleSize);
                }
                else{
                    Gizmos.color = new Color(1, 0, 0, 0.5f);
                    Gizmos.DrawSphere(pos0, previewHandleSize);

                    Gizmos.color = new Color(1, 1, 1, 0.5f);
                    Gizmos.DrawWireSphere(pos0, randomness * spawnSeperation);

                    Gizmos.color = Color.blue;
                    Gizmos.DrawSphere(pos1, previewHandleSize);
                }
            }

            GL.PopMatrix();
        }

        #endif
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
