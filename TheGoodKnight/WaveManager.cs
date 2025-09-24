using System;
using SplashKitSDK;

namespace TheGoodKnight
{
  public class WaveManager
  {
    private readonly Window _gameWindow;
    private readonly Player _player;
    private readonly List<Enemy> _enemies;
    private readonly Random _randomNumber = new Random();
    private int _waveNumber = 0;
    private bool _inIntermission = true; // Start in intermission
    private int _intermissionFrames = 300; // (multiply the number of seconds you want between waves by 60)
    private int _framesLeft = 120; // Time until first wave (multiply the number of seconds you want by 60)
    private int _numberToSpawn = 0; // remaining enemies for current wave
    private int _framesSinceSpawn = 0; // frame counter for pacing spawns
    private int _spawnEvery = 45; // number of frames between spawns

    public int CurrentWave => _waveNumber;
    public bool Intermission => _inIntermission;

    public WaveManager(Window gameWindow, Player player, List<Enemy> enemies)
    {
      _gameWindow = gameWindow;
      _player = player;
      _enemies = enemies;
    }

    public void Update()
    {
      if (_inIntermission)
      {
        _framesLeft--; // Iterate down to countdown to next wave
        if (_framesLeft <= 0) StartNextWave();
        return;
      }

      // Spawn pacing
      if (_numberToSpawn > 0)
      {
        _framesSinceSpawn++;
        if (_framesSinceSpawn >= _spawnEvery)
        {
          _framesSinceSpawn = 0;
          _enemies.Add(CreateRandomEnemy()); // Spawn a new enemy
          _numberToSpawn--;
        }
      }

      // Wave ends when everything planned is spawned AND no enemies remain
      if (_numberToSpawn == 0 && _enemies.Count == 0)
      {
        StartIntermission();
      }
    }

    public void DrawUI()
    {
      string text = "";
      if (_inIntermission)
      {
        text = $"Wave {_waveNumber + 1} in {Math.Ceiling(_framesLeft / 60.0)}";
      }
      else { text = $"Wave {_waveNumber}"; }

      SplashKit.DrawText(text, Color.White, "PixelFont", 48, (_gameWindow.Width / 2) - 100, 25);
    }

    private void StartNextWave()
    {
      _waveNumber++; // Iterate wave
      _inIntermission = false;
      _framesSinceSpawn = 0;

      // Scale difficulty: more enemies, faster spawns every wave
      _numberToSpawn = 6 + _waveNumber * 3;
      _spawnEvery = Math.Max(15, 45 - _waveNumber * 3);
    }

    private void StartIntermission()
    {
      _inIntermission = true;
      _framesLeft = _intermissionFrames; // Reset frame count so system knows how long until next wave
    }

    private Enemy CreateRandomEnemy()
    {
      // if (SplashKit.Rnd() < 0.15) // If you want random elite enemies, can set their spawn rate here
      // {
      //   return new EliteName(_GameWindow, _Player);
      // }
      // else // otherwise spawn below enemies
      // {
      int diceRoll = _randomNumber.Next(100);
      if (diceRoll < 30) return new Slime(_gameWindow, _player);        // 30%
      if (diceRoll < 55) return new Bat(_gameWindow, _player);          // 25%
      if (diceRoll < 75) return new GoblinMage(_gameWindow, _player);   // 20%
      return new Minotaur(_gameWindow, _player);                        // 25%
      // }
    }

    public void Reset()
    {
      _waveNumber = 0;
      _inIntermission = true;
      _framesLeft = 120; // or _intermissionFrames if you want full intermission
      _numberToSpawn = 0;
      _framesSinceSpawn = 0;
    }
  }
}
