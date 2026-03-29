using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RadioMusicHandler : MonoBehaviour
{
    #region Fields
    [SerializeField] private RadioStationData[] radioStations;
    [SerializeField] private AudioSource staticAudio;
    private KeyCode radioLeft = KeyCode.LeftArrow;
    private KeyCode radioRight = KeyCode.RightArrow;
    private int currentStation = 0;
    #endregion Fields
    // Start is called before the first frame update
    IEnumerator Start()
    {
        yield return new WaitForEndOfFrame();
        for (int i = 0; i < radioStations.Length; i++)
        {
            radioStations[i].SetAudioSourceAudio(0.0f);
        }

        yield return new WaitForEndOfFrame();
        radioStations[0].SetAudioSourceAudio(1.0f);
        for (int i = 0; i < radioStations.Length; i++)
        {
            radioStations[i].PlayAudioSource();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(radioLeft))
        {
            StartCoroutine(ToggleRadioBackward());
        }
        if (Input.GetKeyDown(radioRight))
        {
            StartCoroutine(ToggleRadioForward());
        }
    }

    private IEnumerator ToggleRadioForward()
    {
        radioStations[currentStation].SetAudioSourceAudio(0.0f);
        staticAudio.Play();
        yield return new WaitUntil(() => staticAudio.time >= staticAudio.clip.length);
        currentStation = (currentStation + 1) % radioStations.Length;
        radioStations[currentStation].SetAudioSourceAudio(1.0f);
    }

    private IEnumerator ToggleRadioBackward()
    {
        radioStations[currentStation].SetAudioSourceAudio(0.0f);
        staticAudio.Play();
        yield return new WaitUntil(() => staticAudio.time >= staticAudio.clip.length);
        currentStation = (currentStation - 1);
        if(currentStation < 0)
        {
            currentStation = radioStations.Length - 1;
        }
        radioStations[currentStation].SetAudioSourceAudio(1.0f);
    }
}
