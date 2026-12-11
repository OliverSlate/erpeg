using System;
using System.Collections.Generic;
using System.Text;

namespace erpeg.Classes
{
    public enum TileType
    {
        Floor,
        Wall,
        Door
    }
    public enum SFX
    {
        Walk,
        Hurt,
        Pickup,
        Attack
    }
    public enum State
    {
        Menu,
        Game,
        Boss,
        Safe
    }
    public struct Position(double x, double y)
    {
        public double x = x, y = y;
    }
    public struct Movement
    {
        public double x, y;
    }
    public struct Velocity
    {
        public double x, y;
    }
    public struct Dimensions(float width, float height)
    {
        public float width = width, height = height;
    }
}
