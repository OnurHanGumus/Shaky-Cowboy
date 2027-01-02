using System;
using System.Collections;
using System.Collections.Generic;
using Components.Enemies;
using Data.MetaData;
using UnityEngine;
using Zenject;
using Enums;
using Signals;

public class BulletPhysicsController : MonoBehaviour, IPoolType
{
    #region Self Variables
    #region Inject Variables
    [Inject] private PlayerSignals _playerSignals { get; set; }
    [Inject] private AudioSignals _audioSignals { get; set; }
    [Inject] private IHaptic _haptic { get; set; }
    #endregion
    #region Public Variables
    #endregion
    #region Serializefield Variables
    [SerializeField] private ParticleActivenessController particleActivenessController;
    [SerializeField] private BulletSpriteController bulletSpriteController;
    [SerializeField] private Rigidbody rig;
    #endregion
    #region Private Variables
    private Settings _mySettings;

    #endregion
    #region Properties
    private float _damageMultiplier;
    private bool _playerShot;
    private bool _spent;

    public void PrepareShot(float multiplier, bool playerShot)
    {
        _damageMultiplier = multiplier;
        _playerShot = playerShot;
        _spent = false;
    }
    #endregion
    #endregion

    [Inject]
    public void Constractor(BulletSettings bulletSettings)
    {
        _mySettings = bulletSettings.BulletCollisionDetectorSettings;
    }

    private void OnEnable()
    {
        StartCoroutine(BulletLifeTime());
    }

    public void OnTriggerEnter(Collider other)
    {
        if (_spent) return;

        if (other.TryGetComponent(out IAttackable attackable))
        {
            _spent = true;
            HitFlash.Play(other.transform);
            EnemyHitted(attackable);
        }
        else if (other.TryGetComponent(out IReplaceable replaceable))
        {
            _spent = true;
            ReplaceableHitted(replaceable);
        }
    }

    private void ReplaceableHitted(IReplaceable replaceable)
    {
        if (_playerShot) _haptic.CheckBeforePlay(HapticEnums.ObstacleHit);
        replaceable.OnShooted(rig.linearVelocity);
        Hitted();
        _audioSignals.onPlaySound?.Invoke(AudioSoundEnums.HitReplaceable);
    }

    private void EnemyHitted(IAttackable attackable)
    {
        if (_playerShot) _playerSignals.onEnemyShooted?.Invoke(attackable);
        Hitted();
        attackable.OnWeaponTriggerEnter(_damageMultiplier);
        _audioSignals.onPlaySound?.Invoke(AudioSoundEnums.HitStickMan);
    }

    private IEnumerator BulletLifeTime()
    {
        yield return new WaitForSeconds(_mySettings.BulletLifeTime);
        Despawn();
    }

    private void Hitted()
    {
        bulletSpriteController.Disable();
        particleActivenessController.Impact(rig.linearVelocity.normalized);
        rig.linearVelocity = Vector3.zero;
        particleActivenessController.Disable();
    }

    private void Despawn()
    {
        gameObject.SetActive(false);

    }

    [Serializable]
    public class Settings
    {
        [SerializeField] public float BulletLifeTime = 1f;
    }
}
