using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    [Header("Audio Sources")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;
    public AudioSource uiSource;

    [Header("Audio Clips")]
    public List<AudioClip> bgmClips;
    public List<AudioClip> sfxClips;
    public List<AudioClip> uiClips;

    [Header("Volume Settings")]
    [Range(0f,1f)] public float bgmVolume = 1f;
    [Range(0f,1f)] public float sfxVolume = 1f;
    [Range(0f,1f)] public float uiVolume = 1f;

    // BGM 재생
    public void PlayBGM(string clipName, bool loop = true)
    {
        AudioClip clip = bgmClips.Find(c => c.name == clipName);
        if(clip != null)
        {
            bgmSource.clip = clip;
            bgmSource.loop = loop;
            bgmSource.volume = bgmVolume;
            bgmSource.Play();
        }
        else
        {
            Debug.LogWarning($"BGM '{clipName}' 없음");
        }
    }

    public void StopBGM()
    {
        bgmSource.Stop();
    }

    // 효과음 재생
    public void PlaySFX(string clipName)
    {
        AudioClip clip = sfxClips.Find(c => c.name == clipName);
        if(clip != null)
        {
            sfxSource.PlayOneShot(clip, sfxVolume);
        }
        else
        {
            Debug.LogWarning($"SFX '{clipName}' 없음");
        }
    }

    // UI 사운드 재생
    public void PlayUI(string clipName)
    {
        AudioClip clip = uiClips.Find(c => c.name == clipName);
        if(clip != null)
        {
            uiSource.PlayOneShot(clip, uiVolume);
        }
        else
        {
            Debug.LogWarning($"UI Sound '{clipName}' 없음");
        }
    }

    // 볼륨 조정
    public void SetBGMVolume(float vol)
    {
        bgmVolume = Mathf.Clamp01(vol);
        bgmSource.volume = bgmVolume;
    }

    public void SetSFXVolume(float vol)
    {
        sfxVolume = Mathf.Clamp01(vol);
    }

    public void SetUIVolume(float vol)
    {
        uiVolume = Mathf.Clamp01(vol);
    }

    // BGM 페이드 인/아웃
    public IEnumerator FadeBGM(float targetVolume, float duration)
    {
        float startVolume = bgmSource.volume;
        float time = 0f;

        while(time < duration)
        {
            time += Time.deltaTime;
            bgmSource.volume = Mathf.Lerp(startVolume, targetVolume, time / duration);
            yield return null;
        }

        bgmSource.volume = targetVolume;
    }
}
