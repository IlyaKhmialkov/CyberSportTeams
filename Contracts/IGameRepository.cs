using CyberSportTeams.DTO.Create;
using CyberSportTeams.DTO.Output;
using CyberSportTeams.DTO.Update;
using CyberSportTeams.Models;

namespace CyberSportTeams.Contracts
{
    public interface IGameRepository
    {
        IEnumerable<GameDTO> GetAllGames();
        IEnumerable<GameDTO> GetByIds(IEnumerable<int> ids);
        GameDTO GetGame(int id);
        GameDTO CreateGame(CreateGameDTO game);
        void DeleteGame(int id);
        void UpdateGame(int id, UpdateGameDTO updateGameDTO);
    }
}
