using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// Single UI mesh matching RevolverCylinder and WesternPanel.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class BulletTimeMeter : MaskableGraphic
{
    private static readonly Color32 Ink = new Color32(39, 21, 20, 255);
    private static readonly Color32 Shadow = new Color32(39, 21, 20, 140);
    private static readonly Color32 Backing = new Color32(48, 24, 18, 138);
    private static readonly Color32 Track = new Color32(88, 53, 39, 232);
    private static readonly Color32 Bronze = new Color32(158, 78, 33, 255);
    private static readonly Color32 Brass = new Color32(255, 175, 51, 255);
    private static readonly Color32 ActiveGold = new Color32(255, 224, 112, 255);
    private static readonly Color32 AlertRed = new Color32(255, 100, 73, 255);
    private static readonly Color32 Cream = new Color32(255, 242, 203, 255);

    private float _fill = 1f;
    private float _threshold = 0.25f;
    private float _flash;
    private bool _isActive;
    private bool _canActivate = true;
    private bool _wasReady = true;

    public void SetState(float fill, float threshold, bool isActive, bool canActivate, bool refilled)
    {
        bool unlockedNow = !_wasReady && canActivate && !isActive;
        _fill = Mathf.Clamp01(fill);
        _threshold = Mathf.Clamp01(threshold);
        _isActive = isActive;
        _canActivate = canActivate;
        _wasReady = canActivate;

        if (refilled)
        {
            _flash = 1f;
            PulseScale(1.08f, 0.09f);
        }
        else if (unlockedNow)
        {
            _flash = 0.75f;
            PulseScale(1.12f, 0.12f);
        }

        SetVerticesDirty();
    }

    private void Update()
    {
        bool dirty = false;
        if (_flash > 0f)
        {
            _flash = Mathf.Max(0f, _flash - Time.unscaledDeltaTime / 0.28f);
            dirty = true;
        }
        if (_isActive)
        {
            dirty = true;
        }
        if (dirty) SetVerticesDirty();
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        rectTransform.DOKill();
        rectTransform.localScale = Vector3.one;
        _flash = 0f;
    }

    private void PulseScale(float peak, float halfDuration)
    {
        rectTransform.DOKill();
        rectTransform.localScale = Vector3.one;
        rectTransform.DOScale(peak, halfDuration)
            .SetEase(Ease.OutQuad)
            .SetLoops(2, LoopType.Yoyo)
            .SetUpdate(true);
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        var center = rectTransform.rect.center;
        float r = Mathf.Min(rectTransform.rect.width, rectTransform.rect.height) * 0.5f;
        if (r <= 0f) return;

        Ring(mesh, center + Vector2.down * 1.4f, 0f, r, Shadow, 48);
        Ring(mesh, center, 0f, r * 0.80f, Backing, 48);
        Ring(mesh, center, r * 0.78f, r, Ink, 56);
        Ring(mesh, center, r * 0.825f, r * 0.955f, Track, 56);

        if (_fill > 0.001f)
        {
            Color32 arcColor = CurrentArcColor();
            Ring(mesh, center, r * 0.835f, r * 0.95f, arcColor, 64, _fill);
            if (_canActivate || _isActive || _flash > 0f)
            {
                Color32 rim = Color32.Lerp(arcColor, Cream, _isActive ? 0.65f : 0.42f);
                Ring(mesh, center, r * 0.922f, r * 0.95f, rim, 64, _fill);
            }
        }

        if (_threshold > 0f && _threshold < 1f)
        {
            float angle = _threshold * Mathf.PI * 2f;
            Tick(mesh, center, angle, r * 0.785f, r * 0.985f, 1.55f, Ink);
            Tick(mesh, center, angle, r * 0.825f, r * 0.955f, 0.75f, _fill >= _threshold ? Cream : Bronze);
        }
    }

    private Color32 CurrentArcColor()
    {
        Color32 baseColor;
        if (_isActive)
        {
            if (_fill < _threshold)
            {
                float wave = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 16f);
                baseColor = Color32.Lerp(AlertRed, ActiveGold, wave * 0.55f);
            }
            else
            {
                float breath = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 6f);
                baseColor = Color32.Lerp(Brass, ActiveGold, 0.55f + breath * 0.45f);
            }
        }
        else
        {
            baseColor = _canActivate ? Brass : Bronze;
        }
        return _flash > 0f ? Color32.Lerp(baseColor, Cream, _flash * 0.75f) : baseColor;
    }

    private static void Ring(VertexHelper mesh, Vector2 center, float inner, float outer,
        Color32 tint, int sides, float fraction = 1f)
    {
        int count = Mathf.Max(2, Mathf.CeilToInt(sides * fraction));
        int start = mesh.currentVertCount;
        for (int i = 0; i <= count; i++)
        {
            float a = i * (2f * Mathf.PI * fraction / count);
            var dir = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            mesh.AddVert(center + inner * dir, tint, Vector2.zero);
            mesh.AddVert(center + outer * dir, tint, Vector2.zero);
            if (i == 0) continue;
            int j = start + i * 2;
            mesh.AddTriangle(j - 2, j - 1, j + 1);
            mesh.AddTriangle(j - 2, j + 1, j);
        }
    }

    private static void Tick(VertexHelper mesh, Vector2 center, float angle,
        float inner, float outer, float halfWidth, Color32 tint)
    {
        var dir = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
        var perp = new Vector2(dir.y, -dir.x) * halfWidth;
        int start = mesh.currentVertCount;
        mesh.AddVert(center + dir * inner - perp, tint, Vector2.zero);
        mesh.AddVert(center + dir * outer - perp, tint, Vector2.zero);
        mesh.AddVert(center + dir * outer + perp, tint, Vector2.zero);
        mesh.AddVert(center + dir * inner + perp, tint, Vector2.zero);
        mesh.AddTriangle(start, start + 1, start + 2);
        mesh.AddTriangle(start, start + 2, start + 3);
    }
}
