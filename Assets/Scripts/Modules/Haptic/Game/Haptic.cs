using RichTap.Common;
using System;
using UnityEngine;

[Serializable]
public class Haptic
{
    public bool UseClip;
    public RichtapClip Clip;
    public RichtapPreset Preset;
    [Range(RichtapEffect.MIN_AMPLITUDE, RichtapEffect.MAX_AMPLITUDE)]
    public float Amplitude = RichtapEffect.DEFAULT_AMPLITUDE;
    [Range(RichtapEffect.MIN_FREQUENCY, RichtapEffect.MAX_FREQUENCY)]
    public int Frequency;
    public int Priority;
    [Min(0f)]
    public float Cooldown;
}