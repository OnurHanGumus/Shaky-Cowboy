using Enums;
using Signals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Zenject;

class EnemyHealthController : MonoBehaviour
{
    private const int FallKillReward = 500;
    public float CurrentHealth = 100;
    private BountyBoss _boss;

    internal void SetBoss(BountyBoss boss, float multiplier)
    {
        _boss = boss;
        int hp = Mathf.CeilToInt(_settings.Health * multiplier);
        CurrentHealth = hp;
        healthBarManager.InitHealthValue(hp);
    }
    [Inject] private EnemySignals EnemySignals { get; set; }
    [Inject] private LevelSignals LevelSignals { get; set; }
    [Inject] private ScoreSignals ScoreSignals { get; set; }
    [Inject] private EnemySettings _settings { get; set; }
    [Inject] private EnemyModel _model { get; set; }
    [Inject] private IHaptic _haptic { get; set; }

    [SerializeField] private GameObject colliders;
    [SerializeField] private HealthBarManager healthBarManager;
    [SerializeField] private GameObject levelText;

    #region Event Subscription
    protected void OnEnable()
    {
        SubscribeEvents();
        UpdateHealth();
    }

    private void UpdateHealth()
    {
        CurrentHealth = _settings.Health;
        healthBarManager.InitHealthValue((int)CurrentHealth);
    }

    protected void SubscribeEvents()
    {
        EnemySignals.onHitted += OnHitted;
        EnemySignals.onFell += OnFell;
    }

    protected void UnSubscribeEvents()
    {
        EnemySignals.onHitted -= OnHitted;
        EnemySignals.onFell -= OnFell;
    }

    private void OnDisable()
    {
        UnSubscribeEvents();
    }
    #endregion

    public void OnHitted(float value, StickmanBodyPartEnums bodyPart)
    {
        if (_model.IsDead)
        {
            return;
        }
        if (_boss) value = _boss.ResolveHit(value);
        CurrentHealth -= value;

        if (CurrentHealth <= 0)
        {
            Die(bodyPart, (int)value);
        }

        ChangeHealthBar();
    }

    private void OnFell()
    {
        if (_model.IsDead)
        {
            return;
        }

        CurrentHealth = 0;
        _haptic.CheckBeforePlay(HapticEnums.EnemyFallKill);
        Die(StickmanBodyPartEnums.Head, FallKillReward);
        ChangeHealthBar();
    }

    private void Die(StickmanBodyPartEnums bodyPart, int reward)
    {
        _model.IsDead = true;
        LevelSignals.onEnemyDied.Invoke(transform);
        EnemySignals.onDie?.Invoke(bodyPart);
        if (!_boss) ScoreSignals.onAmountChanged?.Invoke(reward);
        colliders.SetActive(false);
        healthBarManager.gameObject.SetActive(false);
        levelText.SetActive(false);
    }

    private void ChangeHealthBar()
    {
        healthBarManager.ChangeHealthbar((int)CurrentHealth);
    }
}
