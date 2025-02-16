using CyberSportTeams.DTO.Create;
using CyberSportTeams.DTO.Output;
using CyberSportTeams.Models;

namespace CyberSportTeams.Contracts
{
    public interface IPlayerGameRepository
    {
        IEnumerable<PlayerGameDTO> GetAllPlayerGames();
        PlayerGameDTO CreatePlayerGame(int playerId, int gameId, CreatePlayerGameDTO playerGame);
        void DeletePlayerGame(int playerId, int gameId);
    }
}
