using System;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using GitLab2.Models;
using GitLab2.Services;
using Microsoft.Win32;

namespace GitLab2
{
    public partial class MainWindow : Window
    {
        private GameSession? session;
        private CollectableController? collectableController;
        private readonly DispatcherTimer timer = new DispatcherTimer();
        private DateTime lastUpdate;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
            timer.Interval = TimeSpan.FromMilliseconds(100);
            timer.Tick += Timer_Tick;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "JSON (*.json)|*.json",
                Title = "Выберите enemies.json"
            };

            if (dialog.ShowDialog() != true)
            {
                Close();
                return;
            }

            try
            {
                var templates = new EnemyTemplateList();
                templates.LoadFromJson(dialog.FileName);

                if (templates.Enemies.Count == 0)
                    throw new InvalidOperationException("В JSON нет шаблонов противников.");

                session = new GameSession(templates);
                collectableController = new CollectableController(CollectableCanvas, session);
                lastUpdate = DateTime.Now;
                timer.Start();
                UpdateUI();
                txtStatus.Text = "Игра началась. Собирайте бонусные сферы!";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить игру: " + ex.Message);
                Close();
            }
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            if (session == null || collectableController == null) return;

            DateTime now = DateTime.Now;
            double delta = (now - lastUpdate).TotalSeconds;
            lastUpdate = now;

            session.Update(delta);
            collectableController.Update(delta);
            UpdateUI();
        }

        private void UpdateUI()
        {
            if (session?.CurrentEnemy == null) return;

            Enemy enemy = session.CurrentEnemy;
            Player player = session.Player;

            txtEnemyName.Text = enemy.Name;
            txtEnemyHealth.Text = enemy.CurrentHealth.ToString();
            txtEnemyGold.Text = enemy.GoldReward.ToString();
            txtWave.Text = session.Wave.ToString();

            txtPlayerGold.Text = player.Gold.ToString();
            txtPlayerDamage.Text = player.GetCurrentDamage().ToString();
            txtUpgradeLevel.Text = player.UpgradeLevel.ToString();
            txtUpgradeCost.Text = player.UpgradeCost.ToString();
            txtCooldownValue.Text = $"{player.Cooldown.BaseCooldown:0.00} сек.";
            txtCooldownUpgradeCost.Text = player.CooldownUpgradeCost.ToString();

            txtCooldown.Text = player.Cooldown.IsReady
                ? "Перезарядка: готово"
                : $"Перезарядка: {player.Cooldown.Remaining:0.0} сек.";

            txtActiveBonuses.Text = session.GetActiveBonusesText();
            txtEnemyPlaceholder.Visibility = imgEnemy.Source == null
                ? Visibility.Visible : Visibility.Collapsed;

            LoadEnemyIcon(enemy.IconFullPath);
        }

        private void LoadEnemyIcon(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                imgEnemy.Source = null;
                return;
            }

            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(path);
                bitmap.EndInit();
                bitmap.Freeze();
                imgEnemy.Source = bitmap;
            }
            catch
            {
                imgEnemy.Source = null;
            }
        }

        private void ImgEnemy_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (session == null) return;

            if (!session.ClickEnemy())
                txtStatus.Text = "Подождите окончания перезарядки.";
            else
                txtStatus.Text = "Удар нанесён!";

            UpdateUI();
        }

        private void BtnUpgrade_Click(object sender, RoutedEventArgs e)
        {
            if (session == null) return;

            if (!session.Player.TryUpgradeDamage())
                MessageBox.Show("Недостаточно золота для улучшения урона.");

            UpdateUI();
        }

        private void BtnCooldownUpgrade_Click(object sender, RoutedEventArgs e)
        {
            if (session == null) return;

            if (!session.Player.TryUpgradeCooldown())
                MessageBox.Show("Недостаточно золота для улучшения перезарядки.");

            UpdateUI();
        }

        protected override void OnClosed(EventArgs e)
        {
            timer.Stop();
            base.OnClosed(e);
        }
    }
}
