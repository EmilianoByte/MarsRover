namespace MarsRover.Api.DTOs
{
    public class ExecuteResponseDto
    {
        public bool Success { get; set; }
        public int FinalX { get; set; }
        public int FinalY { get; set; }
        public char FinalFacing { get; set; }
        public bool ObstacleEncountered { get; set; }
        public ObstacleDto? ObstaclePosition { get; set; }
    }
}