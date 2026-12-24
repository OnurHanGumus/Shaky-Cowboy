using System;
using UnityEngine;

[Serializable]
internal sealed class BountySchedule
{
    [SerializeField] private BountyContract[] posters;
    [SerializeField] private int paid;
    [SerializeField] private int shown, reviewed;
    [SerializeField] private bool legacyLegend;
    internal BountyContract this[int slot] => posters[slot];
    internal int Week => posters[0].Week;
    internal int LastLegend => posters[2].HatIndex;
    internal int Wins => (paid & 1) + ((paid >> 1) & 1) + ((paid >> 2) & 1);
    // The first three bits belong to the posters. Earlier saves have the fourth bit clear.
    internal const int CleanupBit = 1 << BountyContract.Count;
    internal bool CleanupAvailable => Wins == BountyContract.Count && (paid & CleanupBit) == 0;

    internal BountyContract PendingNotice()
    {
        foreach (var poster in posters)
        {
            if (State(poster) == PosterState.Ready && (shown & (1 << poster.Slot)) == 0)
                return poster;
        }
        return null;
    }

    internal void Presented(BountyContract poster) => shown |= 1 << poster.Slot;

    private int VisibleMask
    {
        get
        {
            int mask = 0;
            foreach (var poster in posters)
                if (poster.Level > 0) mask |= 1 << poster.Slot;
            return mask;
        }
    }

    internal bool Unread => (VisibleMask & ~(reviewed | paid)) != 0;
    internal void Review() => reviewed |= VisibleMask;
    internal int PaidMask { get => paid; set => paid = value; }

    internal BountySchedule(int week, int seed, int previousLegend, bool carry = false, bool alreadyPaid = false)
    {
        var random = new System.Random(seed);
        int first = random.Next(5);
        int second = (first + 1 + random.Next(4)) % 5;
        int legend = previousLegend < 0 ? random.Next(3) : (previousLegend + 1 + random.Next(2)) % 3;
        // Honor a legendary fight already earned in the outgoing daily board.
        legacyLegend = carry || alreadyPaid;
        if (legacyLegend) legend = week % 3;
        posters = new[] {
            new BountyContract(week, 0, (Outlaw)first, random),
            new BountyContract(week, 1, (Outlaw)second, random),
            new BountyContract(week, 2, (Outlaw)((int)Outlaw.Diablo + legend), random)
        };
        if (alreadyPaid) paid = 1 << 2;
    }

    internal bool Reveal(DateTime now, int level, PlayerSettings player)
    {
        bool changed = false;
        foreach (var poster in posters)
        {
            if (poster.Level > 0 || (now < poster.Arrives && !(poster.Legendary && legacyLegend))) continue;
            poster.Reveal(level, player);
            changed = true;
        }
        return changed;
    }

    internal PosterState State(BountyContract offer)
    {
        if (offer != posters[offer.Slot]) return PosterState.Expired;
        if ((paid & (1 << offer.Slot)) != 0) return PosterState.Eliminated;
        return offer.Level > 0 ? PosterState.Ready : PosterState.Unknown;
    }
}
