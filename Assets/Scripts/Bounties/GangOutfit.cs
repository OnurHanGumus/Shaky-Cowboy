using UnityEngine;
using UnityEngine.Rendering;

// Keep the assignment for the duel. Kills can cross a quota without changing clothes mid-shot.
public sealed class GangOutfit : MonoBehaviour
{
    private BountyService _bounties;
    private MeshFilter _gear;
    private BountyContract _assigned;

    internal void Setup(BountyService bounties)
    {
        _bounties = bounties;
        _bounties.ScheduleChanged += Dress;
        Dress();
    }

    private void Dress()
    {
        var gang = _bounties.Tracking;
        if (_assigned == gang) return;
        _assigned = gang;
        if (gang == null)
        {
            if (_gear) _gear.gameObject.SetActive(false);
            return;
        }
        if (!_gear)
        {
            var skin = GetComponentInChildren<SkinnedMeshRenderer>();
            var head = System.Array.Find(skin.bones, t => t && t.name == "mixamorig:Head");
            if (!head) return;
            _gear = new GameObject("Gang gear", typeof(MeshFilter), typeof(MeshRenderer)).GetComponent<MeshFilter>();
            _gear.transform.SetParent(head, false);
            var renderer = _gear.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = skin.sharedMaterial;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
        }

        var (mesh, color) = gang.Target switch
        {
            Outlaw.Dan => ("GangHat", new Color32(35, 22, 30, 255)),
            Outlaw.Ghost => ("GangHat", new Color32(247, 248, 233, 255)),
            Outlaw.Tom => ("GangScarf", new Color32(203, 12, 29, 255)),
            Outlaw.Widow => ("GangScarf", new Color32(138, 37, 191, 255)),
            Outlaw.Quinn => ("GangScarf", new Color32(17, 225, 198, 255)),
            Outlaw.Hank => ("GangBand", new Color32(155, 182, 203, 255)),
            Outlaw.Diablo => ("GangBand", new Color32(144, 2, 36, 255)),
            _ => ("GangBand", new Color32(29, 21, 34, 255))
        };
        _gear.sharedMesh = Resources.Load<GameObject>("Bounties/" + mesh).GetComponentInChildren<MeshFilter>().sharedMesh;
        var dye = new MaterialPropertyBlock();
        dye.SetColor("_BaseColor", color);
        _gear.GetComponent<MeshRenderer>().SetPropertyBlock(dye);
        _gear.gameObject.SetActive(true);
    }

    private void OnDestroy()
    {
        if (_bounties != null) _bounties.ScheduleChanged -= Dress;
    }
}
