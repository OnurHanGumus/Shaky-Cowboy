#if UNITY_EDITOR
using System;
using System.IO;
using UnityEngine;

// Runs the real ES3 disk path on disposable saves, without loading a scene or changing player data.
public static class BountyChecks
{
    private static void Require(bool condition, string scenario)
    {
        if (!condition) throw new InvalidOperationException("Bounty check failed: " + scenario);
    }

    [UnityEditor.MenuItem("Tools/Shaky Cowboy/Check Weekly Bounties")]
    public static void Run()
    {
        Require(!Application.isPlaying && new ES3Settings().location == ES3.Location.File, "run in Edit Mode with file storage");
        string root = Path.GetFullPath(Path.Combine("Temp", "BountyChecks-" + Guid.NewGuid().ToString("N")));
        Directory.CreateDirectory(root);
        var player = Resources.Load<PlayerSettings>("Data/MetaData/PlayerDefaultSettings");
        Require(player != null, "default loadout");
        try
        {
            Windows();
            int index = 0;
            foreach (string order in new[] { "012", "021", "102", "120", "201", "210" })
                PlayWeek(Path.Combine(root, order), player, order, index++);
            Recovery(Path.Combine(root, "recovery"));
            Debug.Log("Weekly bounties passed 500 schedules, six hunt orders, migration, recovery and calendar checks.");
        }
        finally
        {
            // Only remove the three known save files generated within this run.
            foreach (string folder in Directory.GetDirectories(root))
            {
                foreach (string file in new[] { "SaveFile.es3", "GameOptions.es3", "Bounty.es3" })
                    File.Delete(Path.Combine(folder, file));
                Directory.Delete(folder);
            }
            Directory.Delete(root);
        }
    }

    private static void Windows()
    {
        int previous = -1;
        int goals = 0;
        for (int i = 0; i < 500; i++)
        {
            int week = 105000 + i;
            var board = new BountySchedule(week, i, previous);
            Require(board.LastLegend != previous && board[0].Target != board[1].Target, "rotation");
            previous = board.LastLegend;
            var start = DateTime.MinValue.AddDays(week * 7);
            for (int slot = 0; slot < 3; slot++)
            {
                var offer = board[slot];
                double day = (offer.Arrives - start).TotalDays;
                Require(day >= (slot == 0 ? 0 : slot*2-1) && day < (slot == 2 ? 4.75 : slot*2+1), "arrival");
                Require(offer.GangSize >= 8 + 4*slot && offer.GangSize <= 12 + 4*slot, "quota");
                goals |= 1 << (int)offer.Goal;
            }
        }
        Require(goals == 63, "six objectives");
    }

