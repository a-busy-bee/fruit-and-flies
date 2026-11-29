using UnityEngine;

[CreateAssetMenu(fileName = "SFX Bucket", menuName = "Scriptable Objects/SFX Bucket")]
public class SFXBucket : ScriptableObject
{
    public enum SoundType
    {
        accept_cherry,
        accept_stone,
        accept_breeze,
        accept_fig,
        accept_knife,
        accept_apple,

        breakfast_egg,
        breakfast_pancake,
        breakfast_coffee,
        breakfast_cloth,
        breakfast_bird,
        breakfast_flower,
        breakfast_knife,
        breakfast_honey,

        depression_garlic,
        depression_shoe,
        depression_wax,
        depression_candleholder,
        depression_meat,
        depression_meatwarp,

        tutorial_bowllift,
        tutorial_bowlset,
        tutorial_bowltap,
        tutorial_apple,
        tutorial_petal,
        tutorial_stem,

        mold
    }

    public Sound[] acceptance;
    public Sound[] breakfast;
    public Sound[] depression;
    public Sound[] tutorial;

    public Sound[] sounds;
}
