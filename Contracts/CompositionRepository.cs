using AutoMapper;
using CyberSportTeams.DTO.Create;
using CyberSportTeams.DTO.Output;
using CyberSportTeams.DTO.Update;
using CyberSportTeams.Models;
using CyberSportTeams.Models.Exceptions.NotFound;
using CyberSportTeams.Repository;

namespace CyberSportTeams.Contracts
{
    public class CompositionRepository : RepositoryBase<Composition>, ICompositionRepository
    {
        private readonly IMapper _mapper;
        public CompositionRepository(RepositoryContext context, IMapper mapper) : base(context)
        { 
            _mapper = mapper; 
        }
        public IEnumerable<CompositionDTO> GetAllCompositions()
        {
            var compositions = FindAll().OrderBy(x => x.Id).ToList();
            var compositionsDto = _mapper.Map<IEnumerable<CompositionDTO>>(compositions);
            return compositionsDto;
        }
        public CompositionDTO GetComposition(int id)
        {
            var composition = FindByCondition(x => x.Id.Equals(id)).SingleOrDefault();
            if (composition is null)
                throw new CompositionNotFoundException(id);

            var compositionDto = _mapper.Map<CompositionDTO>(composition);
            return compositionDto;
        }
        public CompositionDTO CreateComposition(int teamId, int gameId, CreateCompositionDTO composition)
        {
            var teamToCheck = _context.Set<Team>().Where(g => g.Id.Equals(teamId)).SingleOrDefault();
            if (teamToCheck is null)
                throw new TeamNotFoundException(teamId);

            var gameToCheck = _context.Set<Game>().Where(g => g.Id.Equals(gameId)).SingleOrDefault();
            if (gameToCheck is null)
                throw new GameNotFoundException(gameId);

            var compositionEntity = _mapper.Map<Composition>(composition);
            compositionEntity.TeamId = teamId;
            compositionEntity.GameId = gameId;

            Create(compositionEntity);

            var returnComposition = _mapper.Map<CompositionDTO>(compositionEntity);
            return returnComposition;
        }
        public void DeleteComposition(int id)
        {
            var composition = FindByCondition(x => x.Id.Equals(id)).SingleOrDefault();
            if (composition is null)
                throw new CompositionNotFoundException(id);

            Delete(composition);
            _context.SaveChanges();
        }
        public void UpdateComposition(int id, UpdateCompositionDTO composition)
        {
            var compositionEntity = FindByCondition(g => g.Id.Equals(id)).SingleOrDefault();
            if (compositionEntity is null)
                throw new CompositionNotFoundException(id);

            _mapper.Map(composition, compositionEntity);
            _context.SaveChanges();
        }
    }
}
