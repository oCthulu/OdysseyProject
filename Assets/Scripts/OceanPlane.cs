using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Profiling;

public class OceanPlane : MonoBehaviour
{
    public int radius;
    public MeshFilter filter;

    public int length { get => (2*radius) + 1; }
    //public float followSnap;

    public float cellSize;

    public bool followPlayerX = true;
    public bool followPlayerY = false;
    public bool followPlayerZ = true;

    Mesh mesh;

    // private void Update() {
    //     ResetPositionToPlayer();
    //     BuildMesh();
    // }

    // void BuildMesh(){
    //     mesh = new Mesh();

    //     float[,] heights = PrecomputeHeights();

    //     List<Vector3> verts = new List<Vector3>();
    //     List<int> tris = new List<int>();

    //     for (int x = 0; x < length; x++)
    //     {
    //         for (int y = 0; y < length; y++)
    //         {
    //             float e1 = (y < length - 1) ? heights[x, y + 1] : 0;
    //             float e2 = (x < length - 1) ? heights[x + 1, y] : 0;
    //             float e3 = (y > 0) ? heights[x, y - 1] : 0;
    //             float e4 = (x > 0) ? heights[x - 1, y] : 0;

    //             BuildCell(x, y, heights[x,y], e1, e2, e3, e4, ref verts, ref tris);
    //         }
    //     }

    //     mesh.SetVertices(verts);
    //     mesh.SetTriangles(tris, 0);

    //     mesh.RecalculateNormals();

    //     filter.mesh = mesh;
    // }

    // float[,] PrecomputeHeights(){
    //     float[,] heights = new float[length, length];

    //     for (int x = 0; x < length; x++)
    //     {
    //         for (int y = 0; y < length; y++)
    //         {
    //             Vector3 p = new Vector3(x, 0, y);
    //             p -= new Vector3(radius, 0, radius);
    //             p *= cellSize;
    //             p = transform.TransformPoint(p);
    //             heights[x, y] = OceanManager.instance.GetHeight(p);
    //         }
    //     }

    //     return heights;
    // }

    // void BuildCell(int x, int y, float h, float e1, float e2, float e3, float e4, ref List<Vector3> verts, ref List<int> tris){
    //     void BuildQuadRelative(Vector3 v1, Vector3 v2, Vector3 v3, Vector3 v4, bool flipNormal, ref List<Vector3> verts, ref List<int> tris){
    //         Vector3 p = new Vector3(x, 0, y);
    //         p -= new Vector3(radius + 0.5f, 0, radius + 0.5f);

    //         if(flipNormal)
    //             BuildQuad((v1 + p) * cellSize, (v4 + p) * cellSize, (v3 + p) * cellSize, (v2 + p) * cellSize, ref verts, ref tris);
    //         else
    //             BuildQuad((v1 + p) * cellSize, (v2 + p) * cellSize, (v3 + p) * cellSize, (v4 + p) * cellSize, ref verts, ref tris);
    //     }

    //     BuildQuadRelative(
    //         new Vector3(0, h, 0),
    //         new Vector3(0, h, 1),
    //         new Vector3(1, h, 1),
    //         new Vector3(1, h, 0),
    //         false,
    //         ref verts, ref tris
    //     );

    //     if(y < length - 1)
    //     BuildQuadRelative(
    //         new Vector3(0, h , 1),
    //         new Vector3(0, e1, 1),
    //         new Vector3(1, e1, 1),
    //         new Vector3(1, h , 1),
    //         e1 < h,
    //         ref verts, ref tris
    //     );

    //     if(x < length - 1)
    //     BuildQuadRelative(
    //         new Vector3(1, h , 0),
    //         new Vector3(1, e2, 0),
    //         new Vector3(1, e2, 1),
    //         new Vector3(1, h , 1),
    //         e2 > h,
    //         ref verts, ref tris
    //     );

    //     if(y > 0)
    //     BuildQuadRelative(
    //         new Vector3(0, h , 0),
    //         new Vector3(0, e3, 0),
    //         new Vector3(1, e3, 0),
    //         new Vector3(1, h , 0),
    //         e3 > h,
    //         ref verts, ref tris
    //     );

    //     if(x > 0)
    //     BuildQuadRelative(
    //         new Vector3(0, h , 0),
    //         new Vector3(0, e4, 0),
    //         new Vector3(0, e4, 1),
    //         new Vector3(0, h , 1),
    //         e4 < h,
    //         ref verts, ref tris
    //     );
    // }

    void BuildQuad(Vector3 v1, Vector3 v2, Vector3 v3, Vector3 v4, ref List<Vector3> verts, ref List<int> tris){
        int index = verts.Count;

        verts.Add(v1);
        verts.Add(v2);
        verts.Add(v3);
        verts.Add(v4);

        tris.Add(index + 0);
        tris.Add(index + 1);
        tris.Add(index + 2);

        tris.Add(index + 0);
        tris.Add(index + 2);
        tris.Add(index + 3);
    }
    
