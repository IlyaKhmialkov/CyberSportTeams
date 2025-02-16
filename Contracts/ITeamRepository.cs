using CyberSportTeams.DTO.Create;
using CyberSportTeams.DTO.Output;
using CyberSportTeams.DTO.Update;

namespace CyberSportTeams.Contracts
{
    public interface ITeamRepository
    {
        IEnumerable<TeamDTO> GetAllTeams();
        TeamDTO GetTeam(int id);
        TeamDTO CreateTeam(CreateTeamDTO team);
        void DeleteTeam(int id);
        void UpdateTeam(int id, UpdateTeamDTO team);
    }
}
