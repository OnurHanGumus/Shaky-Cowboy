using System;
using UnityEngine;

public sealed class BountyService
{
    private readonly GameSaves _saves;
    private readonly ScoreSignals _score;
    private readonly PlayerSettings _player;
    private BountySchedule _schedule;
    private int _campaignLevel;
    private int _legacyWeek, _legacyWins, _legacyClaim;
    private Progress _progress;
    private struct Progress
    {
        public int wins, hats;
    }

    public BountyContract Active { get; private set; }
    public bool InHunt => Active != null;
    public bool Unlocked => _campaignLevel > 5;
    public int DifficultyLevel => Active.Level;
    public int Cleared => _progress.wins;

    public int BonusPaid { get; private set; }

    internal Func<DateTime> UtcNow { get; set; } = () => DateTime.UtcNow;
    // Day zero of the UTC calendar is Monday.
    private static int WeekOf(DateTime time) => (int)(time.Ticks / TimeSpan.TicksPerDay / 7);
    public DateTime ResetAt => DateTime.MinValue.AddDays((_schedule.Week + 1) * 7);
    public int WeeklyWins => _schedule.Wins;
    public bool CleanupAvailable => _schedule != null && _schedule.CleanupAvailable;
    internal bool ClockBehind => WeekOf(UtcNow()) < _schedule.Week;

    public int Banked => _schedule.Banked;
    internal BountyContract Tracking => _schedule?.Tracking;
    internal bool CanBank => _schedule.CanBank;
    internal bool Unread => _schedule.Unread;
    internal event Action ScheduleChanged;
    internal event Action<BountyContract> KillCredited;
    internal BountyContract PendingNotice() => _schedule.PendingNotice();

    internal void Presented(BountyContract poster)
    {
        _schedule.Presented(poster);
        SaveSchedule();
    }

    internal void ReviewBoard()
    {
        if (!Unread) return;
        _schedule.Review();
        SaveSchedule();
    }
    public bool HasHat(int index) => (_progress.hats & (1 << index)) != 0;

    public BountyService(GameSaves saves, ScoreSignals score, PlayerSettings player)
    {
        _saves = saves;
        _score = score;
        _player = player;
        int Read(SaveDataEnums key) => saves.Load<int>(key);
        _campaignLevel = Read(SaveDataEnums.Level);
        _progress.wins = Read(SaveDataEnums.BountyWins);
        _progress.hats = Read(SaveDataEnums.LegendaryHats);

        string json = saves.Load<string>(SaveDataEnums.BountySchedule);
        if (!string.IsNullOrEmpty(json))
        {
            _schedule = JsonUtility.FromJson<BountySchedule>(json);
            return;
        }

        _legacyWeek = Read(SaveDataEnums.BountyWeek);
        _legacyWins = Read(SaveDataEnums.BountyWeekWins);
        _legacyClaim = Read(SaveDataEnums.LegendaryClaim);
        // The first board stored only the last paid day and three daily claim bits.
        int claims = Read(SaveDataEnums.BountyClaims);
        if (_legacyWeek == 0 && claims > 0)
        {
            _legacyWeek = (claims >> 3) / 7;
            for (int i = 0; i < BountyContract.Count; ++i)
            {
                if ((claims & (1 << i)) == 0) continue;
                _legacyWins++;
            }
        }
    }

    // Campaign start, the board timer and the kill path all use the same calendar.
    // Keep an in-flight fight attached to its original week until its reward is settled.
    internal bool Refresh() => UpdateWeek(false);

    private bool UpdateWeek(bool creditKill)
    {
        if (InHunt) return false;
        var now = UtcNow();
        int week = WeekOf(now);
        bool first = _schedule == null;
        bool changed = first || week > _schedule.Week;
        if (changed)
        {
            // Commit against the outgoing week first. A restart between commits sees a paid chest.
            if (CleanupAvailable) PayCleanup();
            bool previousWeekKnown = _legacyWeek == week - 1 || _legacyClaim == week - 1;
            int previous = first ? (previousWeekKnown ? (week - 1) % 3 : -1) : _schedule.LastLegend;
            _schedule = new BountySchedule(week, Guid.NewGuid().GetHashCode(), previous,
                first && _legacyWeek == week && _legacyWins >= 3, first && _legacyClaim == week);
        }
        if (Unlocked && _schedule.Reveal(now, Mathf.Min(_campaignLevel, 100), _player)) changed = true;
        var credited = creditKill ? Tracking : null;
        bool added = creditKill && _schedule.AddKill();
        if (first) SaveProgress(_progress, _schedule, null);
        else if (changed || added) SaveSchedule();
        if (changed) ScheduleChanged?.Invoke();
        if (added) KillCredited?.Invoke(credited);
        return changed;
    }

    internal void CampaignStarted()
    {
        if (!InHunt && Unlocked) Refresh();
    }

    internal void CampaignUnlocked(int highest)
    {
        _campaignLevel = highest;
        if (highest == 6) Refresh();
    }

    internal void RecordKill()
    {
        if (InHunt || !Unlocked) return;
        UpdateWeek(true);
    }

    private void SaveSchedule() => _saves.Save(SaveDataEnums.BountySchedule, JsonUtility.ToJson(_schedule));

    public BountyContract Offer(int slot) => _schedule[slot];
    public int GangKills(BountyContract offer) => _schedule.Progress(offer);
    public PosterState State(BountyContract offer) => Current(offer) ? _schedule.State(offer) : PosterState.Expired;
    public bool Claimed(BountyContract offer) => _schedule.State(offer) == PosterState.Eliminated;
    // Moving the device clock back never reopens a past week or hides a revealed poster.
    public bool Current(BountyContract offer) => offer != null && _schedule != null &&
        offer == _schedule[offer.Slot] && WeekOf(UtcNow()) <= offer.Week;

    public bool Begin(BountyContract offer)
    {
        if (InHunt || !Unlocked) return false;
        Refresh();
        if (State(offer) != PosterState.Ready) return false;
        Active = offer;
        return true;
    }

    public void Leave() => Active = null;

    public void Complete(bool objectiveMet)
    {
        if (!InHunt || Claimed(Active)) return;
        var next = _progress;
        BonusPaid = objectiveMet ? Active.Bonus : 0;
        if (Active.Legendary) next.hats |= 1 << Active.HatIndex;
        next.wins++;

        Pay(next, Active.Reward + BonusPaid, 1 << Active.Slot);
    }

    internal bool ClaimCleanup()
    {
        if (InHunt || !CleanupAvailable) return false;
        PayCleanup();
        return true;
    }

    private void PayCleanup()
    {
        Pay(_progress, BountyContract.CleanupCoins, BountySchedule.CleanupBit);
    }

    private void Pay(Progress next, int coins, int flag)
    {
        int balance = _score.onGetMoney() + coins;
        int original = _schedule.PaidMask;
        _schedule.PaidMask |= flag;
        try { SaveProgress(next, _schedule, balance); }
        catch
        {
            _schedule.PaidMask = original;
            throw;
        }
        _progress = next;
        _saves.CommitBalance(balance);
        _score.onBalanceSaved?.Invoke(balance);
    }

    private void SaveProgress(Progress next, BountySchedule schedule, int? balance) =>
        _saves.SaveBounty(JsonUtility.ToJson(schedule), next.wins, next.hats, balance);
}
