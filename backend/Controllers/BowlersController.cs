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
        var rawBowlers = await context.Bowlers
            .Where(b => b.Team != null && (b.Team.TeamName == "Marlins" || b.Team.TeamName == "Sharks"))
            .Select(b => new
            {
                b.BowlerFirstName,
                b.BowlerMiddleInit,
                b.BowlerLastName,
                TeamName = b.Team!.TeamName,
                Address = b.BowlerAddress ?? string.Empty,
                City = b.BowlerCity ?? string.Empty,
                State = b.BowlerState ?? string.Empty,
                Zip = b.BowlerZip ?? string.Empty,
                PhoneNumber = b.BowlerPhoneNumber ?? string.Empty
            })
            .OrderBy(b => b.TeamName)
            .ToListAsync();

        // Build the display name in memory so EF doesn't try to translate string.Join.
        var bowlers = rawBowlers
            .Select(b => new BowlerListItemDto
            {
                FullName = string.Join(" ", new[] { b.BowlerFirstName, b.BowlerMiddleInit, b.BowlerLastName }
                    .Where(namePart => !string.IsNullOrWhiteSpace(namePart))),
                TeamName = b.TeamName,
                Address = b.Address,
                City = b.City,
                State = b.State,
                Zip = b.Zip,
                PhoneNumber = b.PhoneNumber
            })
            .OrderBy(b => b.TeamName)
            .ThenBy(b => b.FullName)
            .ToList();

        return Ok(bowlers);
    }
}
