using System.Windows;
using System.Windows.Media;
using GitLab2.Models;
using GitLab2.Services;

namespace GitLab2.Collectables
{
    // Обычная сфера: начисляет небольшое количество золота.
    public class CPointGiver : CCollectable
    {
        private readonly BigNumber reward = new BigNumber("10");

        public CPointGiver(Point position, double size, double lifetime)
            : base(position, size, lifetime, Brushes.Gold)
        {
        }

        public override bool OnClick(GameSession session, Point mousePosition)
        {
            if (!IsMouseOnObject(mousePosition)) return false;
            session.AddBonusGold(reward);
            return true;
        }
    }
}
