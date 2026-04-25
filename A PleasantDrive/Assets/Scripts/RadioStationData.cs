using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RadioStationData : MonoBehaviour
{
    #region Fields
    private AudioSource audioSource;
    [SerializeField] private AudioClip[] serializedAudioList;
    private Queue<AudioClip> audioClips;

    [SerializeField] private string stationName;
    #endregion Fields

    #region Properties
    public string StationName
    {
        get { return stationName; }
    }
    #endregion Properties
    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioClips = new Queue<AudioClip>(serializedAudioList);
        audioSource.clip = audioClips.Dequeue();
        StartCoroutine(RadioStationQueue());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetAudioSourceAudio(float volume)
    {
        audioSource.volume = volume;
    }

    public void PlayAudioSource()
    {
        audioSource?.Play();
    }

    private IEnumerator RadioStationQueue()
    {
        yield return new WaitUntil(() => audioSource.time >= audioSource.clip.length);
        if (audioClips.Count > 0)
        {
            audioSource.clip = audioClips.Dequeue();
            audioSource.Play();
            StartCoroutine(RadioStationQueue());
        }

    }

    public string GetCurrentTrackName()
    {
        return audioSource.clip.name;
    }
}
