using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneTransition : MonoBehaviour
{
    public Image fadeImage; // Image full màn hình, màu đen, alpha = 0
    public float fadeDuration = 1f;

    public void FadeAndLoadScene(int sceneIndex)
    {
        StartCoroutine(FadeOutAndLoad(sceneIndex));
    }

    IEnumerator FadeOutAndLoad(int sceneIndex)
    {
        float timer = 0f;
        Color c = fadeImage.color;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            c.a = Mathf.Clamp01(timer / fadeDuration);
            fadeImage.color = c;
            yield return null;
        }
        SceneManager.LoadScene(sceneIndex);
    }
}
