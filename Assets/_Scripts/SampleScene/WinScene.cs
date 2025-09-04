using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinScene : MonoBehaviour
{
    public Button btn_PressKey;
    private void Start()
    {
        btn_PressKey.onClick.AddListener(() => { SceneManager.LoadScene(0); });
    }
}
