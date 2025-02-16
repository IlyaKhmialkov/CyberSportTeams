namespace CyberSportTeams.Models.Exceptions.NotFound
{
    public sealed class GameNotFoundException : NotFoundException
    {
        public GameNotFoundException(int id) : base($"Game whith id: {id} doesn't exist in database") { }
    }
}
