using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BGMMana : SingletonMono<BGMMana>
{
    public void PlayBGM(string clipName, bool isLoop = true)
    {
        GetComponent<AudioSource>().clip = Resources.Load<AudioClip>("Music/" + clipName);
        GetComponent<AudioSource>().Play();
        GetComponent<AudioSource>().loop = isLoop;
    }
    public void StopBGM()
    {
        GetComponent<AudioSource>().Stop();
    }
    public void Start()
    {
        GetComponent<AudioSource>().Play();
    }
    public void PauseBGM()
    {
        GetComponent<AudioSource>().Pause();
    }
}
