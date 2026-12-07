using System.Windows;
using System.Windows.Media;
using GitLab2.Services;

namespace GitLab2.Collectables
{
    // Временно ускоряет возможность наносить следующие удары.
    public class CCooldownBonus : CCollectable
    {
        public CCooldownBonus(Point position, double size, double lifetime)
            : base(position, size, lifetime, Brushes.DeepSkyBlue)
        {
        }

        public override bool OnClick(GameSession session, Point mousePosition)
        {
            if (!IsMouseOnObject(mousePosition)) return false;
            session.AddCooldownEffect(2.0, 10.0);
            return true;
        }
    }
}
