using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoastlineSegment : MonoBehaviour
{
    public MeshFilter filter;
    public Mesh[] meshes;
    // Start is called before the first frame update
    void Start()
    {
        filter.mesh = meshes[Random.Range(0, meshes.Length)];
    }
}
