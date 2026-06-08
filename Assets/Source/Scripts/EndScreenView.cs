using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EndScreenView : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private TMP_Text _titleText;
    [SerializeField] private Button _playNowButton;
    [SerializeField] private PlayNowCtaBridge _ctaBridge;

    [Header("Parameters")]
    [SerializeField] private float _fadeDuration = 0.35f;
    [SerializeField] private float _buttonPulseScale = 1.08f;
    [SerializeField] private float _buttonPulseDuration = 0.55f;

    private Tween _fadeTween;
    private Tween _pulseTween;

    private void OnEnable()
    {
        _playNowButton.onClick.AddListener(PlayNow);
    }

    private void OnDisable()
    {
        _playNowButton.onClick.RemoveListener(PlayNow);
    }

    private void OnDestroy()
    {
        _fadeTween?.Kill();
        _pulseTween?.Kill();
    }

    public void ShowWin()
    {
        Show("WIN");
    }

    public void ShowFail()
    {
        Show("FAIL");
    }

    public void HideImmediate()
    {
        _fadeTween?.Kill();
        _pulseTween?.Kill();
        gameObject.SetActive(false);
        _canvasGroup.alpha = 0f;
        _canvasGroup.blocksRaycasts = false;
        _canvasGroup.interactable = false;
        _playNowButton.transform.localScale = Vector3.one;
    }

    private void Show(string title)
    {
        gameObject.SetActive(true);
        _titleText.text = title;
        _canvasGroup.alpha = 0f;
        _canvasGroup.blocksRaycasts = true;
        _canvasGroup.interactable = true;

        _fadeTween?.Kill();
        _fadeTween = _canvasGroup.DOFade(1f, _fadeDuration).OnComplete(StartButtonPulse);
    }

    private void StartButtonPulse()
    {
        _pulseTween?.Kill();
        _playNowButton.transform.localScale = Vector3.one;
        _pulseTween = _playNowButton.transform.DOScale(Vector3.one * _buttonPulseScale, _buttonPulseDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }

    private void PlayNow()
    {
        _ctaBridge.PlayNow();
    }
}
