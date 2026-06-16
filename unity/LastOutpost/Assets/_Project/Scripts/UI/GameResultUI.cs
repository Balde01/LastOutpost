using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameResultUI : MonoBehaviour
{
    [Foldout("References"), SerializeField] private GameManager _gameManager;
    [Foldout("References"), SerializeField] private FpsCamera _fpsCamera;

    [Foldout("Root UI"), SerializeField] private GameObject _resultPanel;

    [Foldout("Visuals"), SerializeField] private Image _resultImage;
    [Foldout("Visuals"), SerializeField] private Sprite _victorySprite;
    [Foldout("Visuals"), SerializeField] private Sprite _defeatSprite;

    [Foldout("Texts"), SerializeField] private TextMeshProUGUI _resultTitleText;
    [Foldout("Texts"), SerializeField] private TextMeshProUGUI _resultMessageText;

    [Foldout("Victory Text"), SerializeField] private string _victoryTitle = "MISSION COMPLETE";
    [Foldout("Victory Text"), TextArea, SerializeField]
    private string _victoryMessage = "You survived the outbreak.";

    [Foldout("Defeat Text"), SerializeField] private string _defeatTitle = "MISSION FAILED";
    [Foldout("Defeat Text"), TextArea, SerializeField]
    private string _defeatMessage = "The infection has overrun the zone.";

    [Foldout("Audio"), SerializeField] private AudioSource _audioSource;
    [Foldout("Audio"), SerializeField] private AudioClip _victoryClip;
    [Foldout("Audio"), SerializeField] private AudioClip _defeatClip;
    [Foldout("Audio"), SerializeField] private AudioManager _audioManager;

    [Foldout("Behaviour"), SerializeField] private bool _pauseGameOnResult = true;
    [Foldout("Behaviour"), SerializeField] private bool _unlockCursorOnResult = true;

    private void OnEnable()
    {
        if (_gameManager != null)
        {
            _gameManager.OnVictory += ShowVictory;
            _gameManager.OnDefeat += ShowDefeat;
        }
    }

    private void OnDisable()
    {
        if (_gameManager != null)
        {
            _gameManager.OnVictory -= ShowVictory;
            _gameManager.OnDefeat -= ShowDefeat;
        }
    }

    private void Start()
    {
        if (!ValidateReferences())
        {
            enabled = false;
            return;
        }

        HideResult();
    }

    private bool ValidateReferences()
    {
        return ValidatorReferences.Validate(this,
            (_gameManager, nameof(_gameManager)),
            (_fpsCamera, nameof(_fpsCamera)),
            (_resultPanel, nameof(_resultPanel)),
            (_resultImage, nameof(_resultImage)),
            (_victorySprite, nameof(_victorySprite)),
            (_defeatSprite, nameof(_defeatSprite)),
            (_resultTitleText, nameof(_resultTitleText)),
            (_resultMessageText, nameof(_resultMessageText)),
            (_audioSource, nameof(_audioSource)),
            (_victoryClip, nameof(_victoryClip)),
            (_defeatClip, nameof(_defeatClip)),
            (_audioManager, nameof(_audioManager))
        );
    }

    private void ShowVictory()
    {
        ShowResult(
            _victorySprite,
            _victoryTitle,
            _victoryMessage,
            _victoryClip
        );
    }

    private void ShowDefeat()
    {
        ShowResult(
            _defeatSprite,
            _defeatTitle,
            _defeatMessage,
            _defeatClip
        );
    }

    private void ShowResult(
        Sprite resultSprite,
        string title,
        string message,
        AudioClip clip
    )
    {
        _resultPanel.SetActive(true);

        _resultImage.sprite = resultSprite;
        _resultTitleText.text = title;
        _resultMessageText.text = message;

        PlayResultSound(clip);

        if (_unlockCursorOnResult)
        {
            _fpsCamera.SetMenuOpen(true);
        }

        if (_pauseGameOnResult)
        {
            Time.timeScale = 0f;
        }
    }

    private void PlayResultSound(AudioClip clip)
    {
        if (_audioSource == null || clip == null)
        {
            return;
        }
        _audioManager.StopGameMusic();
        _audioManager.ExitBossAudioMode();
        _audioSource.ignoreListenerPause = true;
        _audioSource.PlayOneShot(clip);
    }

    public void HideResult()
    {
        _resultPanel.SetActive(false);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}