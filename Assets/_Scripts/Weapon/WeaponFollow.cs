using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponFollow : MonoBehaviour {
    public MeshFilter mesh;
    public Transform HandPlayer;
    public float x, y, z;
    private void Start() {
        mesh = GetComponent<MeshFilter>();
    }
    private void Update() {
        if (mesh.mesh.name == "Plane Instance") {
            transform.localPosition = new Vector3(-0.283f, -0.041f, -0.155f);
            transform.localScale = new Vector3(10, 10, 10);
        }
        else {
            transform.localPosition = new Vector3(39, 39, 39);
            transform.localPosition = new Vector3(0, 0, 0);
        }
    }
}
