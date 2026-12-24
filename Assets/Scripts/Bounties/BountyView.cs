using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static WesternPanel;

// Reuse the campaign's fonts, brass buttons and parchment trim.
internal sealed class BountyView
{
    private readonly TMP_FontAsset _title, _body;
    private readonly AudioSignals _audio;

    internal BountyView(TMP_FontAsset title, TMP_FontAsset body, AudioSignals audio)
    {
        _title = title;
        _body = body;
        _audio = audio;
    }

    internal RectTransform At(Transform parent, string name, float x, float y, float width, float height)
    {
        var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        rect.SetParent(parent, false);
        rect.sizeDelta = new Vector2(width,height);
        rect.anchoredPosition = new Vector2(x,y);
        return rect;
    }

    internal RectTransform Panel(Transform parent, string name, float x, float y, float w, float h, Finish finish)
    {
        var rect = At(parent, name, x, y, w, h);
        var plate = rect.gameObject.AddComponent<WesternPanel>();
        plate.finish = finish;
        plate.raycastTarget = false;
        return rect;
    }

    internal TextMeshProUGUI Label(Transform parent, string text, float x, float y, float width,
        int size, Color32 color, bool headline = false)
    {
        var rect = At(parent, "Label", x, y, width, size * 1.4f);
        var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
        label.font = headline ? _title : _body;
        label.fontStyle = FontStyles.Bold;
        label.color = color;
        label.text = text;
        label.raycastTarget = false;
        label.alignment = TextAlignmentOptions.Center;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.enableAutoSizing = true;
        label.fontSizeMax = size;
        label.fontSizeMin = 18;
        return label;
    }

    internal Button Action(RectTransform rect, Action tap)
    {
        var graphic = rect.GetComponent<Graphic>();
        graphic.raycastTarget = true;
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = graphic;
        button.transition = Selectable.Transition.None;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        Connect(button, tap);
        rect.gameObject.AddComponent<ButtonPress>();
        return button;
    }

    internal void Connect(Button button, Action tap)
    {
        button.onClick.AddListener(() =>
        {
            _audio.onPlaySound?.Invoke(Enums.AudioSoundEnums.Click);
            tap();
        });
    }

    internal void Button(Transform parent, string title, float x, float y, float width, Action tap, bool brass = true)
    {
        var rect = Panel(parent, title, x, y, width, 115, brass ? Finish.Brass : Finish.Timber);
        Action(rect, tap);
        Label(rect, title, 0, 0, width-88, 50, brass ? Ink : Cream, true);
    }
}
