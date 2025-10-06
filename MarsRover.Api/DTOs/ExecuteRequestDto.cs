namespace MarsRover.Api.DTOs
{
    public class ExecuteRequestDto
    {
        public int GridWidth { get; set; }
        public int GridHeight { get; set; }
        public List<ObstacleDto>? Obstacles { get; set; }
        public int StartX { get; set; }
        public int StartY { get; set; }
        public char StartFacing { get; set; }
        public string Commands { get; set; } = string.Empty;
    }
}