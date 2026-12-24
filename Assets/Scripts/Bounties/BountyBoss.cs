using System.Collections;
using Controllers;
using Enums;
using Signals;
using UnityEngine;
using UnityEngine.Rendering;

// Lives on the existing enemy rig. Its gun still owns ammunition, hits, reloads and audio.
public sealed class BountyBoss : MonoBehaviour
{
    private BountyContract _offer;
    private CoreGameSignals _game;
    private EnemyShootController _shooter;
    private RevolverShootControllerEnemy _gun;
    private EnemyHealthController _health;
    private Material _gear;
    private Transform _travel;
    private GameObject _plate, _hat;
    private int _max, _armor;
    private float _distance;
    private bool _running;
    private PlayerSignals _player;
    private bool _blasting;
    private int _shots, _capacity;
    private float _drawTime;
    public bool ObjectiveMet { get; private set; }
    public bool BonusLost { get; private set; }
    public int SecondsLeft => Mathf.Max(0, Mathf.CeilToInt(15 - (Time.unscaledTime - _drawTime)));
    public int Phase => !_offer.Legendary ? (Enraged ? 2 : 1)
        : _health.CurrentHealth <= _max / 3f ? 3 : _health.CurrentHealth <= 2 * _max / 3f ? 2 : 1;
    public bool Enraged => _health.CurrentHealth <= _max * .5f;
    public string Warning { get; private set; }
    public bool Charging { get; private set; }
    public Transform Muzzle => _gun.transform;
    public string Tactic => _offer.Target switch
    {
        Outlaw.Dan => Enraged ? "CHARGE EVERY 2 SHOTS" : "CHARGE EVERY 3 SHOTS",
        Outlaw.Hank => _armor > 0 ? "ARMORED   /   AIM HIGH" : "VEST BROKEN",
        Outlaw.Tom => Enraged ? "TRIPLE BURST" : "DOUBLE TAP",
        Outlaw.Widow => Enraged ? "QUICK FEINTS" : "FALSE DRAWS",
        Outlaw.Diablo => Phase == 1 ? (_armor > 0 ? "STEEL VEST" : "VEST BROKEN") : Phase == 2 ? "DOUBLE TAP" : "CHARGED BURST",
        Outlaw.Undertaker => Phase == 1 ? "PATROL" : Phase == 2 ? "MOVING SIGHT" : "RAPID PURSUIT",
        Outlaw.Quinn => Phase == 1 ? "QUICK DRAW" : Phase == 2 ? "FALSE DRAWS" : "TRIPLE BURST",
        _ => Enraged ? "FAST PATROL" : "MOVING TARGET"
    };

