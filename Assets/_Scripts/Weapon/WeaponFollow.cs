using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponFollow : MonoBehaviour {

    [Header("Offset Settings (for Plane)")]
    public Vector3 planeLocalPosition = new Vector3(-0.185f, -0.067f, -0.03f);
    public Vector3 planeLocalScale = new Vector3(7, 7, 7);
    private void Start() {
        if (DataManager.Ins != null) {
            int wpIndex = DataManager.Ins.GetEquippedWeapon();
            if (wpIndex == 4) {
                transform.localPosition = planeLocalPosition;
                transform.localScale = planeLocalScale;
            }
            else {
                transform.localScale = new Vector3(39, 39, 39);
                transform.localPosition = new Vector3(0, 0, 0);
            }
        }
    }
}
