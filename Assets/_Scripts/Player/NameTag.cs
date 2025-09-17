using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NameTag : MonoBehaviour {

    private Camera cam;
    public Vector3 offset = new Vector3(0, 0.1f, 0);

    private void Awake() {
        cam = Camera.main;
    }

    private void LateUpdate() {
        if (cam == null) cam = Camera.main;
        // Giữ vị trí canvas luôn trên đầu enemy
        transform.position = transform.parent.position + offset;
        transform.rotation = Quaternion.LookRotation(transform.position - cam.transform.position, cam.transform.up);
    }
}
