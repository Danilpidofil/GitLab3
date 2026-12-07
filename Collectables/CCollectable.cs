using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using GitLab2.Services;

namespace GitLab2.Collectables
{
    // Общая часть всех сфер. Нельзя создать CCollectable напрямую:
    // каждый конкретный тип обязан описать собственную реакцию на клик.
    public abstract class CCollectable
    {
        protected Point Position { get; }
        protected double Size { get; }
        protected double Lifetime { get; set; }
        protected Ellipse Sprite { get; }

        public UIElement Visual => Sprite;
        public bool IsExpired => Lifetime <= 0;

        protected CCollectable(Point position, double size, double lifetime, Brush color)
        {
            Position = position;
            Size = size;
            Lifetime = lifetime;

            Sprite = new Ellipse
            {
                Width = size,
                Height = size,
                Fill = color,
                Stroke = Brushes.Black,
                StrokeThickness = 1.5,
                Cursor = System.Windows.Input.Cursors.Hand
            };
            Canvas.SetLeft(Sprite, position.X);
            Canvas.SetTop(Sprite, position.Y);
        }

        public bool IsMouseOnObject(Point mousePosition)
        {
            double centerX = Position.X + Size / 2;
            double centerY = Position.Y + Size / 2;
            double dx = mousePosition.X - centerX;
            double dy = mousePosition.Y - centerY;
            return dx * dx + dy * dy <= Size * Size / 4;
        }

        public void UpdateLifetime(double delta)
        {
            Lifetime -= delta;
        }

        public abstract bool OnClick(GameSession session, Point mousePosition);
    }
}
