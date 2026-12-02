using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Raylib_Testing
{
    public class CubeObj(Vector3 position, BoundingBox boundingBox, Color color)
    {
        public void SetColor(Color c) => color = c;
        public BoundingBox Bounds => boundingBox;
        public Vector3 Position => position;
        public Color Color => color;
    }
}
