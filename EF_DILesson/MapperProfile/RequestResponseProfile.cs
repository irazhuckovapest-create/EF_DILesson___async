using AutoMapper;
using EF_DILesson.Contracts;
using EF_DILesson.Dto;
using EF_DILesson.Models;

namespace EF_DILesson.MapperProfile
{
    public class RequestResponseProfile : Profile
    {
        public RequestResponseProfile()
        {
            CreateMap<CreateMovieRequest, Film>();
            CreateMap<UpdateMovieRequest, Film>();
            CreateMap<Film, MovieResponse>();
            CreateMap<FilmFilterRequest, FilmFilterDto>();

            CreateMap<CreateCommentRequest, MovieComment>();
            CreateMap<UpdateCommentRequest, MovieComment>();
            CreateMap<MovieComment, CommentResponse>();

            CreateMap<IdentityRegisterRequest, UserDto>().ReverseMap();
            CreateMap<IdentityLoginRequest, UserLoginDto>().ReverseMap();
            CreateMap<UserDto, UserResponce>().ReverseMap();

            CreateMap<CreateSessionRequest, MovieSession>()
    .ForMember(s => s.StartsAt, o => o.MapFrom(r => r.StartsAt.UtcDateTime));
            CreateMap<UpdateSessionRequest, MovieSession>()
                .ForMember(s => s.StartsAt, o => o.MapFrom(r => r.StartsAt.UtcDateTime));
            CreateMap<MovieSession, SessionResponse>()
                .ForMember(r => r.MovieTitle, o => o.MapFrom(s => s.Film.Title))
                .ForMember(r => r.StartsAt, o => o.MapFrom(s =>
                    new DateTimeOffset(DateTime.SpecifyKind(s.StartsAt, DateTimeKind.Utc))));
        }
    }
}