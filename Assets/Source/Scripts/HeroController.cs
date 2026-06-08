using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class HeroController : MonoBehaviour
{
    public int Power => _power;
    public bool IsBusy => _isBusy;

    [Header("Components")]
    [SerializeField] private Transform _body;
    [SerializeField] private TMP_Text _powerText;

    [Header("Parameters")]
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _reachDistance = 0.02f;

    private int _power;
    private bool _isBusy;
    private HeroRoute _currentRoute;
    private Action _onRouteComplete;
    private int _currentPointIndex;

    private void Update()
    {
        MoveToCurrentPoint();
    }

    public void SetPower(int power)
    {
        _power = power;
        UpdatePowerText();
    }

    public void MoveAlongRoute(HeroRoute route, Action onComplete)
    {
        if (_isBusy)
            return;

        if (route == null || !route.HasPoints())
        {
            Debug.LogError("Hero route is not configured.");
            onComplete?.Invoke();
            return;
        }

        _currentRoute = route;
        _onRouteComplete = onComplete;
        _currentPointIndex = 0;
        _isBusy = true;
    }

    public void SnapToStartPoint(Transform startPoint)
    {
        if (startPoint == null)
        {
            Debug.LogError("Hero start point is not configured.");
            return;
        }

        _currentRoute = null;
        _onRouteComplete = null;
        _currentPointIndex = 0;
        _isBusy = false;
        transform.position = startPoint.position;
    }

    private void MoveToCurrentPoint()
    {
        if (!_isBusy || _currentRoute == null)
            return;

        Transform point = _currentRoute.Points[_currentPointIndex];
        transform.position = Vector3.MoveTowards(transform.position, point.position, _moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, point.position) > _reachDistance)
            return;

        _currentPointIndex++;

        if (_currentPointIndex >= _currentRoute.PointCount)
            CompleteMove();
    }

    private void CompleteMove()
    {
        Action onComplete = _onRouteComplete;
        _currentRoute = null;
        _onRouteComplete = null;
        _currentPointIndex = 0;
        _isBusy = false;
        onComplete?.Invoke();
    }

    private void UpdatePowerText()
    {
        if (_powerText == null)
            return;

        _powerText.text = _power.ToString();
        _powerText.transform.DOKill();
        _powerText.transform.localScale = Vector3.one;
        _powerText.transform.DOPunchScale(Vector3.one * 0.2f, 0.2f, 6, 0.6f);
    }
}