    internal void Setup(BountyContract offer, CoreGameSignals game, PlayerSignals player, PoolSignals pool)
    {
        _player = player;
        if (offer.Goal == HuntGoal.Barrel) BountyBarrel.Place(transform.parent, this, pool);
        _offer = offer;
        _game = game;
        _shooter = GetComponent<EnemyShootController>();
        _gun = GetComponentInChildren<RevolverShootControllerEnemy>();
        _gun.PrepareBossGun(offer.Target == Outlaw.Tom || offer.Legendary);
        _health = GetComponent<EnemyHealthController>();
        _max = _health.SetBoss(this, offer.HealthScale);
        _game.onLevelFailed += Stop;
        _game.onLevelSuccessful += Stop;

        var skin = GetComponentInChildren<SkinnedMeshRenderer>();
        var dye = new MaterialPropertyBlock();
        skin.GetPropertyBlock(dye);
        Color32 coat = offer.Target switch
        {
            Outlaw.Hank => new Color32(103, 135, 164, 255),
            Outlaw.Tom => new Color32(244, 94, 33, 255),
            Outlaw.Widow => new Color32(187, 53, 127, 255),
            Outlaw.Ghost => new Color32(50, 158, 139, 255),
            Outlaw.Diablo => new Color32(225, 51, 21, 255),
            Outlaw.Undertaker => new Color32(60, 46, 76, 255),
            Outlaw.Quinn => new Color32(48, 97, 151, 255),
            _ => new Color32(184, 48, 36, 255)
        };
        dye.SetColor("_BaseColor", coat);
        skin.SetPropertyBlock(dye);
        _gear = new Material(skin.sharedMaterial);
        _gear.SetTexture("_BaseMap", Resources.Load<Texture2D>("Bounties/Dyes"));
        _gear.SetColor("_BaseColor", Color.white);
        _gear.SetFloat("_Smoothness", .13f);
        // The shipped Mixamo rig uses a generic Animator, not a humanoid avatar.
        var bones = GetComponentsInChildren<Transform>(true);
        _hat = Attach(offer.Target.ToString(), System.Array.Find(bones, t => t.name == "mixamorig:Head"));
        if (offer.Target == Outlaw.Hank || offer.Target == Outlaw.Diablo)
        {
            _plate = Attach("Plate", System.Array.Find(bones, t => t.name == "mixamorig:Spine2"));
            _armor = 2 + offer.Slot;
        }
        if (offer.Target == Outlaw.Ghost || offer.Target == Outlaw.Undertaker)
        {
            _travel = new GameObject("Rider patrol").transform;
            _travel.SetParent(transform.parent, false);
            _travel.position = transform.position;
            transform.SetParent(_travel, true);
        }
    }

    private GameObject Attach(string asset, Transform bone)
    {
        var mesh = Resources.Load<GameObject>("Bounties/" + asset).GetComponentInChildren<MeshFilter>().sharedMesh;
        var gear = new GameObject(asset, typeof(MeshFilter), typeof(MeshRenderer));
        gear.transform.SetParent(bone, false);
        gear.GetComponent<MeshFilter>().sharedMesh = mesh;
        var renderer = gear.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = _gear;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        return gear;
    }

    internal float ResolveHit(float damage, StickmanBodyPartEnums part)
    {
        if (!_running) return 0;
        if (_armor > 0 && part == StickmanBodyPartEnums.Body)
        {
            if (--_armor == 0) _plate.SetActive(false);
            damage = Mathf.Max(1, Mathf.Round(damage * .3f));
        }
        float left = _health.CurrentHealth - damage;
        if (left <= _max * (_offer.Legendary ? 2f/3 : .5f))
        {
            if (_plate) _plate.SetActive(false);
            _armor = 0;
            if (_offer.Target == Outlaw.Dan) _hat.SetActive(false);
        }
        if (left <= 0)
        {
            ObjectiveMet = _offer.Goal switch
            {
                HuntGoal.Headshot => part == StickmanBodyPartEnums.Head,
                HuntGoal.Barrel => _blasting,
                HuntGoal.QuickKill => Time.unscaledTime - _drawTime <= 15,
                _ => !BonusLost
            };
        }
        return damage;
    }

    internal void Blast()
    {
        if (!_running) return;
        _blasting = true;
        _health.OnHitted(Mathf.Ceil(_max * .35f), StickmanBodyPartEnums.Foots);
        _blasting = false;
        if (_health.CurrentHealth > 0) BonusLost = true;
    }

    private void TookDamage(float damage, StickmanBodyPartEnums part)
    {
        if (damage > 0 && _offer.Goal == HuntGoal.Untouched) BonusLost = true;
    }

    private void UsedSlowMotion()
    {
        if (_offer.Goal == HuntGoal.NoSlowMotion) BonusLost = true;
    }

    private void Fired()
    {
        // The last bullet may land after automatic reload has already started.
        if (_offer.Goal == HuntGoal.OneCylinder && ++_shots > _capacity) BonusLost = true;
    }

    internal void Begin()
    {
        if (_running) return;
        _running = true;
        _drawTime = Time.unscaledTime;
        _capacity = FindFirstObjectByType<RevolverShootControllerPlayer>().AmmoCapacity;
        _player.onHitted += TookDamage;
        _player.onShoot += Fired;
        _game.onBulletTimeActivated += UsedSlowMotion;
        StartCoroutine(Fight());
    }

