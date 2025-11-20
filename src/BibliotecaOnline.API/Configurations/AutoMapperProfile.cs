using BibliotecaOnline.Application.DTOs;
using BibliotecaOnline.Domain.Entities;

namespace BibliotecaOnline.API.Configurations
{
    /// <summary>
    /// Configuração de mapeamento AutoMapper
    /// </summary>
    public class AutoMapperProfile : AutoMapper.Profile
    {
        public AutoMapperProfile()
        {
            // Mapeamentos de Gênero
            CreateMap<GeneroCreateDto, Genero>();
            CreateMap<GeneroUpdateDto, Genero>();
            CreateMap<Genero, GeneroResponseDto>();

            // Mapeamentos de Autor
            CreateMap<AutorCreateDto, Autor>();
            CreateMap<AutorUpdateDto, Autor>();
            CreateMap<Autor, AutorResponseDto>();

            // Mapeamentos de Livro
            CreateMap<LivroCreateDto, Livro>();
            CreateMap<LivroUpdateDto, Livro>();
            CreateMap<Livro, LivroResponseDto>()
                .ForMember(dest => dest.AutorNome, opt => opt.MapFrom(src => src.Autor.Nome))
                .ForMember(dest => dest.GeneroNome, opt => opt.MapFrom(src => src.Genero.Nome));
        }
    }
}