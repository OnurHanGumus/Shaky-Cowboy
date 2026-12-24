using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static WesternPanel;

// One small UI mesh for the notification, seal and check. No font-dependent symbols.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class BountyIndicator : MaskableGraphic
{
    private BountyService _service;
    [SerializeField] private TextMeshProUGUI number;
    [SerializeField] private CanvasGroup glow;
    private int _ready;
    private bool _unread, _done;

    internal void Setup(BountyService service)
    {
        _service = service;
        glow.DOFade(.3f,.8f).SetLoops(-1, LoopType.Yoyo).SetUpdate(true)
            .SetLink(glow.gameObject, LinkBehaviour.PauseOnDisablePlayOnEnable);
        HideGlow();
    }

    internal void HideGlow() => glow.gameObject.SetActive(false);

    internal void Refresh()
    {
        if (!_service.Unlocked) return;
        _ready = 0;
        for (int i = 0; i < BountyContract.Count; ++i)
        {
            var offer = _service.Offer(i);
            if (_service.State(offer) != PosterState.Ready) continue;
            _ready++;
        }
        _done = _service.WeeklyWins == BountyContract.Count;
        _unread = _service.Unread || _service.CleanupAvailable;
        glow.gameObject.SetActive(_ready > 0 || _service.CleanupAvailable);
        number.text = _ready > 0 ? _ready.ToString() : "";
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        if (_unread)
        {
            Arc(vh,-89,90,0,26,1,Ink);
            Arc(vh,-89,90,0,21,1,new Color32(247,54,35,255));
            Arc(vh,-95,96,0,6,1,Cream);
        }
        if (_ready > 0 || _done)
        {
            Arc(vh,85,88,0,41,1,Ink);
            Arc(vh,85,88,0,35,1,Gold);
        }
        if (_done)
        {
            Quad(vh,new Vector2(61,87),new Vector2(68,95),new Vector2(85,78),new Vector2(78,70),Ink);
            Quad(vh,new Vector2(78,70),new Vector2(71,77),new Vector2(101,108),new Vector2(109,101),Ink);
        }
    }

    private static void Arc(VertexHelper vh, float x, float y, float inner, float outer, float portion, Color32 tint)
    {
        int steps = Mathf.CeilToInt((outer > 50 ? 36 : 16) * portion);
        var center = new Vector2(x,y);
        Vector2 start = Vector2.up;
        for (int i = 1; i <= steps; ++i)
        {
            float angle = Mathf.PI * 2 * portion * i / steps;
            var end = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
            Quad(vh,center+inner*start,center+outer*start,center+outer*end,center+inner*end,tint);
            start = end;
        }
    }

    private static void Quad(VertexHelper vh, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color32 tint)
    {
        int n = vh.currentVertCount;
        vh.AddVert(a,tint,Vector2.zero);
        vh.AddVert(b,tint,Vector2.zero);
        vh.AddVert(c,tint,Vector2.zero);
        vh.AddVert(d,tint,Vector2.zero);
        vh.AddTriangle(n,n+1,n+2);
        vh.AddTriangle(n,n+2,n+3);
    }
}
