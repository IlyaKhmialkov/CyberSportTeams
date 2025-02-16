using CyberSportTeams.DTO.Create;
using CyberSportTeams.DTO.Output;
using CyberSportTeams.DTO.Update;

namespace CyberSportTeams.Contracts
{
    public interface IPlayerRepository
    {
        IEnumerable<PlayerDTO> GetAllPlayers();
        PlayerDTO GetPlayer(int id);
        PlayerDTO CreatePlayer(CreatePlayerDTO player);
        void DeletePlayer(int id);
        void UpdatePlayer(int id, UpdatePlayerDTO player);
    }
}
