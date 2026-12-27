using System;

public enum Outlaw { Dan, Hank, Tom, Widow, Ghost, Diablo, Undertaker, Quinn }

public enum PosterState { Unknown, Ready, Eliminated, Expired }

[Serializable]
public sealed class BountyContract
{
    public const int Count = 3;
    [UnityEngine.SerializeField] private int week, slot, location, arrivalMinute, level;
    [UnityEngine.SerializeField] private Outlaw target;

    public int Week => week;
    public int Slot => slot;
    public int Location => location;
    public int Level => level;
    public int Reward => Coins[slot];
    public Outlaw Target => target;
    public DateTime Arrives => DateTime.MinValue.AddDays(7 * week).AddMinutes(arrivalMinute);
    public bool Legendary => slot == Count - 1;
    public int HatIndex => (int)target - (int)Outlaw.Diablo;
    public string Name => Names[(int)target];
    public string Gang => Gangs[(int)target];
    public string Window => Windows[slot];
    public string Difficulty => Difficulties[slot];
    public float HealthScale => Health[slot];
    internal static readonly string[] Names = { "Deadeye Dan", "Iron Hank", "Two-Shot Tom", "Black Widow",
        "Ghost Rider", "El Diablo", "The Undertaker", "Quickdraw Quinn" };
    private static readonly string[] Gangs = { "Black Spurs", "Iron Brotherhood", "Red Vipers", "Widow's Web",
        "Pale Riders", "Devil's Hand", "Grave Diggers", "Dust Devils" };
    private static readonly string[] Difficulties = { "NORMAL", "DANGEROUS", "LEGENDARY" };
    private static readonly string[] Windows = { "Monday", "Tuesday - Wednesday", "Thursday - Friday" };
    // Old saves include a rolled reward. Unpaid posters now use the same table as new ones.
    private static readonly int[] Coins = { 2000, 3500, 6000 };
    public const int CleanupCoins = 1500;
    private static readonly float[] Health = { 1.25f, 1.6f, 2.5f };

    internal BountyContract(int week, int slot, Outlaw target, System.Random random)
    {
        this.week = week;
        this.slot = slot;
        this.target = target;
        // Nonoverlapping UTC windows. The last notice always arrives before Friday 18:00.
        const int day = 1440;
        arrivalMinute = slot switch
        {
            0 => random.Next(day),
            1 => random.Next(day, 3 * day),
            _ => random.Next(3 * day, 4 * day + 18 * 60)
        };
        location = target switch
        {
            Outlaw.Diablo => 10, Outlaw.Undertaker => 5, Outlaw.Quinn => 7, _ => random.Next(1, 11)
        };
    }

    internal void Reveal(int campaignLevel)
    {
        // Freeze the difficulty so upgrading before a hunt helps.
        level = campaignLevel;
    }
}
