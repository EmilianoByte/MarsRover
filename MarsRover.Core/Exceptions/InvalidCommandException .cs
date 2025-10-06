using System;

namespace MarsRover.Core.Exceptions
{
    public class InvalidCommandException(char command) : Exception($"Invalid command: {command}")
    {
        public char Command { get; } = command;
    }
}