    private void FixedUpdate()
    {
        if (!_running || !_travel) return;
        _distance += Time.fixedDeltaTime * (_offer.Legendary ? .85f + .9f * Phase : Enraged ? 2.9f : 1.7f);
        _travel.position = new Vector3(2.12f + .88f * Mathf.Cos(_distance), -3, 0);
    }

    private IEnumerator Fight()
    {
        // Unscaled delays keep enemy fire active in bullet time. Travel and bullets use physics time.
        int shots = 0;
        yield return new WaitForSecondsRealtime(.48f);
        while (_running)
        {
            float interval = (1.06f - _offer.Slot * .18f) * (Enraged ? .77f : 1f);
            int burst = 1;
            float power = 1;
            switch (_offer.Target)
            {
                case Outlaw.Diablo:
                    burst = Phase == 1 ? 1 : 2;
                    Charging = Phase == 3;
                    interval = Charging ? .95f : .85f;
                    if (Charging) { Warning = "CHARGED PAIR"; power = 1.4f; }
                    break;
                case Outlaw.Undertaker:
                    Charging = Phase >= 2 && shots % 2 == 1;
                    if (Charging) { Warning = "CHARGING"; power = 1.6f; }
                    burst = Phase == 3 && !Charging ? 2 : 1;
                    interval = Charging ? .92f : .8f - .11f * Phase;
                    break;
                case Outlaw.Quinn:
                    if (Phase >= 2 && shots % 2 == 0)
                    {
                        Warning = "FALSE DRAW";
                        yield return new WaitForSecondsRealtime(.36f);
                    }
                    burst = Phase == 3 ? 3 : Phase == 2 ? 2 : 1;
                    interval = Phase == 1 ? .48f : .78f;
                    Warning = Phase == 3 ? "THREE SHOTS" : null;
                    break;
                case Outlaw.Dan:
                    if ((shots + 1) % (Enraged ? 2 : 3) == 0)
                    {
                        Warning = "CHARGING";
                        Charging = true;
                        interval = Enraged ? .72f : 1f;
                        power = 1.85f;
                    }
                    break;
                case Outlaw.Hank:
                    interval *= Enraged ? .77f : 1.16f;
                    power = Enraged ? 1.3f : 1;
                    break;
                case Outlaw.Tom:
                    burst = Enraged ? 3 : 2;
                    interval *= 1.33f;
                    Warning = Enraged ? "THREE SHOTS" : "TWO SHOTS";
                    break;
                case Outlaw.Widow:
                    if (shots % 2 == 0)
                    {
                        Warning = "DRAW";
                        yield return new WaitForSecondsRealtime(.27f);
                        Warning = "FEINT";
                        interval *= Random.Range(.6f, 1.45f);
                    }
                    else interval *= Enraged ? .32f : .5f;
                    break;
            }
            yield return new WaitForSecondsRealtime(interval);
            Warning = null;
            Charging = false;
            for (int i = 0; i < burst; ++i)
            {
                if (i > 0) yield return new WaitForSecondsRealtime(.2f);
                if (!_shooter.Ready) break;
                _gun.ShotScale = power * _offer.DamageScale;
                _shooter.Shoot();
                shots++;
            }
            if (!_shooter.Ready)
            {
                Warning = "RELOADING";
                while (!_shooter.Ready) yield return null;
                Warning = null;
            }
        }
    }

    private void Stop()
    {
        if (!_running) return;
        _player.onHitted -= TookDamage;
        _player.onShoot -= Fired;
        _game.onBulletTimeActivated -= UsedSlowMotion;
        _running = Charging = false;
        StopAllCoroutines();
    }

    private void OnDisable()
    {
        Stop();
        if (_game == null) return;
        _game.onLevelFailed -= Stop;
        _game.onLevelSuccessful -= Stop;
    }

    private void OnDestroy()
    {
        if (_gear) Destroy(_gear);
    }
}
