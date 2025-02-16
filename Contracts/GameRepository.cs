using AutoMapper;
using CyberSportTeams.Models;
using CyberSportTeams.Repository;
using CyberSportTeams.Models.Exceptions.NotFound;
using CyberSportTeams.Models.Exceptions.BadRequest;
using CyberSportTeams.DTO.Create;
using CyberSportTeams.DTO.Output;
using CyberSportTeams.DTO.Update;

namespace CyberSportTeams.Contracts
{
    public class GameRepository : RepositoryBase<Game>, IGameRepository
    {
        private readonly IMapper _mapper;
        public GameRepository(RepositoryContext context, IMapper mapper) : base(context)
        {
            _mapper = mapper;
        }
        public IEnumerable<GameDTO> GetAllGames()
        {
            var games = FindAll().OrderBy(x => x.Id).ToList();

            var gamesDto = _mapper.Map<IEnumerable<GameDTO>>(games);
            return gamesDto;
        }
        public IEnumerable<GameDTO> GetByIds(IEnumerable<int> ids)
        {
            if (ids is null)
                throw new IdBadRequestException();

            var gameEntities = FindByCondition(g => ids.Contains(g.Id)).ToList();

            if (ids.Count() != gameEntities.Count)
                throw new IdMismatchBadRequestException();

            var returnGames = _mapper.Map<IEnumerable<GameDTO>>(gameEntities);
            return returnGames;
        }
        public GameDTO GetGame(int id)
        {
            var game = FindByCondition(x => x.Id.Equals(id)).SingleOrDefault();

            if (game is null)
                throw new GameNotFoundException(id);

            var gameDto = _mapper.Map<GameDTO>(game);
            return gameDto;
        }
        public GameDTO CreateGame(CreateGameDTO game)
        {
            var gameEntity = _mapper.Map<Game>(game);
            Create(gameEntity);

            var returnGame = _mapper.Map<GameDTO>(gameEntity);
            return returnGame;
        }
        public void DeleteGame(int id)
        {
            var game = FindByCondition(x => x.Id.Equals(id)).SingleOrDefault();
            if (game is null)
                throw new GameNotFoundException(id);

            Delete(game);
            _context.SaveChanges();
        }
        public void UpdateGame(int id, UpdateGameDTO game)
        {
            var gameEntity = FindByCondition(g => g.Id.Equals(id)).SingleOrDefault();
            if (gameEntity is null)
                throw new GameNotFoundException(id);

            _mapper.Map(game, gameEntity);
            _context.SaveChanges();
        }
    }
}
