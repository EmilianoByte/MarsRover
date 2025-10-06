using MarsRover.Core.Entities;
using MarsRover.Core.Models;

namespace MarsRover.Core.Services
{
    public class GridNavigator(Grid grid)
    {
        private readonly Grid _grid = grid;

        public Position Wrap(Position pos)
        {
            // Ensures X and Y remain within bounds by applying modulo with grid size.
            int x = ((pos.X % _grid.Width) + _grid.Width) % _grid.Width;
            int y = ((pos.Y % _grid.Height) + _grid.Height) % _grid.Height;
            return new Position(x, y);
        }

        // Checks if there is an obstacle at the given position.
        public bool IsObstacleAt(Position pos) => _grid.Obstacles.Contains(pos);

        public void AddObstacle(Position pos)
        {
            // Wrap the position to ensure it's within grid limits.
            var wrapped = Wrap(pos);

            // Add the wrapped position to the obstacle set.
            _grid.Obstacles.Add(wrapped);
        }
    }
}