    //sets the position to where the camera's direction hits the xz plane
    void ResetPosition(){
        Plane ground = new Plane(Vector3.up, Vector3.zero);

        Vector3 pos;

        // Ray r1 = Camera.main.ScreenPointToRay(new Vector3(0, 0, 0));
        // Ray r2 = Camera.main.ScreenPointToRay(new Vector3(Camera.main.pixelWidth, 0, 0));
        // Ray r3 = Camera.main.ScreenPointToRay(new Vector3(Camera.main.pixelWidth, Camera.main.pixelHeight, 0));
        // Ray r4 = Camera.main.ScreenPointToRay(new Vector3(0, Camera.main.pixelHeight, 0));

        // Debug.DrawRay(r1.origin, r1.direction, Color.red);
        // Debug.DrawRay(r2.origin, r2.direction, Color.red);
        // Debug.DrawRay(r3.origin, r3.direction, Color.red);
        // Debug.DrawRay(r4.origin, r4.direction, Color.red);

        // if(ground.Raycast(r1, out float d1) && ground.Raycast(r2, out float d2) && ground.Raycast(r3, out float d3) && ground.Raycast(r4, out float d4)){
        //     Vector3 pos1 = r1.origin + (transform.forward * d1);
        //     Vector3 pos2 = r2.origin + (transform.forward * d2);
        //     Vector3 pos3 = r3.origin + (transform.forward * d3);
        //     Vector3 pos4 = r4.origin + (transform.forward * d4);

        //     pos = (pos1 + pos2 + pos3 + pos4)/4;
        // }
        //else{
            pos = Ship.instance.transform.position;
        //}

        pos = (Vector3)Vector3Int.RoundToInt(pos / cellSize) * cellSize;
        
        if(!followPlayerX) pos.x = 0;
        if(!followPlayerY) pos.y = 0;
        if(!followPlayerZ) pos.z = 0;

        transform.position = pos;
    }

    // Start is called before the first frame update
    void Start()
    {
        mesh = new Mesh();
        filter.mesh = mesh;
    }

    // Update is called once per frame
    void Update()
    {
        //reset mesh position to follow player
        ResetPosition();
        BuildMesh();
    }

    void BuildMesh(){
        void BuildQuadRelative(int x, int y, Vector3 v1, Vector3 v2, Vector3 v3, Vector3 v4, ref List<Vector3> verts, ref List<int> tris){
            Vector3 p = new Vector3(x, 0, y);
            p -= new Vector3(radius + 0.5f, 0, radius + 0.5f);

            v1 = (v1 + p) * cellSize;
            v2 = (v2 + p) * cellSize;
            v3 = (v3 + p) * cellSize;
            v4 = (v4 + p) * cellSize;

            Profiler.BeginSample("Compute heights");
            v1.y = OceanManager.instance.GetHeight(transform.TransformPoint(v1));
            v2.y = OceanManager.instance.GetHeight(transform.TransformPoint(v2));
            v3.y = OceanManager.instance.GetHeight(transform.TransformPoint(v3));
            v4.y = OceanManager.instance.GetHeight(transform.TransformPoint(v4));
            Profiler.EndSample();

            BuildQuad(v1, v2, v3, v4, ref verts, ref tris);
        }

        //mesh = new Mesh();

        List<Vector3> verts = new List<Vector3>();
        List<int> tris = new List<int>();

        for (int x = 0; x < length; x++)
        {
            for (int y = 0; y < length; y++)
            {
                Vector3 v1 = new Vector3(0, 0, 0);
                Vector3 v2 = new Vector3(0, 0, 1);
                Vector3 v3 = new Vector3(1, 0, 1);
                Vector3 v4 = new Vector3(1, 0, 0);

                BuildQuadRelative(x, y,
                    v1,
                    v2,
                    v3,
                    v4,
                    ref verts, ref tris
                );
            }
        }

        mesh.SetVertices(verts);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();

        filter.mesh = mesh;
    }

    // void BuildPlane(){
    //     mesh = new Mesh();

    //     //fill verts
    //     List<Vector3> verts = new List<Vector3>();

    //     for (int i = 0; i < length * length; i++){
    //         verts.Add(GetInitialPosition(i));
    //     }

    //     //fill quads
    //     List<int> tris = new List<int>();
    //     for (int x = 0; x < length - 1; x++)
    //     {
    //         for (int y = 0; y < length - 1; y++)
    //         {
    //             BuildQuad(GetIndex(x, y), GetIndex(x, y + 1), GetIndex(x + 1, y + 1), GetIndex(x + 1, y), ref tris);
    //         }
    //     }

    //     mesh.SetVertices(verts.ToArray());
    //     mesh.SetTriangles(tris.ToArray(), 0);

    //     mesh.RecalculateNormals();
    //     mesh.RecalculateBounds();
    // }

    // void BuildQuad(int v1, int v2, int v3, int v4, ref List<int> tris){
    //     tris.Add(v1);
    //     tris.Add(v2);
    //     tris.Add(v3);

    //     tris.Add(v1);
    //     tris.Add(v3);
    //     tris.Add(v4);
    // }

    // Vector3 GetInitialPosition(int index){
    //     int x = index % length;
    //     int y = index / length;

    //     x -= radius;
    //     y -= radius;

    //     return new Vector3(x, 0, y) * cellSize;
    // }

    // int GetIndex(int x, int y){
    //     return (y * length) + x;
    // }
}
