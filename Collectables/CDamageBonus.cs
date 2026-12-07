using System.Windows;
using System.Windows.Media;
using GitLab2.Services;

namespace GitLab2.Collectables
{
    // Временно увеличивает урон игрока.
    public class CDamageBonus : CCollectable
    {
        public CDamageBonus(Point position, double size, double lifetime)
            : base(position, size, lifetime, Brushes.MediumPurple)
        {
        }

        public override bool OnClick(GameSession session, Point mousePosition)
        {
            if (!IsMouseOnObject(mousePosition)) return false;
            session.AddDamageEffect(2.0, 10.0);
            return true;
        }
    }
}
