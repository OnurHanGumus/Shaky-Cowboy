using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Scene objects own the layout. Only the contents and active variants change during play.
public sealed class BountyBoardPanel : MonoBehaviour
{
    [Header("Board")]
    public RectTransform fit;
    public GameObject board;
    public TextMeshProUGUI timer;
    public BountyPosterSlot[] posters;
    public GameObject locked;
    public Button back;

    [Header("Weekly progress")]
    public GameObject progress;
    public TextMeshProUGUI tally;
    public GameObject chestAvailable;
    public Button openChest;

    [Header("Weekly chest")]
    public GameObject chest;
    public RectTransform sign;
    public WesternPanel strongbox;
    public GameObject controls;
    public Button claim, later, returnToBoard;
    public GameObject reminder, receipt;
    private Vector3 _signScale, _boxScale;

    private void Awake()
    {
        _signScale = sign.localScale;
        _boxScale = strongbox.rectTransform.localScale;
    }

    private void OnDisable()
    {
        sign.DOKill();
        strongbox.rectTransform.DOKill();
        sign.localScale = _signScale;
        strongbox.rectTransform.localScale = _boxScale;
    }

    private void OnEnable() => OnRectTransformDimensionsChange();

    private void OnRectTransformDimensionsChange()
    {
        if (!fit) return;
        var bounds = ((RectTransform)transform).rect;
        fit.localScale = Vector3.one * Mathf.Min(1, bounds.width / fit.sizeDelta.x, bounds.height / fit.sizeDelta.y);
    }

    internal void ShowBoard(BountyService service)
    {
        chest.SetActive(false);
        board.SetActive(true);
        gameObject.SetActive(true);
        bool allReady = true;
        for (int i = 0; i < posters.Length; ++i)
        {
            var offer = service.Offer(i);
            var state = service.Unlocked ? service.State(offer) : PosterState.Unknown;
            posters[i].Display(offer, state, service.GangKills(offer), service.Unlocked && allReady && service.CanBank);
            if (state != PosterState.Ready && state != PosterState.Eliminated) allReady = false;
        }

        locked.SetActive(!service.Unlocked);
        chestAvailable.SetActive(service.CleanupAvailable);
        progress.SetActive(!service.CleanupAvailable);
        int wins = service.WeeklyWins;
        int bank = service.Banked;
        string detail = wins == BountyContract.Count ? "CHEST CLAIMED" :
            allReady ? (BountyContract.Count - wins) + " READY" :
            bank + (bank == 1 ? " KILL BANKED" : " KILLS BANKED");
        tally.text = wins + " / " + BountyContract.Count + " HUNTED    /    " + detail;
    }

    internal void ShowChest(bool paid)
    {
        board.SetActive(false);
        chest.SetActive(true);
        gameObject.SetActive(true);
        SetPaid(paid);
        sign.DOScale(sign.localScale, .32f).From(sign.localScale * .74f).SetEase(Ease.OutBack)
            .SetUpdate(true).SetLink(chest, LinkBehaviour.KillOnDisable);
    }

    internal void SetPaid(bool paid)
    {
        controls.SetActive(!paid);
        reminder.SetActive(!paid);
        returnToBoard.gameObject.SetActive(paid);
        receipt.SetActive(paid);
        strongbox.finish = paid ? WesternPanel.Finish.OpenChest : WesternPanel.Finish.Chest;
        strongbox.SetVerticesDirty();
    }
}
