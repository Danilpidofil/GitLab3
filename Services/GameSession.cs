using System;
using System.Collections.Generic;
using System.Linq;
using GitLab2.Models;

namespace GitLab2.Services
{
    public class GameSession
    {
        private readonly List<EnemyTemplate> templates;
        private readonly Random random = new Random();
        private readonly List<TemporaryEffect> activeEffects = new List<TemporaryEffect>();

        public Player Player { get; } = new Player();
        public Enemy? CurrentEnemy { get; private set; }
        public int Wave { get; private set; }

        public GameSession(EnemyTemplateList templateList)
        {
            templates = templateList.Enemies.ToList();
            if (templates.Count == 0)
                throw new InvalidOperationException("Нет шаблонов противников для игры.");
            NormalizeChances();
            SpawnNext();
        }

        private void NormalizeChances()
        {
            double total = templates.Sum(t => t.SpawnChance);
            if (total <= 0)
            {
                double equal = 1.0 / templates.Count;
                foreach (var template in templates) template.SpawnChance = equal;
            }
            else
            {
                foreach (var template in templates) template.SpawnChance /= total;
            }
        }

        public void SpawnNext()
        {
            double roll = random.NextDouble();
            double cumulative = 0;
            EnemyTemplate chosen = templates[templates.Count - 1];
            foreach (var template in templates)
            {
                cumulative += template.SpawnChance;
                if (roll <= cumulative) { chosen = template; break; }
            }
            CurrentEnemy = new Enemy(chosen, Wave);
        }

        public bool ClickEnemy()
        {
            if (CurrentEnemy == null || !Player.Cooldown.IsReady) return false;

            Player.Cooldown.Start(Player.CooldownBonusMultiplier);
            bool killed = CurrentEnemy.TakeDamage(Player.GetCurrentDamage());
            if (killed)
            {
                Player.AddGold(CurrentEnemy.GoldReward);
                Wave++;
                SpawnNext();
            }
            return true;
        }

        public void AddDamageEffect(double multiplier, double duration)
        {
            activeEffects.Add(new TemporaryEffect("Урон x" + multiplier, duration,
                () => Player.DamageBonusMultiplier /= multiplier));
            Player.DamageBonusMultiplier *= multiplier;
        }

        public void AddCooldownEffect(double multiplier, double duration)
        {
            activeEffects.Add(new TemporaryEffect("Скорость клика", duration,
                () => Player.CooldownBonusMultiplier /= multiplier));
            Player.CooldownBonusMultiplier *= multiplier;
        }

        public void AddBonusGold(BigNumber amount) => Player.AddGold(amount);

        public void Update(double delta)
        {
            Player.Cooldown.Update(delta);
            for (int i = activeEffects.Count - 1; i >= 0; i--)
            {
                activeEffects[i].Remaining -= delta;
                if (activeEffects[i].Remaining <= 0)
                {
                    activeEffects[i].OnExpire();
                    activeEffects.RemoveAt(i);
                }
            }
        }

        public string GetActiveBonusesText()
        {
            if (activeEffects.Count == 0) return "Активные бонусы: нет";
            return "Активные бонусы:\n" +
                string.Join("\n", activeEffects.Select(effect =>
                    effect.Name + " — " + Math.Ceiling(effect.Remaining) + " сек."));
        }

        private class TemporaryEffect
        {
            public string Name { get; }
            public double Remaining { get; set; }
            public Action OnExpire { get; }
            public TemporaryEffect(string name, double duration, Action onExpire)
            {
                Name = name;
                Remaining = duration;
                OnExpire = onExpire;
            }
        }
    }
}
