using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// dev comment (miro):
// i had a system like this for most of my unity games years back (pre-ai)
// that i kinda made myself after scraping unity forums
// (a lot of the people there were really not helping me lol)
// except i didnt have object pooling (didnt know what that was)
// so i had emitters created on demand whenever someone called the singleton
// (yea i didnt know what events were either)
// and thankfully i didnt need too many sound effects + it was 2d
// but it was funny to reflect on, ive changed a lot
// if theres even any tiny thing i like about the ai movement programming-wise
// its that you can ask it a lot of stupid questions and it wont be rude to you. 

public class SoundEffectManager : MonoBehaviour
{
    [SerializeField] private int initialPoolSize = 16;
    private Queue<AudioSource> pool = new();

    private void Awake()
    {
        for (int i = 0; i < initialPoolSize; i++)
        {
            pool.Enqueue(CreateSource());
        }
    }

    private AudioSource CreateSource()
    {
        GameObject go = new("PooledAudioSource");
        go.transform.SetParent(transform);
        AudioSource newSource = go.AddComponent<AudioSource>();
        newSource.playOnAwake = false;
        go.SetActive(false);
        return newSource;
    }

    public void OnSoundEffectPlay(SoundEffectEventOptions options)
    {
        AudioSource newSource;
        SoundEffectData data;
        if (pool.Count == 0)
            newSource = pool.Dequeue();
        else
            newSource = CreateSource();
        newSource.gameObject.SetActive(true);
        data = options.data;
        newSource.transform.position = options.position;

        newSource.clip = data.Clip;
        newSource.outputAudioMixerGroup = data.Group;
        newSource.volume = data.Volume;
        newSource.pitch = data.Pitch;
        newSource.spatialBlend = data.SpatialBlend;
        newSource.minDistance = data.SpatialMinDistance;
        newSource.maxDistance = data.SpatialMaxDistance;
        newSource.loop = data.Loop;
        
        newSource.Play();
        StartCoroutine(OnFinished(newSource, options));
    }

    private IEnumerator OnFinished(AudioSource source, SoundEffectEventOptions options)
    {
        yield return null;
        while (source != null && source.isPlaying) { yield return null; }
        // yield return new WaitWhile(() => source != null && source.isPlaying);

        if (source != null)
        {
            source.clip = null;
            source.gameObject.SetActive(false);
            pool.Enqueue(source);
        }
    }
}
