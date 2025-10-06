using MarsRover.Core.Enums;

namespace MarsRover.Core.Models
{
    public class RoverExecutionResult
    {
        public bool Success { get; init; }
        public Position FinalPosition { get; init; } = new Position(0, 0);
        public Direction FinalFacing { get; init; }
        public bool ObstacleEncountered { get; init; }
        public Position? ObstaclePosition { get; init; }
    }
}