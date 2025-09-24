using System;
using SplashKitSDK;

namespace TheGoodKnight {
  public class SmallSlime : Enemy
  {
    private int _MaxHealth = 40;
    public override int Damage => 10;
    public override double Speed => 3;
    public override int MaxHealth { get => _MaxHealth; }
    public SmallSlime(Window gameWindow, Player player, double x, double y)
      : base(gameWindow, player, new Bitmap("small_slime", "TheGoodKnight/Resources/Sprites/small_slime.png"))
    {
      //Set spawn position
      this.X = x;
      this.Y = y;
    }
  }
}
