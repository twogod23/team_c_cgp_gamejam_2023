using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    AudioSource audioSource;
    [SerializeField] private AudioClip Music;
    bool played;
    void Start()
    {
        GManager.instance.Start = false;
        Music = (AudioClip)Resources.Load("Musics/kiminojuusei_mixed");
        audioSource = GetComponent<AudioSource>();
        //Music = (AudioClip)Resources.Load("Musics/" + songName);
        played = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return)&&!played)
        {
            GManager.instance.Start = true;
            GManager.instance.StartTime = Time.time;
            played = true;
            audioSource.PlayOneShot(Music);
        }
    }
}