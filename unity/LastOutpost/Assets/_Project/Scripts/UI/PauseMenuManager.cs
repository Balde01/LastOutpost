using System.Collections;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

public class PauseMenuManager : MonoBehaviour
{
    [Foldout("References"), SerializeField] private FpsCamera _fpsCamera;

    [Foldout("UI References"), SerializeField] private GameObject _pauseButton;
    [Foldout("UI References"), SerializeField] private Image _backgroundImage;
    [Foldout("UI References"), SerializeField] private GameObject _pauseMenuPanel;
    [Foldout("UI References"), SerializeField] private GameObject _shopItemPanel;
    [Foldout("UI References"), SerializeField] private GameObject _hudPanel;
    [Foldout("UI References"), SerializeField] private ShopMenuManager _shopMenuManager;

    [Foldout("Animation"), SerializeField] private Animator _menuAnimator;
    [Foldout("Animation"), SerializeField] private string _menuCloseTriggerName = "MenuClose";
    [Foldout("Animation"), SerializeField] private float _menuCloseDelay = 0.35f;

    private bool _isPaused;
    private bool _isUiHoverMode;
    private Coroutine _shopRoutine;

    private void Start()
    {
        if (!ValidateReferences())
        {
            enabled = false;
            return;
        }

        InitializeMenuState();
    }

    private void Update()
    {
        HandlePauseInput();
        HandleUiHoverInput();
    }

    private void HandlePauseInput()
    {
        if (!Input.GetKeyDown(KeyCode.Space))
        {
            return;
        }

        if (_isPaused)
        {
            ResumeGame();
        }
        else
        {
            OpenPauseMenu();
        }
    }

    private void HandleUiHoverInput()
    {
        if (!Input.GetKeyDown(KeyCode.Escape))
        {
            return;
        }

        if (_isPaused)
        {
            return;
        }

        if (_isUiHoverMode)
        {
            DisableUiHoverMode();
        }
        else
        {
            EnableUiHoverMode();
        }
    }

    private bool ValidateReferences()
    {
        return ValidatorReferences.Validate(this,
            (_fpsCamera, nameof(_fpsCamera)),
            (_pauseButton, nameof(_pauseButton)),
            (_backgroundImage, nameof(_backgroundImage)),
            (_pauseMenuPanel, nameof(_pauseMenuPanel)),
            (_shopItemPanel, nameof(_shopItemPanel)),
            (_menuAnimator, nameof(_menuAnimator)),
            (_shopMenuManager, nameof(_shopMenuManager)),
            (_hudPanel, nameof(_hudPanel))
        );
    }

    private void InitializeMenuState()
    {
        _isPaused = false;
        _isUiHoverMode = false;

        Time.timeScale = 1f;



        _backgroundImage.enabled = false;
        _pauseMenuPanel.SetActive(false);
        _shopItemPanel.SetActive(false);

        _fpsCamera.SetMenuOpen(false);
    }

    public void OpenPauseMenu()
    {
        if (_isPaused)
        {
            return;
        }

        if (_isUiHoverMode)
        {
            DisableUiHoverMode();
        }

        _isPaused = true;

        Time.timeScale = 0f;

        _hudPanel.SetActive(false);
        _pauseButton.SetActive(false);
        _backgroundImage.enabled = true;
        _pauseMenuPanel.SetActive(true);
        _shopItemPanel.SetActive(false);

        _fpsCamera.SetMenuOpen(true);
    }

    public void ResumeGame()
    {
        if (!_isPaused)
        {
            return;
        }

        _isPaused = false;

        Time.timeScale = 1f;

        _hudPanel.SetActive(true);
        _pauseButton.SetActive(true);
        _backgroundImage.enabled = false;
        _pauseMenuPanel.SetActive(false);
        _shopItemPanel.SetActive(false);

        _fpsCamera.SetMenuOpen(false);
    }

    private void EnableUiHoverMode()
    {
        _isUiHoverMode = true;

        _hudPanel.SetActive(true);
        _pauseButton.SetActive(true);

        _fpsCamera.SetMenuOpen(true);
    }

    private void DisableUiHoverMode()
    {
        _isUiHoverMode = false;

        _fpsCamera.SetMenuOpen(false);
    }

    public void NewGame()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }

    public void OpenShop()
    {
        if (!_isPaused)
        {
            OpenPauseMenu();
        }

        if (_shopRoutine != null)
        {
            StopCoroutine(_shopRoutine);
        }

        _shopRoutine = StartCoroutine(OpenShopRoutine());
    }

    private IEnumerator OpenShopRoutine()
    {
        _menuAnimator.SetTrigger(_menuCloseTriggerName);

        yield return new WaitForSecondsRealtime(_menuCloseDelay);

        _shopItemPanel.SetActive(true);
        _shopMenuManager.ShowInitialShopState();

        _shopRoutine = null;
    }

    public void BackToPauseMenuFromShop()
    {
        _shopItemPanel.SetActive(false);
        _pauseMenuPanel.SetActive(true);
    }

    public void ExitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public bool IsPaused()
    {
        return _isPaused;
    }

    public bool IsUiHoverMode()
    {
        return _isUiHoverMode;
    }
}