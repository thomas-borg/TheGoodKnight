using System;
using SplashKitSDK;

namespace TheGoodKnight {
  public abstract class Enemy : IStats
  {
    protected Bitmap _EnemyBitmap;
    public double X { get; protected set; }
    public double Y { get; protected set; }
    protected Vector2D Velocity { get; set; }
    public int Width { get; set; } // Read Bitmap .Width
    public int Height { get; set; } // Read Bitmap .Height
    public abstract int Damage { get; }
    public abstract double Speed { get; }
    public virtual int MaxHealth { get; }
    public int CurrentHealth { get; private set; }
    public virtual Circle Hitbox { get { return SplashKit.CircleAt(X + Width / 2, Y + Height / 2, (Width / 2) * 0.8); } }

    public Enemy(Window gameWindow, Player player, Bitmap enemyBitmap)
    {
      _EnemyBitmap = enemyBitmap;
      Width = _EnemyBitmap.Width;
      Height = _EnemyBitmap.Height;
      CurrentHealth = MaxHealth;

      double safeDistance = 100; // Set safe distance (pixels)

      // Choose a random enemy position - But loop until it's a safeDistance from the player
      do
      {
        X = SplashKit.Rnd(gameWindow.Width - Width);
        Y = SplashKit.Rnd(gameWindow.Height - Height);
      }
      while (
        Math.Abs(X - player.X) < safeDistance && // X is less than a safe distance
        Math.Abs(Y - player.Y) < safeDistance); // Y is less than a safe distance
    }

    // Default movement behaviour and speed for all enemies, can be overriden in child class
    protected virtual void SetVelocity(Player player)
    {
      Point2D startingPoint = new Point2D() { X = X, Y = Y }; // Starting point = Enemy position
      Point2D targetPoint = new Point2D() { X = player.X, Y = player.Y }; // Target = Current player position

      // Calculate direction
      Vector2D direction;
      direction = SplashKit.UnitVector(SplashKit.VectorPointToPoint(startingPoint, targetPoint));

      // Then use direction and speed to determine the velocity
      Velocity = SplashKit.VectorMultiply(direction, Speed);
    }

    public void Draw()
    {
      SplashKit.DrawBitmap(_EnemyBitmap, X, Y); // Draw enemy to window using X and Y coordinates
      DrawHealth();
    }

    protected virtual void DrawHealth()
    {
      double totalWidth = MaxHealth / 2;
      double currentWidth = CurrentHealth / 2;
      double barHeight = 6;
      double barX = X + (Width / 2) - (totalWidth / 2);
      double barY = Y + Height + 5;

      SplashKit.DrawRectangle(Color.Black, barX, barY, totalWidth, barHeight); // Draw health bar

      if (CurrentHealth > (MaxHealth / 2)) // If health is above 50%
      {
        SplashKit.FillRectangle(Color.LimeGreen, barX + 1, barY + 1, currentWidth - 2, barHeight - 2); // Draw remaining health green
      }
      else if (CurrentHealth > (MaxHealth / 4)) // If health is above 25%
      {
        SplashKit.FillRectangle(Color.Orange, barX + 1, barY + 1, currentWidth - 2, barHeight - 2); // Draw remaining health orange
      }
      else // If health is 25% or below
      {
        SplashKit.FillRectangle(Color.Red, barX + 1, barY + 1, currentWidth - 2, barHeight - 2); // Draw remaining health bar orange
      }
    }

    public void Update(Player player)
    {
      X += Velocity.X;
      Y += Velocity.Y;
      SetVelocity(player);
    }

    public void StayOnWindow(Window window)
    {
      const int GAP = 32;
      int RightEdge = window.Width - Width - GAP; // calculate right edge relative to right side of player bitmap
      int BottomEdge = window.Height - Height - GAP; // calculate bottom edge relative to bottom of player bitmap

      if (X < GAP - 10) X = GAP - 10; // Stop player at left edge
      if (X > RightEdge) X = RightEdge; // Stop player at right edge
      if (Y < GAP - 10) Y = GAP - 10; // Stop player at top edge
      if (Y > BottomEdge) Y = BottomEdge; // Stop player at bottom edge
    }

    public bool IsOffScreen(Window screen)
    {
      return (X < -Width || X > screen.Width || Y < -Height || Y > screen.Height);
    }

    public virtual bool GetsHitBy(Projectile projectile)
    {
      return SplashKit.CirclesIntersect(Hitbox, projectile.Hitbox);
    }

    public void TakesDamageFrom(Weapon weapon)
    {
      CurrentHealth -= weapon.Damage;
    }

  }
}
