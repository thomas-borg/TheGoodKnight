using System;
using SplashKitSDK;
using SplashKitTimer = SplashKitSDK.Timer;

namespace TheGoodKnight {
  public class GoblinMage : Enemy
  {
    private int _MaxHealth = 30;
    public override int Damage => 5;
    public override double Speed => 0.5;
    public override int MaxHealth { get => _MaxHealth; }
    private SplashKitTimer _FireballTimer = new SplashKitTimer(Guid.NewGuid().ToString()); // GUID for unique timer

    // Golbin mage is a tall sprite so calculating hitbox on height
    public override Circle Hitbox { get { return SplashKit.CircleAt(X + Width / 2, Y + Height / 2, (Height / 2) * 0.85); } }

    public GoblinMage(Window gameWindow, Player player)
      : base(gameWindow, player, new Bitmap("goblin_mage", "TheGoodKnight/Resources/Sprites/goblin_mage.png"))
    {
      _FireballTimer.Start();
    }

    public void Update(Player player, List<Projectile> projectiles)
    {
      base.Update(player);
      int seconds = (int)(_FireballTimer.Ticks / 1000);

      if (seconds >= 2)
      {
        ShootFireball(player, projectiles); // Shoot fireball every 2 second
        _FireballTimer.Reset();
        _FireballTimer.Start();
      }
    }

    public void ShootFireball(Player player, List<Projectile> projectiles)
    {
      // Set starting point as the goblin mage
      Point2D start = new Point2D() { X = X + Width / 2, Y = Y + Height / 2 };
      // Set target as the player
      Point2D target = new Point2D() { X = player.X + player.Width / 2, Y = player.Y + player.Height / 2 };
      // Add a fireball to projectiles list
      projectiles.Add(new Fireball(player, start, target, "player"));
    }

  }
}
