namespace BibliotecaOnline.Application.DTOs
{
    /// <summary>
    /// DTO para criação de autor
    /// </summary>
    public class AutorCreateDto
    {
        public string Nome { get; set; } = string.Empty;
        public string? Biografia { get; set; }
        public DateTime? DataNascimento { get; set; }
        public string? Nacionalidade { get; set; }
    }

    /// <summary>
    /// DTO para atualização de autor
    /// </summary>
    public class AutorUpdateDto
    {
        public string Nome { get; set; } = string.Empty;
        public string? Biografia { get; set; }
        public DateTime? DataNascimento { get; set; }
        public string? Nacionalidade { get; set; }
    }

    /// <summary>
    /// DTO de resposta para autor
    /// </summary>
    public class AutorResponseDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Biografia { get; set; }
        public DateTime? DataNascimento { get; set; }
        public string? Nacionalidade { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public bool Ativo { get; set; }
    }
}