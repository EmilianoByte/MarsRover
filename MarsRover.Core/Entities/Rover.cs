using MarsRover.Core.Models;
using MarsRover.Core.Enums;

namespace MarsRover.Core.Entities
{
    public class Rover (Position start, Direction facing)
    {
        public Position Position { get; private set; } = start;
        public Direction Facing { get; private set; } = facing;

        public void UpdateState(Position newPosition, Direction newFacing)
        {
            Position = newPosition;
            Facing = newFacing;
        }
    }
}