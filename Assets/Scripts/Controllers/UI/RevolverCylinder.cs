using UnityEngine;
using UnityEngine.UI;

// Single UI mesh. Chamber count follows the equipped magazine upgrade.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class RevolverCylinder : MaskableGraphic
{
    private static readonly Color32 Ink = new Color32(39, 21, 20, 255);
    private static readonly Color32 Bronze = new Color32(158, 78, 33, 255);
    private static readonly Color32 Brass = new Color32(255, 175, 51, 255);
    private static readonly Color32 Light = new Color32(255, 239, 158, 255);
    private int _rounds, _capacity;
    private float _started, _duration, _progress;

    public void SetAmmo(int rounds, int capacity, float duration)
    {
        _rounds = rounds;
        _capacity = capacity;
        _duration = duration;
        _started = Time.time;
        _progress = 0;
        SetVerticesDirty();
    }

    private void Update()
    {
        if (_duration <= 0f || _progress >= 1f) return;
        _progress = Mathf.Clamp01((Time.time - _started) / _duration);
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        if (_capacity < 1) return;
        var center = rectTransform.rect.center;
        float r = rectTransform.rect.width * 0.5f;
        Ring(mesh, center + Vector2.down * 5, 0, r, Ink);
        Ring(mesh, center, 0, r, Ink);
        Ring(mesh, center, r * .84f, r * .94f, Bronze);
        Ring(mesh, center, r * .91f, r * .94f, Brass);
        Ring(mesh, center, 0, r * .81f, new Color32(88, 53, 39, 255));
        Ring(mesh, center, 0, r * .18f, Ink, 8);
        Ring(mesh, center, 0, r * .13f, Brass, 8);
        Ring(mesh, center, 0, r * .07f, Bronze, 8);

        float size = r * Mathf.Min(.23f, 1.45f / _capacity);
        int loaded = _duration > 0f ? Mathf.Min(_capacity - 1, (int)(_progress * _capacity)) : _rounds;
        for (int i = 0; i < _capacity; i++)
        {
            float angle = i * Mathf.PI * 2f / _capacity;
            var p = center + new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * (.535f * r);
            Ring(mesh, p + Vector2.down * 2, 0, size, Bronze, 16);
            Ring(mesh, p, 0, size, Ink, 16);
            if (i >= loaded) continue;
            Ring(mesh, p, 0, size * .81f, Brass, 16);
            Ring(mesh, p, size * .68f, size * .81f, Light, 16);
            Ring(mesh, p, 0, size * .39f, Bronze, 12);
            Ring(mesh, p, 0, size * .25f, Light, 12);
        }
        if (_duration > 0f)
            Ring(mesh, center, .83f * r, .955f * r, Light, 64, _progress);
    }

    private static void Ring(VertexHelper mesh, Vector2 center, float inner, float outer,
        Color32 tint, int sides = 40, float fraction = 1f)
    {
        int start = mesh.currentVertCount;
        for (int i = 0; i <= sides; i++)
        {
            float a = i * (2f * Mathf.PI * fraction / sides);
            var v = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            mesh.AddVert(center + inner * v, tint, Vector2.zero);
            mesh.AddVert(center + outer * v, tint, Vector2.zero);
            if (i == 0) continue;
            int j = start + i * 2;
            mesh.AddTriangle(j - 2, j - 1, j + 1);
            mesh.AddTriangle(j - 2, j + 1, j);
        }
    }
}
