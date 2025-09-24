using System;
using SplashKitSDK;

//DONE: Add weapon swing for melee
//DONE: Create weapon base class and project subclass/base class
//DONE: Add throwing knife projectile
//DONE: Add enemy superclass
//DONE: Add enemy subtypes
//DONE: Add Slime
//DONE: Add Minotaur
//DONE: Add Bat
//DONE: Add Goblin Mage
//DONE: Add Bitmap collision detection
//DONE: Add lives
//DONE: Add enemy health
//DONE: Add player health
//DONE: Add map

namespace TheGoodKnight
{
  public class TheGoodKnight
  {
    private Player _Player;
    private Window _GameWindow;
    private WaveManager _Waves; // WAVE RELATED
    private Map _Map;
    private List<Enemy> _Enemies = new List<Enemy>();
    private List<Projectile> _Projectiles = new List<Projectile>();
    private Bitmap _Heart = new Bitmap("heart", "TheGoodKnight/Resources/Sprites/heart.png");
    public bool Quit { get { return _Player.Quit; } }

    public TheGoodKnight(Window gameWindow)
    {
      _GameWindow = gameWindow;
      _Player = new Player(gameWindow);
      _Waves = new WaveManager(_GameWindow, _Player, _Enemies); // WAVE RELATED
      _Map = new Map(gameWindow, 2.0); // 16px tiles scaled to 32px

      // Load custom font
      if (!SplashKit.HasFont("PixelFont")) SplashKit.LoadFont("PixelFont", "TheGoodKnight/Resources/Fonts/fs-pixel-sans-unicode-regular.ttf");
    }
    public void Draw()
    {
      _GameWindow.Clear(Color.White);
      _Map.Draw(_GameWindow);

      // If player is dead, draw Game Over overlay and return
      if (_Player.Lives == 0)
      {
        DisplayGameOver();
        _GameWindow.Refresh();
        return;
      }

      _Player.Draw();
      DrawLives();
      foreach (Enemy enemy in _Enemies) { enemy.Draw(); } // Draw each enemy
      foreach (Projectile projectile in _Projectiles) { projectile.Draw(); } // Draw each projectile

      _Waves.DrawUI(); // WAVE RELATED

      _GameWindow.Refresh();
    }

    public void Update()
    {

      while (_Player.Lives == 0)
      {
        if (SplashKit.KeyTyped(KeyCode.ReturnKey)) ResetGame();
        return; // Stop the rest of the update
      }

      _Waves.Update();
      UpdateEnemies();
      UpdateProjectiles();
      CheckEnemyCollisions();
      CheckProjectileCollisions();
    }

    public void HandleInput()
    {
      _Player.HandleInput();
      _Player.StayOnWindow(_GameWindow);

      // Handle mouse clicks to AddBullet()
      if (SplashKit.MouseClicked(MouseButton.LeftButton)) { _Projectiles.Add(AddThrowingKnife()); }
    }

    private void UpdateEnemies()
    {
      foreach (Enemy enemy in _Enemies)
      {
        if (enemy is GoblinMage mage) mage.Update(_Player, _Projectiles);
        else enemy.Update(_Player);
        enemy.StayOnWindow(_GameWindow);
      }

      // if (SplashKit.Rnd() < 0.02) _Enemies.Add(RandomEnemy()); // Controls spawn rate of enemies - 1.00 = 100% chance every frame
    }

    private void CheckEnemyCollisions()
    {
      List<Enemy> UnwantedEnemies = new List<Enemy>();

      foreach (Enemy enemy in _Enemies) // Loop through enemies
      {
        if (_Player.CollidesWith(enemy))
        {
          _Player.TakesDamageFrom(enemy); // Player loses a life
          if (_Player.CurrentHealth <= 0) _Player.LoseOneLife();
          UnwantedEnemies.Add(enemy); // Add to UnwantedEnemies
        }

        if (enemy.IsOffScreen(_GameWindow)) { UnwantedEnemies.Add(enemy); } // Add to UnwantedEnemies
      }

      foreach (Enemy enemy in UnwantedEnemies) { _Enemies.Remove(enemy); } // Remove UnwantedEnemies from _Enemies
    }

    private void UpdateProjectiles()
    {
      foreach (Projectile projectile in _Projectiles) projectile.Update();
    }

    private Projectile AddThrowingKnife()
    {
      Point2D mousePosition = SplashKit.MousePosition();
      return new ThrowingKnife(_Player, mousePosition, "enemy");
    }

    private void CheckProjectileCollisions()
    {
      List<Projectile> unwantedProjectiles = new List<Projectile>();
      List<Enemy> unwantedEnemies = new List<Enemy>();

      foreach (Projectile projectile in _Projectiles)
      {
        if (projectile.TargetType == "enemy")
        {
          foreach (Enemy enemy in _Enemies)
          {
            if (enemy.GetsHitBy(projectile))
            {
              // IncreaseScoreBy(2);
              enemy.TakesDamageFrom(projectile);
              unwantedProjectiles.Add(projectile);

              if (enemy.CurrentHealth <= 0)
              {
                if (enemy is Slime slime)
                {
                  // Spawn two SmallSlimes. One either side of the parent slime
                  _Enemies.Add(new SmallSlime(_GameWindow, _Player, slime.X - 20, slime.Y));
                  _Enemies.Add(new SmallSlime(_GameWindow, _Player, slime.X + 20, slime.Y));
                }
                unwantedEnemies.Add(enemy);
              }

              break;
            }
          }
        }
        else if (projectile.TargetType == "player")
        {
          if (_Player.GetsHitBy(projectile))
          {
            _Player.TakesDamageFrom(projectile);
            unwantedProjectiles.Add(projectile);
            if (_Player.CurrentHealth <= 0) _Player.LoseOneLife();
          }
        }

        if (projectile.IsOffScreen(_GameWindow)) { unwantedProjectiles.Add(projectile); } // Remove UnwantedProjectiles from _Projectiles
      }

      foreach (Projectile projectile in unwantedProjectiles) { _Projectiles.Remove(projectile); } // Remove UnwantedProjectiles from _Projectiles
      foreach (Enemy enemy in unwantedEnemies) { _Enemies.Remove(enemy); } // Remove UnwantedEnemies from _Enemies
    }

    private void DrawLives()
    {
      int x = 30;
      int y = 35;

      // SplashKit.FillRectangle(Color.White, 20, 10, 90, 50); // White background
      SplashKit.DrawBitmap(_Heart, x, y);
      SplashKit.DrawText($"x ", Color.White, "PixelFont", 38, (x + _Heart.Width + 5), 27);
      SplashKit.DrawText($"{_Player.Lives}", Color.White, "PixelFont", 48, (x + _Heart.Width + 25), 23);
    }

    private void DisplayGameOver()
    {
      int centerX = _GameWindow.Width / 2;
      int startY = 50;
      int lineSpacing = 50;


      SplashKit.DrawText("GAME OVER", Color.Red, "PixelFont", 64, centerX - 120, startY);
      SplashKit.DrawText($"Wave: {_Waves.CurrentWave}", Color.White, "PixelFont", 40, centerX - 70, startY + lineSpacing);
      SplashKit.DrawText("Press enter to restart", Color.White, "PixelFont", 40, centerX - 160, startY + 2 * lineSpacing);

    }

    private void ResetGame()
    {
      _Player.ResetLives();
      _Enemies.Clear();
      _Projectiles.Clear();
      _Waves.Reset();
    }

  }
}
