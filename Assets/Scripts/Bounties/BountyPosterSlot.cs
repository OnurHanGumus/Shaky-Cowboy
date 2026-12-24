using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class BountyPosterSlot : MonoBehaviour
{
    [Header("Poster")]
    public Button card;
    public GameObject visible;
    public RawImage portrait;
    public TextMeshProUGUI outlaw, gang, reward;
    [Header("Before arrival")]
    public GameObject hidden, sealedLabel, banking;
    [Header("Tracking")]
    public GameObject progress, tracking, waiting;
    public RectTransform fill;
    public TextMeshProUGUI kills;
    [Header("Hunt")]
    public GameObject ready, paid;
    public RectTransform glow;
    public TextMeshProUGUI objective;
    public Button hunt;

    private BountyContract _offer;
    private Color _portraitColor;
    private Vector3 _glowScale;

    private void Awake() => _glowScale = glow.localScale;

    internal void Setup(BountyView view, Action<BountyContract> startHunt)
    {
        _portraitColor = portrait.color;
        void Select()
        {
            if (_offer != null) startHunt(_offer);
        }
        view.Connect(card, Select);
        view.Connect(hunt, Select);
    }

    private void OnDisable()
    {
        glow.DOKill();
        fill.DOKill();
        glow.localScale = _glowScale;
    }

    internal void Display(BountyContract offer, PosterState state, int count, bool bank)
    {
        bool unknown = state == PosterState.Unknown;
        bool canHunt = state == PosterState.Ready;
        _offer = canHunt ? offer : null;
        card.interactable = hunt.interactable = canHunt;
        card.targetGraphic.raycastTarget = hunt.targetGraphic.raycastTarget = canHunt;
        ready.SetActive(canHunt);
        hidden.SetActive(unknown);
        visible.SetActive(!unknown);
        sealedLabel.SetActive(!bank);
        banking.SetActive(bank);
        if (unknown) return;

        portrait.texture = Resources.Load<Texture2D>("Bounties/Poster" + offer.Target);
        portrait.color = state == PosterState.Waiting ? _portraitColor * .65f : _portraitColor;
        outlaw.text = offer.Name.ToUpperInvariant();
        gang.text = offer.Gang.ToUpperInvariant();
        reward.text = offer.Reward + " COINS";
        reward.gameObject.SetActive(state != PosterState.Eliminated);
        paid.SetActive(state == PosterState.Eliminated);
        progress.SetActive(state == PosterState.Tracking || state == PosterState.Waiting);
        tracking.SetActive(state == PosterState.Tracking);
        waiting.SetActive(state == PosterState.Waiting);
        if (canHunt)
        {
            objective.text = offer.BonusLabel;
            glow.DOScale(glow.localScale * 1.07f, .8f).SetLoops(-1, LoopType.Yoyo)
                .SetUpdate(true).SetLink(ready, LinkBehaviour.KillOnDisable);
        }
        else if (progress.activeSelf)
        {
            kills.text = count + " / " + offer.GangSize + "   GANG KILLS";
            fill.DOScaleX((float)count / offer.GangSize, .42f).From(0f)
                .SetUpdate(true).SetEase(Ease.OutCubic).SetLink(progress, LinkBehaviour.KillOnDisable);
        }
    }
}
