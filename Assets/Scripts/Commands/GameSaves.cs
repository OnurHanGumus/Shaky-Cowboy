using System;
using System.IO;
using Enums;
using UnityEngine;

// One instance per game session. Finish migration before any controller reads its data.
public sealed class GameSaves
{
    private const string PendingBalance = "PendingBalance";
    private readonly string _campaign, _options;
    private readonly string _bounty;

    [Zenject.Inject]
    public GameSaves() : this(string.Empty) { }

    internal GameSaves(string directory)
    {
        _campaign = Path.Combine(directory, nameof(SaveFiles.SaveFile) + ".es3");
        _options = Path.Combine(directory, nameof(SaveFiles.GameOptions) + ".es3");
        _bounty = Path.Combine(directory, nameof(SaveFiles.Bounty) + ".es3");

        Migrate();
        if (!Contains(SaveDataEnums.Level)) Save(SaveDataEnums.Level, 1);
        if (!Contains(SaveDataEnums.Money)) Save(SaveDataEnums.Money, 0);
        if (!Contains(SaveDataEnums.Music)) Save(SaveDataEnums.Music, 1);
        if (!Contains(SaveDataEnums.Haptics)) Save(SaveDataEnums.Haptics, 1);
        if (!Contains(SaveDataEnums.GraphicsQuality))
            Save(SaveDataEnums.GraphicsQuality, QualitySettings.names[QualitySettings.GetQualityLevel()]);
        if (!Contains(SaveDataEnums.BountyWins)) Save(SaveDataEnums.BountyWins, 0);
        if (ES3.KeyExists(PendingBalance, _bounty))
            CommitBalance(ES3.Load<int>(PendingBalance, _bounty));
    }

    private string FileFor(SaveDataEnums key) => key switch
    {
        SaveDataEnums.Music or SaveDataEnums.GraphicsQuality or SaveDataEnums.Haptics => _options,
        SaveDataEnums.BountySchedule or SaveDataEnums.BountyClaims or SaveDataEnums.BountyWins
            or SaveDataEnums.BountyWeek or SaveDataEnums.BountyWeekWins
            or SaveDataEnums.LegendaryClaim or SaveDataEnums.LegendaryHats => _bounty,
        _ => _campaign
    };

    internal bool Contains(SaveDataEnums key) => ES3.KeyExists(key.ToString(), FileFor(key));
    internal T Load<T>(SaveDataEnums key) => ES3.Load<T>(key.ToString(), FileFor(key), default(T));
    internal void Save<T>(SaveDataEnums key, T value) => ES3.Save(key.ToString(), value, FileFor(key));

    private void Migrate()
    {
        if (!ES3.FileExists(_campaign)) return;
        foreach (string name in ES3.GetKeys(_campaign))
        {
            if (!Enum.TryParse(name, out SaveDataEnums key) || key.ToString() != name || FileFor(key) == _campaign)
                continue;

            // A previous launch may have copied the key and stopped before removing the old copy.
            if (!Contains(key))
            {
                if (key == SaveDataEnums.GraphicsQuality || key == SaveDataEnums.BountySchedule)
                    Save(key, ES3.Load<string>(name, _campaign));
                else
                    Save(key, ES3.Load<int>(name, _campaign));
            }
            ES3.DeleteKey(name, _campaign);
        }
    }

    // Store the absolute balance with the claim. Replaying it after either write is safe.
    internal void CommitBalance(int balance)
    {
        Save(SaveDataEnums.Money, balance);
        ES3.DeleteKey(PendingBalance, _bounty);
    }

    internal void SaveBounty(string schedule, int wins, int hats, int? balance)
    {
        var settings = new ES3Settings(_bounty);
        using var writer = settings.location == ES3.Location.Cache ? null : ES3Writer.Create(settings);
        void Write<T>(string key, T value)
        {
            if (writer == null) ES3.Save(key, value, settings);
            else writer.Write<T>(key, value);
        }
        Write(nameof(SaveDataEnums.BountySchedule), schedule);
        Write(nameof(SaveDataEnums.BountyWins), wins);
        Write(nameof(SaveDataEnums.LegendaryHats), hats);
        if (balance.HasValue) Write(PendingBalance, balance.Value);
        writer?.Save();
    }
}
