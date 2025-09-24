using System;
using SplashKitSDK;

namespace TheGoodKnight
{
  public abstract class Projectile: Weapon
  {
    // int damage inherited from parent Weapon class and defaults to 0
    protected Bitmap _ProjectileBitmap;
    public double X { get; set; }
    public double Y { get; set; }
    protected double _angle;
    protected Vector2D Velocity { get; set; }
    public int Width { get; set; } // Read Bitmap .Width
    public int Height { get; set; } // Read Bitmap .Height
    public virtual Circle Hitbox { get; }
    public string TargetType { get; set; }

    public Projectile(Player player, Point2D target, string targetType)
    {
      // Check player position
      X = player.X + player.Width / 2.0;
      Y = player.Y + player.Height / 2.0;
      TargetType = targetType;

      const int SPEED = 14; // Projectile speed

      // Starting point for projectile is playerPosition
      Point2D playerPosition = new Point2D() { X = X, Y = Y };

      // Calculate the direction for the projectile based on playerPosition and mouse click (target)
      Vector2D direction;
      direction = SplashKit.UnitVector(SplashKit.VectorPointToPoint(playerPosition, target));

      // Set the speed and assign to the Velocity
      Velocity = SplashKit.VectorMultiply(direction, SPEED);

      _angle = Math.Atan2(direction.Y, direction.X) * 180 / Math.PI;
    }

    public virtual void Draw()
    { // Draw a blue bullet with a 15px radius
      SplashKit.DrawBitmap(
      _ProjectileBitmap,
      X - Width  / 2.0,
      Y - Height / 2.0,
      SplashKit.OptionRotateBmp(_angle + 90)
    );
    }

    public void Update()
    {
      X += Velocity.X;
      Y += Velocity.Y;
    }

        public bool IsOffScreen(Window screen)
    {
        return
        (X < -Width / 2.0) ||
        (X > screen.Width + Width / 2.0) ||
        (Y < -Height / 2.0) ||
        (Y > screen.Height + Height / 2.0);
    }
  }
}