    private static void PlayWeek(string folder, PlayerSettings player, string order, int test)
    {
        const int week = 105600;
        var monday = DateTime.MinValue.AddDays(week * 7);
        var now = monday;
        string main = Path.Combine(folder, "SaveFile.es3");
        ES3.Save("Level", 12, main);
        ES3.Save("HealthUpgrade", 2, main);
        ES3.Save("Money", 321, main);
        ES3.Save("Music", 0, main);
        ES3.Save("GraphicsQuality", "Medium", main);
        ES3.Save("LegendaryHats", 1, main);
        var seed = new BountySchedule(week, test + 100, -1);
        string old = JsonUtility.ToJson(seed).Replace("\"slot\":", "\"reward\":525,\"slot\":");
        ES3.Save("BountySchedule", old, main);

        int wallet = 0;
        BountyService Load()
        {
            var files = new GameSaves(folder);
            wallet = files.Load<int>(SaveDataEnums.Money);
            var score = new ScoreSignals { onGetMoney = () => wallet, onBalanceSaved = value => wallet = value };
            var service = new BountyService(files, score, player) { UtcNow = () => now };
            service.Refresh();
            return service;
        }

        var b = Load();
        Require(!b.ClaimCleanup() && b.HasHat(0), "starting save");
        Require(!ES3.KeyExists("BountySchedule", main) && ES3.Load<int>("Music", Path.Combine(folder,"GameOptions.es3")) == 0, "split migration");
        Require(b.Offer(0).Reward == 2000 && b.Offer(1).Reward == 3500 && b.Offer(2).Reward == 6000, "migrated values");
        for (int i = 0; i < seed[0].GangSize+1; i++) b.RecordKill();
        b = Load();
        Require(b.Banked == seed[0].GangSize+1 && !b.Begin(b.Offer(0)), "bank before reveal and reload");
        now = seed[0].Arrives;
        b.Refresh();
        Require(b.Banked == 1 && b.State(b.Offer(0)) == PosterState.Ready, "first reveal");
        now = monday.AddDays(6);
        b.Refresh();
        Require(b.GangKills(b.Offer(1)) == 1 && b.Banked == 0, "missed days");
        for (int i = 0; i < 46; i++) b.RecordKill();
        int coins = 321;
        for (int i = 0; i < order.Length; ++i)
        {
            var offer = b.Offer(order[i]-'0');
            Require(!b.ClaimCleanup() && b.Begin(offer), "start " + order);
            b.Leave();
            Require(b.Begin(offer), "retry");
            b.RecordKill();
            if (test == 5 && i == 2)
            {
                now = monday.AddDays(7);
                Require(!b.Refresh() && b.InHunt, "rollover during duel");
            }
            bool bonus = test == 3;
            b.Complete(bonus);
            b.Complete(bonus);
            coins += offer.Reward + (bonus ? offer.Bonus : 0);
            Require(wallet == coins && b.WeeklyWins == i+1, "single payment");
            b.Leave();
            if (i < 2)
            {
                b = Load();
                Require(!b.Begin(b.Offer(offer.Slot)) && !b.ClaimCleanup(), "paid after restart");
            }
        }

        Require(b.CleanupAvailable && (test == 3 || coins == 11821), "cleanup unlocked");
        if (test < 3)
        {
            b = Load();
            Require(b.ClaimCleanup() && !b.ClaimCleanup(), "manual chest");
            b = Load();
            Require(!b.ClaimCleanup(), "paid once");
        }
        now = monday.AddDays(test == 4 ? 35 : 7);
        b = Load();
        Require(b.WeeklyWins == 0 && b.Banked == 0 && wallet == coins+1500, "reset or automatic chest");
        Require(b.Cleared == 3 && b.HasHat(seed.LastLegend) && b.HasHat(0), "trophies and wins");
        var next = b.Offer(0);
        now = monday.AddDays(6);
        b.Refresh();
        Require(b.ClockBehind && b.Current(next) && b.WeeklyWins == 0 && !b.ClaimCleanup(), "backward clock");
        now = monday.AddDays(42);
        b = Load();
        Require(wallet == coins+1500 && !b.ClaimCleanup(), "no duplicate or missed-week windfalls");
        Require(ES3.Load<int>("Level", main) == 12 && ES3.Load<int>("HealthUpgrade", main) == 2, "campaign preservation");
    }

    private static void Recovery(string folder)
    {
        var saves = new GameSaves(folder);
        var week = new BountySchedule(105600, 11, -1) { PaidMask = 7 | BountySchedule.CleanupBit };
        foreach (int balance in new[] { 1500, 3000 })
        {
            saves.SaveBounty(JsonUtility.ToJson(week), 3, 1, balance);
            if (balance == 3000) saves.Save(SaveDataEnums.Money, balance);
            var restored = new GameSaves(folder);
            Require(restored.Load<int>(SaveDataEnums.Money) == balance &&
                !JsonUtility.FromJson<BountySchedule>(restored.Load<string>(SaveDataEnums.BountySchedule)).CleanupAvailable,
                "interrupted payout");
            restored.Save(SaveDataEnums.Money, 25);
            Require(new GameSaves(folder).Load<int>(SaveDataEnums.Money) == 25, "later purchase");
        }
    }
}
#endif
