using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyStartGame : MonoBehaviour {
    public GameObject obj_effectDeadEnemy;
    public GameObject obj_stop;
    public GameObject obj_enemy;
    public AnimationController animationController;
    public GameObject obj_arrowTut;
    public GameObject obj_Move;
    public static int int_count = 0;

    void Start() {
        int_count = 0; // Reset về 0 khi bắt đầu game
    }
    void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Hammer")) {
            SampleController.instance.player.AddCoin(1);
            int_count++;
            animationController.SetDeadAnimation();
            DisablePhysics();
            Invoke(nameof(SetDeactiveGameObj), 2f);
            GameObject effect = Instantiate(obj_effectDeadEnemy);
            effect.transform.rotation = Quaternion.identity;
            effect.transform.position = new Vector3(transform.position.x, 6f, transform.position.z);
            effect.GetComponent<ParticleSystem>().Play();
            if (AudioManager.Ins != null) {
                AudioManager.Ins.PlaySound(SoundData.SoundName.CharacterDie);
            }
            if (int_count >= 3) {
                obj_stop.SetActive(false);
                obj_enemy.SetActive(false);
                obj_arrowTut.SetActive(true);
                obj_Move.SetActive(true);
            }
        }
    }
    private void SetDeactiveGameObj() => gameObject.SetActive(false);
    private void DisablePhysics() {
        Collider[] cols = GetComponentsInChildren<Collider>();
        foreach (Collider col in cols) {
            col.enabled = false;
        }

        Rigidbody[] rbs = GetComponentsInChildren<Rigidbody>();
        foreach (Rigidbody rb in rbs) {
            rb.isKinematic = true;
            rb.detectCollisions = false;
        }
    }
}
