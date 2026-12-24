using Enums;
using Signals;
using UnityEngine;

internal sealed class BountyBarrel : MonoBehaviour, IReplaceable
{
    private BountyBoss _boss;
    private PoolSignals _pool;

    internal static void Place(Transform level, BountyBoss boss, PoolSignals pool)
    {
        // Borrow the campaign art without its movable obstacle or enemy scripts.
        var source = Resources.Load<GameObject>("Levels/7").transform.Find("BarrelObstacle");
        var go = new GameObject("Powder barrel", typeof(MeshFilter), typeof(MeshRenderer), typeof(BoxCollider));
        go.transform.SetParent(level, false);
        go.transform.position = new Vector3(.45f, -2.97f, 0);
        go.transform.localScale = source.localScale;
        var mesh = source.GetComponent<MeshFilter>().sharedMesh;
        go.GetComponent<MeshFilter>().sharedMesh = mesh;
        var renderer = go.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = source.GetComponent<MeshRenderer>().sharedMaterial;
        var dye = new MaterialPropertyBlock();
        dye.SetColor("_BaseColor", new Color(3.6f, .17f, .12f));
        renderer.SetPropertyBlock(dye);
        var box = go.GetComponent<BoxCollider>();
        box.size = mesh.bounds.size;
        box.center = mesh.bounds.center;
        box.isTrigger = true;
        var barrel = go.AddComponent<BountyBarrel>();
        barrel._boss = boss;
        barrel._pool = pool;
    }

    public void OnShooted(Vector3 velocity)
    {
        if (!isActiveAndEnabled) return;
        gameObject.SetActive(false);
        var fx = _pool.onGetObject(PoolEnums.ObstacleExplosion, transform.position + Vector3.up*.5f);
        if (fx) fx.SetActive(true);
        _boss.Blast();
    }
}
