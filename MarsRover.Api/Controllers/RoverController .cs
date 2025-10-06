using Microsoft.AspNetCore.Mvc;
using MarsRover.Api.DTOs;
using MarsRover.Core.Entities;
using MarsRover.Core.Enums;
using MarsRover.Core.Models;
using MarsRover.Core.Services;

namespace MarsRover.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoverController : ControllerBase
    {
        [HttpPost("execute")]
        public ActionResult<ExecuteResponseDto> Execute([FromBody] ExecuteRequestDto req)
        {
            // Validate that the provided grid size is positive and non-zero.
            if (req.GridWidth <= 0 || req.GridHeight <= 0)
                return BadRequest("Invalid grid size.");

            // Create the grid object using provided dimensions.
            var grid = new Grid(req.GridWidth, req.GridHeight);

            // Create the grid navigation service to handle wrapping and obstacles.
            var gridNav = new GridNavigator(grid);

            // Add all provided obstacles into the grid navigator after wrapping their positions.
            if (req.Obstacles != null)
            {
                foreach (var o in req.Obstacles)
                {
                    gridNav.AddObstacle(new Position(o.X, o.Y));
                }
            }

            // Attempt to parse the initial facing direction from the provided character.
            if (!Enum.TryParse<Direction>(req.StartFacing.ToString(), true, out var dir))
                return BadRequest("Invalid direction (use N/E/S/W).");

            // Create a new rover instance at the specified start position and facing direction.
            var rover = new Rover(new Position(req.StartX, req.StartY), dir);

            // Create the executor responsible for applying movement and turn commands to the rover.
            var executor = new RoverCommandExecutor(gridNav);

            // Execute the provided sequence of movement and rotation commands.
            var result = executor.ExecuteCommands(rover, req.Commands);

            // Construct the response DTO from the final result of the command execution.
            var resp = new ExecuteResponseDto
            {
                Success = result.Success,
                FinalX = result.FinalPosition.X,
                FinalY = result.FinalPosition.Y,
                FinalFacing = result.FinalFacing.ToString()[0],
                ObstacleEncountered = result.ObstacleEncountered,
                ObstaclePosition = result.ObstaclePosition is not null
                    ? new ObstacleDto
                    {
                        X = result.ObstaclePosition.X,
                        Y = result.ObstaclePosition.Y
                    }
                    : null
            };

            // Return a 200 OK response with the result DTO.
            return Ok(resp);
        }
    }
}
