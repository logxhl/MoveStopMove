using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSceneLevel1 : MonoBehaviour {
    public GameObject obj_player;
    public Vector3 trans_newPosPlayer;
    public SceneTransition sceneTransition;
    public GameObject obj_spawnEnemy;

    void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player")) {
            if (sceneTransition != null) {
                sceneTransition.FadeAndMovePlayer(trans_newPosPlayer);
                obj_spawnEnemy.SetActive(true);
            }
            else {
                obj_player.transform.position = trans_newPosPlayer;
            }
        }
    }
}
