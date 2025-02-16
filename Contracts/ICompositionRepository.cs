using CyberSportTeams.DTO.Create;
using CyberSportTeams.DTO.Output;
using CyberSportTeams.DTO.Update;
using CyberSportTeams.Models;

namespace CyberSportTeams.Contracts
{
    public interface ICompositionRepository
    {
        IEnumerable<CompositionDTO> GetAllCompositions();
        CompositionDTO GetComposition(int id);
        CompositionDTO CreateComposition(int teamId, int gameId, CreateCompositionDTO composition);
        void DeleteComposition(int id);
        void UpdateComposition(int id, UpdateCompositionDTO composition);
    }
}
