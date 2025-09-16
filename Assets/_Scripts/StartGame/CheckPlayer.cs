using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckPlayer : MonoBehaviour {
    public GameObject obj_enemy;
    public GameObject obj_arrowTut;
    public GameObject obj_stop;
    void Awake() {
        obj_enemy.SetActive(false);
    }
    void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player")) {
            obj_enemy.SetActive(true);
            obj_arrowTut.SetActive(false);
            obj_stop.SetActive(true);
        }
    }
}
