namespace BowlingLeagueApi.Models;

public class Team
{
    public int TeamID { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public int? CaptainID { get; set; }

    // This gives us quick access to all bowlers on the team.
    public ICollection<Bowler> Bowlers { get; set; } = new List<Bowler>();
}
