namespace GitLab2.Models
{
    // Отдельный класс отвечает только за отсчёт времени между кликами.
    public class CooldownTimer
    {
        private double remaining;

        public double BaseCooldown { get; private set; }
        public double Remaining => remaining;
        public bool IsReady => remaining <= 0;

        public CooldownTimer(double baseCooldown)
        {
            BaseCooldown = baseCooldown;
            remaining = 0;
        }

        public void Start(double multiplier = 1.0)
        {
            remaining = BaseCooldown * multiplier;
        }

        public void Update(double delta)
        {
            if (remaining > 0)
                remaining -= delta;

            if (remaining < 0)
                remaining = 0;
        }

        public void ReduceBaseCooldown(double amount)
        {
            BaseCooldown -= amount;
            if (BaseCooldown < 0.2)
                BaseCooldown = 0.2;
        }
    }
}
