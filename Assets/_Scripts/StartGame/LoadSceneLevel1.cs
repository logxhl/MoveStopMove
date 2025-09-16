using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSceneLevel1 : MonoBehaviour
{
    public SceneTransition sceneTransition;

    void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player")) {
            if (sceneTransition != null)
            {
                sceneTransition.FadeAndLoadScene(3);
            }
            else
            {
                SceneManager.LoadScene(3);
            }
        }
    }
}
