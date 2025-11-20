namespace BibliotecaOnline.Application.DTOs
{
    /// <summary>
    /// DTO para criação de livro
    /// </summary>
    public class LivroCreateDto
    {
        public string Titulo { get; set; } = string.Empty;
        public string? Subtitulo { get; set; }
        public string? ISBN { get; set; }
        public int AnoPublicacao { get; set; }
        public int? NumeroPaginas { get; set; }
        public string? Editora { get; set; }
        public string? Sinopse { get; set; }
        public string? Idioma { get; set; }
        public int AutorId { get; set; }
        public int GeneroId { get; set; }
    }

    /// <summary>
    /// DTO para atualização de livro
    /// </summary>
    public class LivroUpdateDto
    {
        public string Titulo { get; set; } = string.Empty;
        public string? Subtitulo { get; set; }
        public string? ISBN { get; set; }
        public int AnoPublicacao { get; set; }
        public int? NumeroPaginas { get; set; }
        public string? Editora { get; set; }
        public string? Sinopse { get; set; }
        public string? Idioma { get; set; }
        public int AutorId { get; set; }
        public int GeneroId { get; set; }
    }

    /// <summary>
    /// DTO de resposta para livro
    /// </summary>
    public class LivroResponseDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string? Subtitulo { get; set; }
        public string? ISBN { get; set; }
        public int AnoPublicacao { get; set; }
        public int? NumeroPaginas { get; set; }
        public string? Editora { get; set; }
        public string? Sinopse { get; set; }
        public string? Idioma { get; set; }
        public int AutorId { get; set; }
        public string AutorNome { get; set; } = string.Empty;
        public int GeneroId { get; set; }
        public string GeneroNome { get; set; } = string.Empty;
        public DateTime DataCriacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public bool Ativo { get; set; }
    }
}