using BowlingLeagueApi.Data;
using BowlingLeagueApi.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BowlingLeagueApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BowlersController(BowlingLeagueContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BowlerListItemDto>>> GetBowlers()
    {
        // We only return bowlers from the two teams required in the assignment.
        var bowlers = await context.Bowlers
            .Where(b => b.Team != null && (b.Team.TeamName == "Marlins" || b.Team.TeamName == "Sharks"))
            .Select(b => new BowlerListItemDto
            {
                FullName = string.Join(" ", new[] { b.BowlerFirstName, b.BowlerMiddleInit, b.BowlerLastName }
                    .Where(namePart => !string.IsNullOrWhiteSpace(namePart))),
                TeamName = b.Team!.TeamName,
                Address = b.BowlerAddress ?? string.Empty,
                City = b.BowlerCity ?? string.Empty,
                State = b.BowlerState ?? string.Empty,
                Zip = b.BowlerZip ?? string.Empty,
                PhoneNumber = b.BowlerPhoneNumber ?? string.Empty
            })
            .OrderBy(b => b.TeamName)
            .ThenBy(b => b.FullName)
            .ToListAsync();

        return Ok(bowlers);
    }
}
