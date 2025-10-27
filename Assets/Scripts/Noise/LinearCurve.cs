using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LinearCurve
{
    [System.Serializable]
    public struct Node
    {
        public float input;
        public float value;
    }

    public Node[] nodes = new Node[2] { new Node() { input = 0, value = 0}, new Node(){ input = 1, value = 1}};

    public float Sample(float input){
        //find the two nodes the input is between
        Node nodeA = nodes[0];
        Node nodeB = nodes[0];
        foreach(Node node in nodes){
            nodeA = nodeB;
            nodeB = node;

            if(nodeB.input > input) break;
        }

        if(nodeB.input < input) return nodeB.value;
        if(nodeA.input > input) return nodeA.value;

        return Mathf.Lerp(nodeA.value, nodeB.value, Mathf.InverseLerp(nodeA.input, nodeB.input, input));
    }
}
