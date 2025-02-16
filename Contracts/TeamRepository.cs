using AutoMapper;
using CyberSportTeams.DTO.Create;
using CyberSportTeams.DTO.Output;
using CyberSportTeams.DTO.Update;
using CyberSportTeams.Models;
using CyberSportTeams.Models.Exceptions.NotFound;
using CyberSportTeams.Repository;

namespace CyberSportTeams.Contracts
{
    public class TeamRepository : RepositoryBase<Team>, ITeamRepository
    {
        private readonly IMapper _mapper;
        public TeamRepository(RepositoryContext context, IMapper mapper) : base(context)
        {
            _mapper = mapper;
        }
        public IEnumerable<TeamDTO> GetAllTeams()
        {
            var teams = FindAll().OrderBy(x => x.Id).ToList();
            var teamsDto = _mapper.Map<IEnumerable<TeamDTO>>(teams);
            return teamsDto;
        }
        public TeamDTO GetTeam(int id)
        {
            var team = FindByCondition(x => x.Id.Equals(id)).SingleOrDefault();

            if (team is null)
                throw new TeamNotFoundException(id);

            var teamDto = _mapper.Map<TeamDTO>(team);
            return teamDto;
        }
        public TeamDTO CreateTeam(CreateTeamDTO team)
        {
            var teamEntity = _mapper.Map<Team>(team);
            Create(teamEntity);

            var returnTeam = _mapper.Map<TeamDTO>(teamEntity);
            return returnTeam;
        }
        public void DeleteTeam(int id)
        {
            var team = FindByCondition(x => x.Id.Equals(id)).SingleOrDefault();
            if (team is null)
                throw new TeamNotFoundException(id);

            Delete(team);
            _context.SaveChanges();
        }
        public void UpdateTeam(int id, UpdateTeamDTO team)
        {
            var teamEntity = FindByCondition(g => g.Id.Equals(id)).SingleOrDefault();
            if (teamEntity is null)
                throw new TeamNotFoundException(id);

            _mapper.Map(team, teamEntity);
            _context.SaveChanges();
        }
    }
}
