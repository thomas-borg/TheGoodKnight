using SplashKitSDK;

namespace TheGoodKnight
{
  public class ThrowingKnife : Projectile
  {
    private Bitmap _KnifeBitmap = new Bitmap("throwing_knife", "TheGoodKnight/Resources/Sprites/throwing_knife.png");
    public override int Damage => 10;

    public override Circle Hitbox
    { get { return SplashKit.CircleAt(X + Width / 2, Y + Height / 2, Width); } } // Last argument = radius. Slightly smaller than knife to prevent ghost collisions

    public ThrowingKnife(Player player, Point2D target, string targetType) : base(player, target, targetType)
    {
      _ProjectileBitmap = _KnifeBitmap;
      Width = _ProjectileBitmap.Width;
      Height = _ProjectileBitmap.Height;
      TargetType = targetType;
    }

  }
}
