using UnityEngine;

[CreateAssetMenu(fileName = "soundData", menuName = "Data/Sound Data")]
public class SoundData : ScriptableObject
{
    public SoundName soundName;
    public AudioClip audioClip;
    [Range(0, 1)]
    public float volume = 1f;
    public bool loop;


    public enum SoundName
    {
        Music_Main,//Nhạc chín
        Button_Click,//Âm thanh click        
        GameFail,//Âm thanh thua
        GameWin,//Âm thanh thắng
        ZombieDie, //Am thanh zombie die
        CharacterDie, //Am thanh charactor die
        NemVuKhi, //Am thanh nem vu khi
        //BreakTile,
        //Clear,
        //AddGrid,
        //Print,
        //Twist,
        //UnlockSlot,
        //WoolInvalid,
        //WoolUp,
        //Magnet,
        //CoinFly,
        //Confetti,//Âm thanh pháo hoa
    }
}