using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneTransition : MonoBehaviour {
    public Image fadeImage; // Image full màn hình, màu đen, alpha = 0
    public float fadeDuration = 1f;
    public GameObject obj_player;

    public void FadeAndMovePlayer(Vector3 newPos) {
        StartCoroutine(FadeOutInAndMove(newPos));
    }

    IEnumerator FadeOutInAndMove(Vector3 newPos) {
        // Fade out (tối dần)
        float timer = 0f;
        Color c = fadeImage.color;
        while (timer < fadeDuration) {
            timer += Time.deltaTime;
            c.a = Mathf.Clamp01(timer / fadeDuration);
            fadeImage.color = c;
            yield return null;
        }

        // Dịch chuyển player khi đã tối
        obj_player.transform.position = newPos;

        // Fade in (sáng dần)
        timer = 0f;
        while (timer < fadeDuration) {
            timer += Time.deltaTime;
            c.a = 1f - Mathf.Clamp01(timer / fadeDuration);
            fadeImage.color = c;
            yield return null;
        }
        // Đảm bảo alpha về 0 hoàn toàn
        c.a = 0f;
        fadeImage.color = c;
    }
}
