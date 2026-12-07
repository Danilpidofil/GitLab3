namespace GitLab2.Models
{
    public class Enemy
    {
        public string Name { get; private set; }
        public BigNumber CurrentHealth { get; private set; }
        public BigNumber MaxHealth { get; private set; }
        public BigNumber GoldReward { get; private set; }
        public string IconFullPath { get; private set; }

        public Enemy(EnemyTemplate template, int wave)
        {
            Name = template.Name;
            IconFullPath = template.IconFullPath;

            double healthScale = template.HealthModifier * (1 + 0.1 * wave);
            MaxHealth = new BigNumber(template.BaseHealth.ToString()) * healthScale;
            CurrentHealth = MaxHealth;

            double goldScale = template.GoldModifier * (1 + 0.05 * wave);
            GoldReward = new BigNumber(template.BaseGold.ToString()) * goldScale;
        }

        public bool TakeDamage(BigNumber damage)
        {
            if (damage >= CurrentHealth)
            {
                CurrentHealth = new BigNumber("0");
                return true;
            }

            CurrentHealth -= damage;
            return false;
        }
    }
}
