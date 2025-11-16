// using AutoMapper;
// using LigaDB.Models;
// using LigaDB.DTOs.Equipos;

// using LigaDB.DTOs.Jugadores;
// using LigaDB.DTOs.Partidos;

// namespace LigaDB.Mappings
// {
//     public class AutoMapperProfile : Profile
//     {
//         public AutoMapperProfile()
//         {
//             // EQUIPOS
//             CreateMap<Equipo, EquipoResponseDTO>();
//             CreateMap<EquipoCreateDTO, Equipo>();
//             CreateMap<EquipoUpdateDTO, Equipo>();

//             // JUGADORES
//             CreateMap<Jugador, JugadorResponseDTO>()
//                 .ForMember(dest => dest.NombreEquipo, opt => opt.MapFrom(src => src.Equipo.Nombre));

//             CreateMap<JugadorCreateDTO, Jugador>();
//             CreateMap<JugadorUpdateDTO, Jugador>();

//             // PARTIDOS
//             CreateMap<Partido, PartidoResponseDTO>()
//                 .ForMember(dest => dest.NombreEquipoLocal,
//                     opt => opt.MapFrom(src => src.EquipoLocal.Nombre))
//                 .ForMember(dest => dest.NombreEquipoVisitante,
//                     opt => opt.MapFrom(src => src.EquipoVisitante.Nombre));

//             CreateMap<PartidoCreateDTO, Partido>();
//             CreateMap<PartidoUpdateDTO, Partido>();
//         }
//     }
// }
