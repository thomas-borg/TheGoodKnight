using System;
using SplashKitSDK;

namespace TheGoodKnight {
  public class Slime : Enemy
  {
    private int _MaxHealth = 100;
    public override int Damage => 20;
    public override double Speed => 2;
    public override int MaxHealth { get => _MaxHealth; }
    public Slime(Window gameWindow, Player player)
      : base(gameWindow, player, new Bitmap("slime", "TheGoodKnight/Resources/Sprites/slime.png"))
    {
      //
    }
  }
}
