namespace CyberSportTeams.Models.Exceptions.NotFound
{
    public sealed class PlayerNotFoundException : NotFoundException
    {
        public PlayerNotFoundException(int id) : base($"Player whith id: {id} doesn't exist in database") { }
    }
}
