using UnityEngine;
using UnityEngine.UI;

public class ClickButton : MonoBehaviour {
    public Button[] buttons;

    private void Start() {
        if (buttons != null) {
            foreach (var btn in buttons) {
                btn.onClick.AddListener(PlayClickSound);
            }
        }
    }

    private void PlayClickSound() {
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound_ButtonClick();
        }
    }

}
