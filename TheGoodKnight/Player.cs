using System;
using SplashKitSDK;

// TODO: Later, update single frame idle knight to animation as per https://splashkit.io/guides/animations/using-animations/

namespace TheGoodKnight
{
  public class Player : IStats
  {
    // Bitmap from "https://xzany.itch.io/free-knight-2d-pixel-art"
    private Bitmap _PlayerBitmap = new Bitmap("idle_left", "TheGoodKnight/Resources/Sprites/knight_idle_left_1.png");
    private Bitmap _idleLeft, _idleRight, _attackLeft, _attackRight;
    private string _facing = "left";
    public double X { get; private set; }
    public double Y { get; private set; }
    public bool Quit { get; private set; }
    public int Damage { get { return 20; } }
    public double Speed { get { return 3; } }
    public int Lives { get; private set; }
    public int MaxHealth { get { return 50; } }
    public int CurrentHealth { get; private set; }
    public int Width { get { return _PlayerBitmap.Width; } } // Set Player.Width to bitmap width
    public int Height { get { return _PlayerBitmap.Height; } } // Set Player.Height to bitmap height
    public virtual Circle Hitbox { get { return SplashKit.CircleAt(X + Width / 2, Y + Height / 2, (Width / 2) * 0.8); } }


    // public Rectangle Hitbox
    // {
    //   get
    //   {
    //     return new Rectangle()
    //     {
    //       X = (int)X, // Player X as int
    //       Y = (int)Y, // Player Y as int
    //       Width = Width * 0.8,
    //       Height = Height * 0.8
    //     };
    //   }
    // }

    public Player(Window gameWindow)
    {
      // Position the Player object in the center of the window.
      X = (gameWindow.Width - Width) / 2;
      Y = (gameWindow.Height - Height) / 2;
      Quit = false;
      Lives = 5; // Starting lives
      CurrentHealth = MaxHealth; // Starting health;

      // Idle and attack bitmaps
      _idleLeft = new Bitmap("idle_left", "TheGoodKnight/Resources/Sprites/knight_idle_left_1.png");
      _idleRight = new Bitmap("idle_right", "TheGoodKnight/Resources/Sprites/knight_idle_right_1.png");
      _attackLeft = new Bitmap("attack_left", "TheGoodKnight/Resources/Sprites/knight_attack_left_1.png");
      _attackRight = new Bitmap("attack_right", "TheGoodKnight/Resources/Sprites/knight_attack_right_1.png");
    }

    public void Draw()
    { // Draw player to window using X and Y position
      SplashKit.DrawBitmap(_PlayerBitmap, X, Y);
      DrawHealth();
    }

    public void HandleInput()
    {
      // Assigned key states to variables for better readability
      bool UpKeyPressed = SplashKit.KeyDown(KeyCode.UpKey);
      bool DownKeyPressed = SplashKit.KeyDown(KeyCode.DownKey);
      bool LeftKeyPressed = SplashKit.KeyDown(KeyCode.LeftKey);
      bool RightKeyPressed = SplashKit.KeyDown(KeyCode.RightKey);
      bool WKeyPressed = SplashKit.KeyDown(KeyCode.WKey);
      bool SKeyPressed = SplashKit.KeyDown(KeyCode.SKey);
      bool AKeyPressed = SplashKit.KeyDown(KeyCode.AKey);
      bool DKeyPressed = SplashKit.KeyDown(KeyCode.DKey);
      bool LeftMouseClicked = SplashKit.MouseClicked(MouseButton.LeftButton);
      bool EscapePressed = SplashKit.KeyDown(KeyCode.EscapeKey);
      // bool SpacePressed = SplashKit.KeyDown(KeyCode.SpaceKey); // For speed boost

      // Double speed boost
      // if ((UpKeyPressed || WKeyPressed) && SpacePressed) Y -= Speed * 1.3;
      // if ((DownKeyPressed || SKeyPressed) && SpacePressed) Y += Speed * 1.3;
      // if ((LeftKeyPressed || AKeyPressed) && SpacePressed) X -= Speed * 1.3;
      // if ((RightKeyPressed || DKeyPressed) && SpacePressed) X += Speed * 1.3;

      // Movement controls
      if (UpKeyPressed || WKeyPressed)
      {
        Y -= Speed; // Move up using up or W
        if (_facing == "left") _PlayerBitmap = _idleLeft;
        if (_facing == "right") _PlayerBitmap = _idleRight;
      }
      if (DownKeyPressed || SKeyPressed)
      {
        Y += Speed; // Move down using down or S
        if (_facing == "left") _PlayerBitmap = _idleLeft;
        if (_facing == "right") _PlayerBitmap = _idleRight;
      }
      if (LeftKeyPressed || AKeyPressed)
      {
        X -= Speed; // Move left using left or A
        _PlayerBitmap = _idleLeft;
        _facing = "left";
      }
      if (RightKeyPressed || DKeyPressed)
      {
        X += Speed; // Move right using right or D
        _PlayerBitmap = _idleRight;
        _facing = "right";
      }

      // Attack controls
      if (LeftMouseClicked)
      {
        // if (_facing == "left") _PlayerBitmap = _attackLeft;
        // if (_facing == "right") _PlayerBitmap = _attackRight;
      }

      if (EscapePressed) Quit = true; // Quit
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

    public bool CollidesWith(Enemy enemy)
    {
      return _PlayerBitmap.CircleCollision(X, Y, enemy.Hitbox); // Check if the player has collided with robot
    }

    private void DrawHealth()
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

    public bool GetsHitBy(Projectile projectile)
    {
      return SplashKit.CirclesIntersect(projectile.Hitbox, Hitbox);
    }

    public void TakesDamageFrom(Enemy enemy)
    {
      CurrentHealth -= enemy.Damage;
    }

    public void TakesDamageFrom(Weapon weapon)
    {
      CurrentHealth -= weapon.Damage;
    }

    public void LoseOneLife()
    {
      Lives -= 1;
      CurrentHealth = MaxHealth;
    }

    public void ResetLives()
    {
      Lives = 5;
    }
  }
}
