namespace CyberSportTeams.Models.Exceptions.NotFound
{
    public sealed class PlayerGameNotFoundException : NotFoundException
    {
        public PlayerGameNotFoundException(int playerId, int gameId) : base($"Player whith id: {playerId} doesn't play in game whith id: {gameId}") { }
    }
}
