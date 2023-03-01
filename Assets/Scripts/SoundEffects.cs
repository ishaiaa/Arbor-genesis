using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SoundInteractions
{
    BedSelect,
    DeskOpen,
    PageTurn,
    ButtonClick,
    TableInteraction,
    ButtonClickError,
    WorkstationSuccess,
    ItemSelect,
    PollenExtract,
    MachineOpen,
    MachineSuccess,
    MachineError,
    GlassHover,
    Plant,
    Harvest,
    SeedHarvest,
    StashOpen,
    StashClose
}

[System.Serializable]
public class SFXVariations
{
    public SoundInteractions interactionType;
    public AudioClip[] clips;

    public AudioClip GetRandomClip()
    {
        int lenght = clips.Length;
        if (lenght == 0) return null;

        return clips[Random.Range(0, lenght)];
    }
}


public class SoundEffects : MonoBehaviour
{
    public SFXVariations[] audioClips;
    public Dictionary<SoundInteractions, SFXVariations> audioLibrary = new Dictionary<SoundInteractions, SFXVariations>();

    public AudioSource audioSource;
    
    [Range(0.0f, 1.0f)]
    public float volume = 1.0f;

    void Start()
    {
        Debug.Log("START AUDIOCLIPS " + audioClips.Length);

        foreach (SFXVariations variation in audioClips)
        {
            audioLibrary.Add(variation.interactionType, variation);
            Debug.Log(variation.interactionType);
        }

        Debug.Log("END AUDIOCLIPS " + audioLibrary.Count);

    }

    public void PlaySound(SoundInteractions interaction, float volume)
    {
        Debug.Log("CALLED SFX");
        audioSource.PlayOneShot(audioLibrary[interaction].GetRandomClip(), volume);
    }

/*    IEnumerator PlaySoundDelay(SoundInteractions interaction, float delay)
    {
        yield return new WaitForSeconds(delay);
        yield return audioSource.PlayOneShot(audioLibrary[interaction].GetRandomClip(), 1.0f);
    }*/
}
