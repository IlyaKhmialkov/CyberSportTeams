using AutoMapper;
using CyberSportTeams.DTO.Create;
using CyberSportTeams.DTO.Output;
using CyberSportTeams.DTO.Update;
using CyberSportTeams.Models;

namespace CyberSportTeams.MappingProfile
{
    public class MappingProfile : Profile
    {
        public MappingProfile() 
        {
            // for get
            CreateMap<Game, GameDTO>();
            CreateMap<Team, TeamDTO>();
            CreateMap<Player, PlayerDTO>()
                .ForCtorParam("Name", opt => opt.MapFrom(g => ((g.Name + " (" + g.Nickname + ")"))));
            CreateMap<Composition, CompositionDTO>();
            CreateMap<PlayerGame, PlayerGameDTO>();

            // for post
            CreateMap<CreateGameDTO ,Game>();
            CreateMap<CreateTeamDTO, Team>();
            CreateMap<CreatePlayerDTO, Player>();
            CreateMap<CreateCompositionDTO, Composition>();
            CreateMap<CreatePlayerGameDTO, PlayerGame>();

            // for put
            CreateMap<UpdateGameDTO, Game>();
            CreateMap<UpdateTeamDTO, Team>();
            CreateMap<UpdatePlayerDTO, Player>();
            CreateMap<UpdateCompositionDTO, Composition>();
            CreateMap<CreatePlayerGameForPlayerDTO, PlayerGame>();
        }
    }
}
