using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace erpeg.Classes
{
    class Tile
    {
        public static Dictionary<TileType, string> skinPath = new()
        {
            {TileType.Floor, "Resources/Terrain/floor.png"},
            {TileType.Wall, "Resources/Terrain/wall.png" },
            {TileType.Door, "Resources/Terrain/door.png" }
        };
        readonly int tileSize = 64;
        public int GridX;
        public int GridY;
        readonly TileType tileType;
        readonly ImageBrush skin;

        Tile(TileType tileType = default)
        {
            this.tileType = tileType;
            skin = LoadBrush(skinPath[tileType]);
        }
        public static ImageBrush LoadBrush(string path)
        {
            var brush = new ImageBrush(new BitmapImage(new Uri(path, UriKind.Relative)));
            brush.Freeze();
            return brush;
        }
    }
}
