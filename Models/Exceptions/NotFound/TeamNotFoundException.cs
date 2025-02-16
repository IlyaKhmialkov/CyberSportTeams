namespace CyberSportTeams.Models.Exceptions.NotFound
{
    public sealed class TeamNotFoundException : NotFoundException
    {
        public TeamNotFoundException(int id) : base($"Team whith id: {id} doesn't exist in database") { }
    }
}
