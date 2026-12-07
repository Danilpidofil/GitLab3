using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using GitLab2.Collectables;

namespace GitLab2.Services
{
    // Контроллер хранит разные виды сфер через общий базовый тип.
    public class CollectableController
    {
        private readonly List<CCollectable> objects = new List<CCollectable>();
        private readonly Canvas scene;
        private readonly GameSession session;
        private readonly Random random = new Random();
        private double spawnTimer;
        private const double SpawnInterval = 2.5;

        public CollectableController(Canvas scene, GameSession session)
        {
            this.scene = scene;
            this.session = session;
        }

        public void Update(double delta)
        {
            spawnTimer += delta;
            if (spawnTimer >= SpawnInterval)
            {
                spawnTimer = 0;
                SpawnObject();
            }

            for (int i = objects.Count - 1; i >= 0; i--)
            {
                CCollectable item = objects[i];
                item.UpdateLifetime(delta);
                if (item.IsExpired)
                    RemoveObject(i);
            }
        }

        private void SpawnObject()
        {
            double maxX = Math.Max(0, scene.ActualWidth - 28);
            double maxY = Math.Max(0, scene.ActualHeight - 28);
            var position = new Point(random.NextDouble() * maxX, random.NextDouble() * maxY);

            CCollectable item;
            int type = random.Next(3);
            if (type == 0)
                item = new CPointGiver(position, 26, 7);
            else if (type == 1)
                item = new CDamageBonus(position, 26, 7);
            else
                item = new CCooldownBonus(position, 26, 7);

            objects.Add(item);
            scene.Children.Add(item.Visual);
            item.Visual.MouseLeftButtonDown += Collectable_MouseLeftButtonDown;
        }

        private void Collectable_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is not UIElement element) return;

            Point mousePosition = e.GetPosition(scene);
            for (int i = objects.Count - 1; i >= 0; i--)
            {
                CCollectable item = objects[i];
                if (item.Visual != element) continue;

                // Полиморфизм: вызывается override конкретного класса сферы.
                if (item.OnClick(session, mousePosition))
                    RemoveObject(i);

                e.Handled = true;
                return;
            }
        }

        private void RemoveObject(int index)
        {
            scene.Children.Remove(objects[index].Visual);
            objects.RemoveAt(index);
        }
    }
}
