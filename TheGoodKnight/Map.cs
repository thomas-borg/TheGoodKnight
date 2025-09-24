using System;
using SplashKitSDK;

namespace TheGoodKnight
{
  // Simple tiled map: floor across the whole window, and a border of wall.png
  // around the top/bottom/left/right edges. All tiles are drawn scaled.
  public class Map
  {
    private readonly double _scale; // Amount to scale the map
    private readonly int _scaledTileSize; // Size of tiles after scaling
    private readonly int _columns;
    private readonly int _rows;

    private readonly Bitmap[] _floorTiles;
    private readonly Bitmap _wall;

    private readonly int[,] _floorIndex; // Store the tile pattern
    private readonly DrawingOptions _scaleOptions;

    public Map(Window window, double scale = 2.0) // Default scale to 2.0 with option to adjust
    {
      _scale = scale;


      _floorTiles = new Bitmap[] // Load floor tiles into array for variety
      {
        new Bitmap("floor_1", "TheGoodKnight/Resources/Map/floor_1.png"),
        new Bitmap("floor_2", "TheGoodKnight/Resources/Map/floor_2.png"),
        new Bitmap("floor_3", "TheGoodKnight/Resources/Map/floor_3.png"),
        new Bitmap("floor_4", "TheGoodKnight/Resources/Map/floor_4.png"),
        new Bitmap("floor_5", "TheGoodKnight/Resources/Map/floor_5.png"),
        new Bitmap("floor_6", "TheGoodKnight/Resources/Map/floor_6.png"),
        new Bitmap("floor_7", "TheGoodKnight/Resources/Map/floor_7.png"),
        new Bitmap("floor_8", "TheGoodKnight/Resources/Map/floor_8.png"),
      };

      // Load wall tile
      _wall = new Bitmap("wall", "TheGoodKnight/Resources/Map/wall.png");

      // Determine scaled tile size from source tile width (assumes square tiles)
      int baseTile = _floorTiles[0].Width; // Check tile size based on first item in array
      _scaledTileSize = (int)Math.Round(baseTile * _scale); // Then calculate the size of the tiles once scaled

      _columns = (int)Math.Ceiling(window.Width / (double)_scaledTileSize); // Calculate how many scaled tiles fit in the window horizontally
      _rows = (int)Math.Ceiling(window.Height / (double)_scaledTileSize); // Calculate how many scaled tiles fit in the window vertically

      _scaleOptions = SplashKit.OptionScaleBmp(_scale, _scale); // Store scale options to reuse when drawing

      // Precompute randomized floor tile distribution for a stable look
      _floorIndex = new int[_columns, _rows];
      Random randomNumber = new Random(42);

      for (int x = 0; x < _columns; x++)
      {
        for (int y = 0; y < _rows; y++)
        {
            _floorIndex[x, y] = randomNumber.Next(_floorTiles.Length);
        }
      }
    }

    public void Draw(Window window)
    {
      // Floor
      for (int x = 0; x < _columns; x++) // For every column
      {
        for (int y = 0; y < _rows; y++) // For every row
        {
          var bitmap = _floorTiles[_floorIndex[x, y]];
          SplashKit.DrawBitmap(bitmap, x * _scaledTileSize, y * _scaledTileSize, _scaleOptions);
        }
      }

      // Walls
      // Top row
      for (int x = 0; x < _columns; x++)
        SplashKit.DrawBitmap(_wall, x * _scaledTileSize, 0, _scaleOptions);

      // Bottom row
      int bottomY = (_rows - 1);
      for (int x = 0; x < _columns; x++)
        SplashKit.DrawBitmap(_wall, x * _scaledTileSize, bottomY * _scaledTileSize, _scaleOptions);

      // Left and right walls
      for (int y = 1; y < _rows - 1; y++)
      {
        SplashKit.DrawBitmap(_wall, 0, y * _scaledTileSize, _scaleOptions);
        SplashKit.DrawBitmap(_wall, (_columns - 1) * _scaledTileSize, y * _scaledTileSize, _scaleOptions);
      }
    }
  }
}
