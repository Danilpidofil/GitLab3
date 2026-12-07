namespace GitLab2.Models
{
    public class Player
    {
        public BigNumber Gold { get; private set; } = new BigNumber("0");
        public BigNumber Damage { get; private set; } = new BigNumber("1");
        public int UpgradeLevel { get; private set; } = 1;
        public BigNumber UpgradeCost { get; private set; } = new BigNumber("100");
        public BigNumber CooldownUpgradeCost { get; private set; } = new BigNumber("75");
        public CooldownTimer Cooldown { get; } = new CooldownTimer(1.0);

        private const double DamageModifier = 1.2;
        private const double CostModifier = 1.2;

        public double DamageBonusMultiplier { get; set; } = 1.0;
        public double CooldownBonusMultiplier { get; set; } = 1.0;

        public BigNumber GetCurrentDamage() => Damage * DamageBonusMultiplier;

        public bool TryUpgradeDamage()
        {
            if (Gold < UpgradeCost) return false;

            Gold -= UpgradeCost;
            Damage = Damage * DamageModifier;
            UpgradeLevel++;
            UpgradeCost = UpgradeCost * (CostModifier * UpgradeLevel);
            return true;
        }

        public bool TryUpgradeCooldown()
        {
            if (Gold < CooldownUpgradeCost) return false;

            Gold -= CooldownUpgradeCost;
            Cooldown.ReduceBaseCooldown(0.1);
            CooldownUpgradeCost = CooldownUpgradeCost * 2;
            return true;
        }

        public void AddGold(BigNumber amount)
        {
            Gold += amount;
        }
    }
}
