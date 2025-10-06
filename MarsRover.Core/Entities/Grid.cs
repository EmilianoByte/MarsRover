using MarsRover.Core.Models;
using System;
using System.Collections.Generic;

namespace MarsRover.Core.Entities
{
    public class Grid
    {
        public int Width { get; }
        public int Height { get; }
        public HashSet<Position> Obstacles { get; } = new();

        public Grid(int width, int height)
        {
            if (width <= 0 || height <= 0)
                throw new ArgumentException("Grid dimensions must be positive.");

            Width = width;
            Height = height;
        }
    }
}