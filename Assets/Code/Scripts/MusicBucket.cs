using UnityEngine;

[CreateAssetMenu(fileName = "MusicBucket", menuName = "Scriptable Objects/MusicBucket")]
public class MusicBucket : ScriptableObject
{
    public enum MusicType
    {
        baseTheme,  // menu 
        tutorial,   // summer i guess 
        breakfast,  // 
        dinner,     // trip hop
        midnight    // winter midnight rough complete
    }

    public Music[] themes;
}
