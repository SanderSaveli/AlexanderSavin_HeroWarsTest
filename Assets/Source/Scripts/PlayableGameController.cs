using UnityEngine;

public class PlayableGameController : MonoBehaviour
{
    public GameState CurrentState => _currentState;

    [Header("Components")]
    [SerializeField] private HeroController _hero;
    [SerializeField] private EnemySlot[] _enemySlots;
    [SerializeField] private EndScreenView _endScreenView;
    [SerializeField] private Transform _heroStartPoint;

    [Header("Parameters")]
    [SerializeField] private int _startHeroPower = 5;

    private GameState _currentState;
    private EnemySlot _currentTarget;

    private void Awake()
    {
        _hero.SetPower(_startHeroPower);
        _hero.SnapToStartPoint(_heroStartPoint);
        _endScreenView.HideImmediate();
        SubscribeEnemyClicks();
        EnterIntro();
    }

    private void OnDestroy()
    {
        UnsubscribeEnemyClicks();
    }

    private void Start()
    {
        EnterAwaitingInput();
    }

    private void EnterIntro()
    {
        _currentState = GameState.Intro;
        SetEnemiesInteractable(false);
    }

    private void EnterAwaitingInput()
    {
        _currentState = GameState.AwaitingInput;
        RefreshEnemyInteractivity();
    }

    private void EnterResolvingAttack(EnemySlot target)
    {
        _currentState = GameState.ResolvingAttack;
        _currentTarget = target;
        SetEnemiesInteractable(false);
        _hero.MoveAlongRoute(target.Route, ResolveAttack);
    }

    private void EnterWin()
    {
        _currentState = GameState.Win;
        SetEnemiesInteractable(false);
        _endScreenView.ShowWin();
    }

    private void EnterFail()
    {
        _currentState = GameState.Fail;
        SetEnemiesInteractable(false);
        _endScreenView.ShowFail();
    }

    private void SubscribeEnemyClicks()
    {
        for (int i = 0; i < _enemySlots.Length; i++)
            _enemySlots[i].Clicked += SelectEnemy;
    }

    private void UnsubscribeEnemyClicks()
    {
        for (int i = 0; i < _enemySlots.Length; i++)
            _enemySlots[i].Clicked -= SelectEnemy;
    }

    private void SelectEnemy(EnemySlot target)
    {
        if (_currentState != GameState.AwaitingInput)
            return;

        if (!target.IsPathAvailable())
        {
            target.ShowPathBlockedFeedback();
            return;
        }

        EnterResolvingAttack(target);
    }

    private void ResolveAttack()
    {
        if (_currentTarget == null)
        {
            Debug.LogError("Attack target is missing.");
            EnterFail();
            return;
        }

        if (_hero.Power < _currentTarget.Power)
        {
            EnterFail();
            return;
        }

        _hero.SetPower(_hero.Power + _currentTarget.Power);
        _currentTarget.MarkDefeated();

        if (AreAllEnemiesDefeated())
            EnterWin();
        else
            EnterAwaitingInput();
    }

    private void SetEnemiesInteractable(bool isInteractable)
    {
        for (int i = 0; i < _enemySlots.Length; i++)
            _enemySlots[i].SetInteractable(isInteractable);
    }

    private void RefreshEnemyInteractivity()
    {
        for (int i = 0; i < _enemySlots.Length; i++)
            _enemySlots[i].SetInteractable(!_enemySlots[i].IsDefeated);
    }

    private bool AreAllEnemiesDefeated()
    {
        for (int i = 0; i < _enemySlots.Length; i++)
        {
            if (!_enemySlots[i].IsDefeated)
                return false;
        }

        return true;
    }
}
