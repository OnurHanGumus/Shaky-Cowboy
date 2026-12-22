using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public sealed class ButtonPress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private Button _button;
    private Transform _visual;
    private Vector3 _rest;
    private Tween _motion;
    private bool _pressed;

    private void Awake()
    {
        _button = GetComponent<Button>();
        var rect = (RectTransform)transform;
        // A full-screen tap target stays in place. Only its prompt moves.
        _visual = rect.anchorMin != rect.anchorMax && rect.childCount > 0 ? rect.GetChild(0) : rect;
        _rest = _visual.localScale;
    }

    public void OnPointerDown(PointerEventData e)
    {
        if (!_button.IsInteractable() || e.button != PointerEventData.InputButton.Left) return;
        _motion?.Kill();
        _pressed = true;
        _visual.localScale = _rest * .96f;
        _motion = _visual.DOScale(_rest * .91f, .075f).SetUpdate(true);
    }

    public void OnPointerUp(PointerEventData e)
    {
        if (!_pressed) return;
        _pressed = false;
        _motion?.Kill();
        _motion = _visual.DOScale(_rest, .2f).SetEase(Ease.OutBack).SetUpdate(true);
    }

    private void OnDisable()
    {
        _motion?.Kill();
        _pressed = false;
        if (_visual) _visual.localScale = _rest;
    }
}
