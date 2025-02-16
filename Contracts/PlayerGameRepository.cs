using AutoMapper;
using CyberSportTeams.DTO.Create;
using CyberSportTeams.DTO.Output;
using CyberSportTeams.Models;
using CyberSportTeams.Models.Exceptions.NotFound;
using CyberSportTeams.Repository;

namespace CyberSportTeams.Contracts
{
    public class PlayerGameRepository : RepositoryBase<PlayerGame>, IPlayerGameRepository
    {
        private readonly IMapper _mapper;
        public PlayerGameRepository(RepositoryContext context, IMapper mapper) : base(context)
        {
            _mapper = mapper;
        }
        public IEnumerable<PlayerGameDTO> GetAllPlayerGames()
        {
            var playerGames = FindAll().OrderBy(x => x.PlayerId).ToList();
            var playerGamesDto = _mapper.Map<IEnumerable<PlayerGameDTO>>(playerGames);
            return playerGamesDto;
        }
        public PlayerGameDTO CreatePlayerGame(int playerId, int gameId, CreatePlayerGameDTO playerGame)
        {
            var playerToCheck = _context.Set<Player>().Where(g => g.Id.Equals(playerId)).SingleOrDefault();
            if (playerToCheck is null)
                throw new TeamNotFoundException(playerId);

            var gameToCheck = _context.Set<Game>().Where(g => g.Id.Equals(gameId)).SingleOrDefault();
            if (gameToCheck is null)
                throw new TeamNotFoundException(gameId);

            var playerGameEntity = _mapper.Map<PlayerGame>(playerGame);
            playerGameEntity.PlayerId = playerId;
            playerGameEntity.GameId = gameId;

            Create(playerGameEntity);

            var returnPlayerGame = _mapper.Map<PlayerGameDTO>(playerGameEntity);
            return returnPlayerGame;
        }
        public void DeletePlayerGame(int playerId, int gameId)
        {
            var playerToCheck = _context.Set<Player>().Where(g => g.Id.Equals(playerId)).SingleOrDefault();
            if (playerToCheck is null)
                throw new TeamNotFoundException(playerId);

            var gameToCheck = _context.Set<Game>().Where(g => g.Id.Equals(gameId)).SingleOrDefault();
            if (gameToCheck is null)
                throw new TeamNotFoundException(gameId);

            var playerGame = FindByCondition(pg => pg.PlayerId.Equals(playerId) && pg.GameId.Equals(gameId)).SingleOrDefault();
            if (playerGame is null)
                throw new TeamNotFoundException(gameId);

            Delete(playerGame);
            _context.SaveChanges();
        }
    }
}
