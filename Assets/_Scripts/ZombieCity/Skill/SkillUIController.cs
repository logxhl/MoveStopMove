using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillUIController : MonoBehaviour {
    [Header("------------SkillData------------")]
    public SkillData skillData;                             // Dữ liệu skill

    [Header("------------UI------------")]
    public Image skillImg;                                  // Image hiển thị skill
    public TextMeshProUGUI skillNameText;                   // Text tên skill
    public Button selectBtn;                                // Nút chọn skill
    public Button shuffleBtn;                               // Nút shuffle skill

    private Skill currentSkill;                             // Skill hiện tại
    public GameObject skillPanel;                           // Panel skill

    // Khởi tạo - load skill ngẫu nhiên và setup listener
    private void Start() {
        LoadRandomSkill();
        selectBtn.onClick.AddListener(OnSelectSkill);
        shuffleBtn.onClick.AddListener(LoadRandomSkill);
    }

    // Load skill ngẫu nhiên từ skill data
    public void LoadRandomSkill() {
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound_ButtonClick();
        }

        Skill newSkill;
        do {
            int rand = Random.Range(0, skillData.skills.Length);
            newSkill = skillData.skills[rand];
        } while (newSkill == currentSkill && skillData.skills.Length > 1);

        currentSkill = newSkill;
        skillImg.sprite = currentSkill.spriteSkill;
        skillNameText.text = currentSkill.skillName;
    }

    // Xử lý khi chọn skill
    public void OnSelectSkill() {
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound_ButtonClick();
        }

        Debug.Log("Select skill: " + currentSkill.skillName);
        ControllerSceneZombie.instance.player.SetSkill(currentSkill);
        skillPanel.SetActive(false);
        Time.timeScale = 1.0f;
    }
}