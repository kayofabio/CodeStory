using UnityEngine;

public static class BackgroundMusic
{
    private const string VolumeKey = "CodeStory.MusicVolume";
    private static AudioSource current;
    public static float Volume => Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, .5f));

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset() { current = null; }

    public static void SetVolume(float value)
    {
        value = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(VolumeKey, value);
        if (current != null) current.volume = value;
    }

    public static void SaveVolume() { PlayerPrefs.Save(); }
    // Each scene owns its music. Opening UI panels never restarts the AudioSource.
    public static AudioSource Play(GameObject owner, string resource)
    {
        var clip = Resources.Load<AudioClip>(resource);
        if (clip == null)
        {
            Debug.LogError("Musica nao encontrada: " + resource, owner);
            return null;
        }
        var source = owner.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.clip = clip;
        source.loop = true;
        source.spatialBlend = 0f;
        source.dopplerLevel = 0f;
        source.volume = Volume;
        current = source;
        source.Play();
        return source;
    }
}
