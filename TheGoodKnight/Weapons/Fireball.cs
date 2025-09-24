using System;
using SplashKitSDK;

namespace TheGoodKnight
{
  public class Fireball : Projectile
  {
    private Bitmap _FireballBitmap = new Bitmap("fireball", "TheGoodKnight/Resources/Sprites/fireball.png");
    public override int Damage => 20;

    public override Circle Hitbox
    {
      get { return SplashKit.CircleAt(X + Width / 2, Y + Height / 2, Width * 0.5); }
    }

    public Fireball(Player player, Point2D start, Point2D target, string targetType) : base(player, target, targetType)
    {
      _ProjectileBitmap = _FireballBitmap;
      X = start.X;
      Y = start.Y;
      Width = _ProjectileBitmap.Width;
      Height = _ProjectileBitmap.Height;
      TargetType = targetType;

      // Calculate direction and velocity
      Vector2D direction = SplashKit.UnitVector(SplashKit.VectorPointToPoint(start, target));
      Velocity = SplashKit.VectorMultiply(direction, 10); // Fireball speed
      _angle = Math.Atan2(direction.Y, direction.X) * 180 / Math.PI;
    }
  }
}
