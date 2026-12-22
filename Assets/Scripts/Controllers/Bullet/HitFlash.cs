using UnityEngine;

// Each character owns one reusable flash, even if multiple shots connect in the same frame.
public sealed class HitFlash : MonoBehaviour
{
    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    private MaterialPropertyBlock _flash;
    private MaterialPropertyBlock _original;
    private Renderer _body;
    private float _until;

    private void Awake()
    {
        _flash = new MaterialPropertyBlock();
        _original = new MaterialPropertyBlock();
    }

    public static void Play(Transform hit)
    {
        var body = hit.parent?.parent?.Find("Mesh/Stickman");
        if (!body || !body.gameObject.activeInHierarchy || !body.TryGetComponent<Renderer>(out var renderer)) return;

        if (!body.TryGetComponent<HitFlash>(out var flash))
            flash = body.gameObject.AddComponent<HitFlash>();

        if (!flash._body)
        {
            flash._body = renderer;
            renderer.GetPropertyBlock(flash._original);
            renderer.GetPropertyBlock(flash._flash);
            flash._flash.SetColor(BaseColor, new Color(2.5f, 1.9f, 1f));
            renderer.SetPropertyBlock(flash._flash);
        }
        flash._until = Time.unscaledTime + 0.085f;
        flash.enabled = true;
    }

    private void Update()
    {
        if (Time.unscaledTime >= _until) enabled = false;
    }

    private void OnDisable()
    {
        if (_body) _body.SetPropertyBlock(_original.isEmpty ? null : _original);
        _body = null;
    }
}
