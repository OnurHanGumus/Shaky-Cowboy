using Controllers;
using UnityEngine;
using UnityEngine.Rendering;

// The regular enemy handles combat. This component applies bounty stats, outfits and duel bounds.
public sealed class BountyBoss : MonoBehaviour
{
    private CoreGameSignals _game;
    private Material _gear;
    private bool _running;

    internal void Setup(BountyContract offer, CoreGameSignals game)
    {
        _game = game;
        GetComponent<EnemyHealthController>().SetBoss(this, offer.HealthScale);
        _game.onPlay += Begin;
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
        Attach(offer.Target.ToString(), System.Array.Find(bones, t => t.name == "mixamorig:Head"));
        if (offer.Target == Outlaw.Hank || offer.Target == Outlaw.Diablo)
            Attach("Plate", System.Array.Find(bones, t => t.name == "mixamorig:Spine2"));
    }

    private void Attach(string asset, Transform bone)
    {
        var mesh = Resources.Load<GameObject>("Bounties/" + asset).GetComponentInChildren<MeshFilter>().sharedMesh;
        var gear = new GameObject(asset, typeof(MeshFilter), typeof(MeshRenderer));
        gear.transform.SetParent(bone, false);
        gear.GetComponent<MeshFilter>().sharedMesh = mesh;
        var renderer = gear.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = _gear;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
    }

    internal float ResolveHit(float damage) => _running ? damage : 0;

    private void Begin() => _running = true;

    private void Stop()
    {
        if (!_running) return;
        _running = false;
        // Cancel the enemy's pending shot while the result panel is open.
        if (TryGetComponent(out EnemyShootController shooter)) shooter.enabled = false;
    }

    private void OnDisable()
    {
        Stop();
        if (_game == null) return;
        _game.onPlay -= Begin;
        _game.onLevelFailed -= Stop;
        _game.onLevelSuccessful -= Stop;
    }

    private void OnDestroy()
    {
        if (_gear) Destroy(_gear);
    }
}
