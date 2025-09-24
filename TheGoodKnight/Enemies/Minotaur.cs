using System;
using SplashKitSDK;

namespace TheGoodKnight {
  public class Minotaur : Enemy
  {
    private int _MaxHealth = 70;
    public override int Damage => 20;
    public override double Speed => 2;
    public override int MaxHealth { get => _MaxHealth; }

    public Minotaur(Window gameWindow, Player player)
      : base(gameWindow, player, new Bitmap("minotaur", "TheGoodKnight/Resources/Sprites/minotaur.png"))
    {
      //
    }

  }
}
