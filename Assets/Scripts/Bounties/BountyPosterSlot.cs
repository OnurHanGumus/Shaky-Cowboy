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
    public GameObject hidden;
    [Header("Hunt")]
    public GameObject ready, paid;
    public RectTransform glow;
    public TextMeshProUGUI objective;
    public Button hunt;

    private BountyContract _offer;
    private Vector3 _glowScale;

    private void Awake() => _glowScale = glow.localScale;

    internal void Setup(BountyView view, Action<BountyContract> startHunt)
    {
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
        glow.localScale = _glowScale;
    }

    internal void Display(BountyContract offer, PosterState state)
    {
        bool unknown = state == PosterState.Unknown || state == PosterState.Expired;
        bool canHunt = state == PosterState.Ready;
        _offer = canHunt ? offer : null;
        card.interactable = hunt.interactable = canHunt;
        card.targetGraphic.raycastTarget = hunt.targetGraphic.raycastTarget = canHunt;
        ready.SetActive(canHunt);
        hidden.SetActive(unknown);
        visible.SetActive(!unknown);
        if (unknown) return;

        portrait.texture = Resources.Load<Texture2D>("Bounties/Poster" + offer.Target);
        outlaw.text = offer.Name.ToUpperInvariant();
        gang.text = offer.Gang.ToUpperInvariant();
        reward.text = offer.Reward + " COINS";
        reward.gameObject.SetActive(state != PosterState.Eliminated);
        paid.SetActive(state == PosterState.Eliminated);
        if (canHunt)
        {
            objective.text = offer.BonusLabel;
            glow.DOScale(glow.localScale * 1.07f, .8f).SetLoops(-1, LoopType.Yoyo)
                .SetUpdate(true).SetLink(ready, LinkBehaviour.KillOnDisable);
        }
    }
}
