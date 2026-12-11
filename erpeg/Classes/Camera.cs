using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace erpeg.Classes
{
    class Camera
    {
        public float X { get; private set; }
        public float Y { get; private set; }

        public float ViewportWidth { get; set; }
        public float ViewportHeight { get; set; }

        public void Follow(Entity target, float worldWidth, float worldHeight)
        {
            X = target.position.X + target.dimensions.width / 2 - ViewportWidth / 2;
            Y = target.position.Y + target.dimensions.height / 2 - ViewportHeight / 2;

            X = Math.Clamp(X, 0, Math.Max(0, worldWidth - ViewportWidth));
            Y = Math.Clamp(Y, 0, Math.Max(0, worldHeight - ViewportHeight));
        }

        public PointF WorldToScreen(PointF worldPosition)
        {
            return new PointF(worldPosition.X - X, worldPosition.Y - Y);
        }
    }
}
