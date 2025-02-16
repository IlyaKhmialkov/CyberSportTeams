using AutoMapper;
using CyberSportTeams.DTO.Create;
using CyberSportTeams.DTO.Output;
using CyberSportTeams.DTO.Update;
using CyberSportTeams.Models;
using CyberSportTeams.Models.Exceptions.NotFound;
using CyberSportTeams.Repository;
using System.Numerics;

namespace CyberSportTeams.Contracts
{
    public class PlayerRepository : RepositoryBase<Player>, IPlayerRepository
    {
        private readonly IMapper _mapper;
        public PlayerRepository(RepositoryContext context, IMapper mapper) : base(context)
        {
            _mapper = mapper;
        }
        public IEnumerable<PlayerDTO> GetAllPlayers()
        {
            var players = FindAll().OrderBy(x => x.Id).ToList();
            var playersDto = _mapper.Map<IEnumerable<PlayerDTO>>(players);
            return playersDto;
        }
        public PlayerDTO GetPlayer(int id)
        {
            var player = FindByCondition(x => x.Id.Equals(id)).SingleOrDefault();

            if (player is null)
                throw new PlayerNotFoundException(id);

            var playerDto = _mapper.Map<PlayerDTO>(player);
            return playerDto;
        }
        public PlayerDTO CreatePlayer(CreatePlayerDTO player)
        {
            var playerEntity = _mapper.Map<Player>(player);
            Create(playerEntity);

            var returnPlayer = _mapper.Map<PlayerDTO>(playerEntity);
            return returnPlayer;
        }
        public void DeletePlayer(int id)
        {
            var player = FindByCondition(x => x.Id.Equals(id)).SingleOrDefault();
            if (player is null)
                throw new PlayerNotFoundException(id);

            Delete(player);
            _context.SaveChanges();
        }
        public void UpdatePlayer(int id, UpdatePlayerDTO player)
        {
            var playerEntity = FindByCondition(g => g.Id.Equals(id)).SingleOrDefault();
            if (playerEntity is null)
                throw new PlayerNotFoundException(id);

            _mapper.Map(player, playerEntity);
            _context.SaveChanges();
        }
    }
}
