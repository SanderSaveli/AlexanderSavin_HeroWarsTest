using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class EnemySlot : MonoBehaviour
{
    public int Power => _power;
    public bool IsDefeated => _isDefeated;
    public HeroRoute Route => _route;

    public event Action<EnemySlot> Clicked;

    [Header("Components")]
    [SerializeField] private TMP_Text _powerText;
    [SerializeField] private Renderer _renderer;
    [SerializeField] private Collider _collider;
    [SerializeField] private HeroRoute _route;

    [Header("Parameters")]
    [SerializeField] private int _power;
    [SerializeField] private EnemySlot[] _blockers;
    [SerializeField] private Color _availableColor = Color.white;
    [SerializeField] private Color _blockedColor = new Color(0.65f, 0.65f, 0.65f, 1f);
    [SerializeField] private Color _defeatedColor = new Color(0.35f, 0.35f, 0.35f, 1f);

    private bool _isDefeated;
    private bool _isInteractable;
    private MaterialPropertyBlock _propertyBlock;

    private void Awake()
    {
        _propertyBlock = new MaterialPropertyBlock();
        UpdatePowerText();
        RefreshVisualState();
    }

    private void OnMouseDown()
    {
        if (!_isInteractable || _isDefeated)
            return;

        Clicked?.Invoke(this);
    }

    public bool IsPathAvailable()
    {
        if (_blockers == null || _blockers.Length == 0)
            return true;

        for (int i = 0; i < _blockers.Length; i++)
        {
            if (_blockers[i] != null && !_blockers[i].IsDefeated)
                return false;
        }

        return true;
    }

    public void SetInteractable(bool isInteractable)
    {
        _isInteractable = isInteractable;

        if (_collider != null)
            _collider.enabled = isInteractable && !_isDefeated;

        RefreshVisualState();
    }

    public void ShowPathBlockedFeedback()
    {
        transform.DOKill();
        transform.DOPunchPosition(Vector3.right * 0.15f, 0.25f, 8, 0.8f);
    }

    public void MarkDefeated()
    {
        _isDefeated = true;

        if (_collider != null)
            _collider.enabled = false;

        RefreshVisualState();
        transform.DOScale(Vector3.one * 0.75f, 0.2f);
    }

    public void SetPower(int power)
    {
        _power = power;
        UpdatePowerText();
    }

    private void UpdatePowerText()
    {
        if (_powerText == null)
            return;

        _powerText.text = _power.ToString();
    }

    private void RefreshVisualState()
    {
        if (_renderer == null)
            return;

        if (_propertyBlock == null)
            _propertyBlock = new MaterialPropertyBlock();

        Color color = _availableColor;

        if (_isDefeated)
            color = _defeatedColor;
        else if (!IsPathAvailable())
            color = _blockedColor;

        _renderer.GetPropertyBlock(_propertyBlock);
        _propertyBlock.SetColor("_Color", color);
        _renderer.SetPropertyBlock(_propertyBlock);
    }
}
