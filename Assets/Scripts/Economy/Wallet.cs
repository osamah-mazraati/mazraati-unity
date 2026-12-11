using System;

namespace Mazraati.Economy
{
    /// <summary>Player money and experience. Plain C# so it is easy to test later.</summary>
    public class Wallet
    {
        public int Coins { get; private set; }
        public int Xp { get; private set; }
        public int Level { get; private set; }

        public event Action Changed;

        public Wallet(int coins, int xp, int level)
        {
            Coins = coins < 0 ? 0 : coins;
            Xp = xp < 0 ? 0 : xp;
            Level = level < 1 ? 1 : level;
        }

        public static int XpForLevel(int level)
        {
            if (level < 1) level = 1;
            return 30 + (level - 1) * 15;
        }

        public int XpToNextLevel
        {
            get { return XpForLevel(Level); }
        }

        public void AddCoins(int amount)
        {
            if (amount == 0) return;
            Coins += amount;
            if (Coins < 0) Coins = 0;
            Raise();
        }

        public bool TrySpend(int amount)
        {
            if (amount <= 0) return true;
            if (Coins < amount) return false;
            Coins -= amount;
            Raise();
            return true;
        }

        /// <summary>Returns true when the player levelled up.</summary>
        public bool AddXp(int amount)
        {
            if (amount <= 0) return false;
            Xp += amount;
            bool levelled = false;
            while (Xp >= XpForLevel(Level))
            {
                Xp -= XpForLevel(Level);
                Level++;
                levelled = true;
            }
            Raise();
            return levelled;
        }

        private void Raise()
        {
            if (Changed != null) Changed();
        }
    }
}
