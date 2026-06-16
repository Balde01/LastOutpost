using NaughtyAttributes;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Foldout("Intro Audio"), SerializeField] private AudioSource _introSource;
    [Foldout("Intro Audio"), SerializeField] private AudioClip _fullIntroClip;

    [Foldout("Weapon Audio"), SerializeField] private AudioSource _weaponSource;

    [Foldout("Game Music"), SerializeField] private AudioSource _gameMusicSource;
    [Foldout("Game Music"), SerializeField] private AudioClip _gameMusicClip;
    [Foldout("Game Music"), SerializeField] private bool _loopGameMusic = true;

    [Foldout("References"), SerializeField] private IntroManager _introManager;

    [Foldout("Boss Audio"), SerializeField] private AudioSource _bossSource;
    [Foldout("Boss Audio"), SerializeField] private AudioClip _bossIntroClip;

    private bool _isGameMusicPrepared;

    private void Start()
    {
        if (!ValidateReferences())
        {
            enabled = false;
            return;
        }

        PrepareGameMusic();
        _introManager.RegisterOnIntroComplete(PlayGameMusic);
    }

    private void OnDestroy()
    {
        if (_introManager != null)
        {
            _introManager.UnregisterOnIntroComplete(PlayGameMusic);
        }
    }

    private bool ValidateReferences()
    {
        return ValidatorReferences.Validate(this,
            (_introSource, nameof(_introSource)),
            (_fullIntroClip, nameof(_fullIntroClip)),
            (_weaponSource, nameof(_weaponSource)),
            (_gameMusicSource, nameof(_gameMusicSource)),
            (_gameMusicClip, nameof(_gameMusicClip)),
            (_introManager, nameof(_introManager)),
            (_bossSource, nameof(_bossSource)),
            (_bossIntroClip, nameof(_bossIntroClip))
        );
    }

    private void PrepareGameMusic()
    {
        if (_gameMusicSource == null || _gameMusicClip == null)
        {
            return;
        }

        _gameMusicSource.clip = _gameMusicClip;
        _gameMusicSource.loop = _loopGameMusic;
        _gameMusicSource.playOnAwake = false;

        _isGameMusicPrepared = true;
    }

    public void PlayFullIntro()
    {
        if (_introSource == null || _fullIntroClip == null)
        {
            return;
        }

        if (_introSource.isPlaying && _introSource.clip == _fullIntroClip)
        {
            return;
        }

        _introSource.clip = _fullIntroClip;
        _introSource.Play();
    }

    public void StopFullIntro()
    {
        if (_introSource == null)
        {
            return;
        }

        _introSource.Stop();
    }

    public float GetIntroTime()
    {
        if (_introSource == null)
        {
            return 0f;
        }

        return _introSource.time;
    }

    public bool IsIntroPlaying()
    {
        return _introSource != null && _introSource.isPlaying;
    }

    public void PlayWeaponSound(AudioClip clip)
    {
        if (_weaponSource == null || clip == null)
        {
            return;
        }

        _weaponSource.PlayOneShot(clip);
    }

    public void PlayGameMusic()
    {
        if (_gameMusicSource == null || _gameMusicClip == null)
        {
            return;
        }

        if (_gameMusicSource.isPlaying)
        {
            return;
        }

        if (!_isGameMusicPrepared || _gameMusicSource.clip != _gameMusicClip)
        {
            PrepareGameMusic();
        }

        _gameMusicSource.Play();
    }

    public void StopGameMusic()
    {
        if (_gameMusicSource == null)
        {
            return;
        }

        _gameMusicSource.Stop();
    }

    public void PlayBossIntroAudio()
    {
        MuteGameplayAudio(true);

        if (_bossSource == null || _bossIntroClip == null)
        {
            return;
        }

        if (_bossSource.isPlaying && _bossSource.clip == _bossIntroClip)
        {
            return;
        }

        _bossSource.clip = _bossIntroClip;
        _bossSource.loop = true;
        _bossSource.ignoreListenerPause = true;
        _bossSource.Play();
    }

    public void StopBossIntroAudio()
    {
        if (_bossSource != null)
        {
            _bossSource.Stop();
        }

        MuteGameplayAudio(false);
    }

    public void EnterBossAudioMode()
    {
        PlayBossIntroAudio();
    }

    public void ExitBossAudioMode()
    {
        StopBossIntroAudio();
    }

    private void MuteGameplayAudio(bool mute)
    {
        if (_introSource != null)
        {
            _introSource.mute = mute;
        }

        //if (_weaponSource != null)
        //{
        //    _weaponSource.mute = mute;
        //}

        if (_gameMusicSource != null)
        {
            _gameMusicSource.mute = mute;
        }
    }
}