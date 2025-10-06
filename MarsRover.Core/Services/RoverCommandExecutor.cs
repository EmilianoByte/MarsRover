using MarsRover.Core.Entities;
using MarsRover.Core.Enums;
using MarsRover.Core.Models;

namespace MarsRover.Core.Services
{
    public class RoverCommandExecutor(GridNavigator gridNav)
    {
        private readonly GridNavigator _gridNav = gridNav;

        public RoverExecutionResult ExecuteCommands(Rover rover, string commands)
        {
            // Start from a wrapped initial position.
            var pos = _gridNav.Wrap(rover.Position);

            var facing = rover.Facing;

            Position? obstacle = null;

            foreach (char c in commands)
            {
                // Execute each command individually. Stop immediately if an obstacle is hit.
                if (!ExecuteSingle(c, ref pos, ref facing, ref obstacle))
                {
                    return new RoverExecutionResult
                    {
                        Success = false,
                        FinalPosition = pos,
                        FinalFacing = facing,
                        ObstacleEncountered = true,
                        ObstaclePosition = obstacle
                    };
                }
            }

            // All commands executed successfully without hitting obstacles.
            return new RoverExecutionResult
            {
                Success = true,
                FinalPosition = pos,
                FinalFacing = facing,
                ObstacleEncountered = false
            };
        }

        private bool ExecuteSingle(char command, ref Position pos, ref Direction facing, ref Position? obstacle)
        {
            // Decide action based on command character.
            switch (char.ToLower(command))
            {
                case 'f':
                    return Move(1, ref pos, facing, ref obstacle); // Move forward.
                case 'b':
                    return Move(-1, ref pos, facing, ref obstacle); // Move backward.
                case 'l':
                    facing = TurnLeft(facing); // Rotate left.
                    return true;
                case 'r':
                    facing = TurnRight(facing); // Rotate right.
                    return true;
                default:
                    throw new ArgumentException($"Invalid command: {command}");
            }
        }

        private Direction TurnLeft(Direction d)
        {
            // Map current direction to new direction after left turn.
            return d switch
            {
                Direction.N => Direction.W,
                Direction.W => Direction.S,
                Direction.S => Direction.E,
                Direction.E => Direction.N,
                _ => d
            };
        }

        private Direction TurnRight(Direction d)
        {
            // Map current direction to new direction after right turn.
            return d switch
            {
                Direction.N => Direction.E,
                Direction.E => Direction.S,
                Direction.S => Direction.W,
                Direction.W => Direction.N,
                _ => d
            };
        }

        private bool Move(int step, ref Position pos, Direction facing, ref Position? obstacle)
        {
            int dx = 0, dy = 0;

            // Determine movement vector based on facing direction.
            switch (facing)
            {
                case Direction.N: dy = 1; break;
                case Direction.S: dy = -1; break;
                case Direction.E: dx = 1; break;
                case Direction.W: dx = -1; break;
            }

            // Calculate new position and wrap around grid if needed.
            var target = new Position(pos.X + dx * step, pos.Y + dy * step);
            target = _gridNav.Wrap(target);

            // Stop if obstacle is detected at the new position.
            if (_gridNav.IsObstacleAt(target))
            {
                obstacle = target;
                return false;
            }

            pos = target; // Update current position.
            return true;
        }
    }
}
