using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour {
    public static AudioManager Ins { get; private set; } // Singleton instance
    public List<SoundController> soundList;              // Danh sách sound controllers
    public List<SoundController> musicList;              // Danh sách music controllers

    [Header("--------------------Data---------------")]
    public List<SoundData> soundDatas;                   // Danh sách sound data
    public SoundController music;                        // Music controller chính
    public SoundController soundButtonClick;             // Sound controller cho button click
    public bool isChangeTempVolume;                      // Đang thay đổi volume tạm thời
    Dictionary<SoundData.SoundName, float> lastPlayTimeDic; // Dictionary lưu thời gian play cuối

    void Awake() {
        if (Ins != null && Ins != this) {
            Destroy(gameObject);
        }
        else {
            Ins = this;
            DontDestroyOnLoad(gameObject);
        }
        lastPlayTimeDic = new Dictionary<SoundData.SoundName, float>();
    }

    // Kiểm tra có thể play sound không (tránh spam)
    public bool CanPlaySound(SoundData.SoundName soundName) {
        if (lastPlayTimeDic.ContainsKey(soundName)) {
            if (Time.time >= lastPlayTimeDic[soundName]) {
                float length = GetSoundData(soundName).audioClip.length;
                lastPlayTimeDic[soundName] = Time.time + length / 1.6f;
                return true;
            }
            else { return false; }
        }
        return true;
    }

    // Thêm sound controller vào danh sách
    public void AddSoundList(SoundController soundController) {
        if (soundController.isMusic && !musicList.Contains(soundController)) {
            musicList.Add(soundController);
        }
        else if (!soundController.isMusic && !soundList.Contains(soundController))
            soundList.Add(soundController);
    }

    // Play nhạc nền
    public void PlayMusic(SoundData.SoundName soundName) {
        SoundData data = GetSoundData(soundName);

        // Nếu đang phát đúng nhạc rồi thì bỏ qua
        if (music.soundData != null &&
            music.soundData.soundName == soundName &&
            music.audioSource.isPlaying) return;

        music.PlaySound(soundName);
    }

    // Play sound button click
    public void PlaySound_ButtonClick() {
        soundButtonClick.PlaySound(SoundData.SoundName.Button_Click);
    }

    // Tạm dừng tất cả sound
    public void PauseAllSound() {
        for (int i = soundList.Count - 1; i >= 0; i--) {
            if (soundList[i] == null) {
                soundList.RemoveAt(i);
                continue;
            }
            soundList[i].PauseSound();
        }
    }

    // Giảm âm lượng music theo thời gian
    public void DelayMusic(float timeDelay) {
        music.audioSource.volume = music.audioSource.volume / 2;
        isChangeTempVolume = true;
        if (timeDelay > 0) {
            DOVirtual.DelayedCall(timeDelay, () => {
                isChangeTempVolume = false;
                UpdateVolume();
            });
        }
        else
            isChangeTempVolume = false;
    }

    // Cập nhật volume cho tất cả sound và music
    public void UpdateVolume() {
        for (int i = soundList.Count - 1; i >= 0; i--) {
            if (soundList[i] == null) {
                soundList.RemoveAt(i);
                continue;
            }
            soundList[i].UpdateVolume();
        }
        for (int i = musicList.Count - 1; i >= 0; i--) {
            if (musicList[i] == null) {
                musicList.RemoveAt(i);
                continue;
            }
            musicList[i].UpdateVolume();
        }
    }

    // Lấy sound data theo tên
    public SoundData GetSoundData(SoundData.SoundName soundName) {
        foreach (SoundData soundData in soundDatas) {
            if (soundData.soundName == soundName)
                return soundData;
        }
        Debug.LogWarning("Don't have sound " + soundName);
        return soundDatas[0];
    }

    // Play sound effect
    public void PlaySound(SoundData.SoundName soundName) {
        // Kiểm tra cooldown
        if (!CanPlaySound(soundName)) return;
        // Tạo SoundController mới để phát SFX
        SoundController sc = new GameObject("Sound_" + soundName).AddComponent<SoundController>();
        sc.transform.SetParent(this.transform);
        sc.PlaySound(soundName);
    }

    // Play sound và dừng nhạc nền
    public void PlaySound_StopMusic(SoundData.SoundName soundName) {
        // Dừng nhạc nền nếu đang phát
        if (music != null && music.audioSource.isPlaying) {
            music.audioSource.Stop();
        }
        // Phát SFX bình thường
        PlaySound(soundName);
    }
}