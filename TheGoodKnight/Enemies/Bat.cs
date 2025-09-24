using System;
using SplashKitSDK;

namespace TheGoodKnight {
  public class Bat : Enemy
  {
    private int _MaxHealth = 20;
    public override int Damage => 5;
    public override double Speed => 3;
    public override int MaxHealth { get => _MaxHealth; }

    public Bat(Window gameWindow, Player player)
      : base(gameWindow, player, new Bitmap("bat", "TheGoodKnight/Resources/Sprites/bat.png"))
    {
      //
    }

    protected override void SetVelocity(Player player)
    {
      Point2D startingPoint = new Point2D() { X = X, Y = Y }; // Starting point = Enemy position
      Point2D targetPoint = new Point2D() { X = player.X, Y = player.Y }; // Target = Current player position

      // Calculate direction
      Vector2D direction;
      direction = SplashKit.UnitVector(SplashKit.VectorPointToPoint(startingPoint, targetPoint));

      // Then use direction and speed to determine the velocity
      Velocity = SplashKit.VectorMultiply(direction, Speed);
    }

  }
}
