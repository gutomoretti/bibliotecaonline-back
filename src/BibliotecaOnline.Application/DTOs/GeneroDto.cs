namespace BibliotecaOnline.Application.DTOs
{
    /// <summary>
    /// DTO para criação de gênero
    /// </summary>
    public class GeneroCreateDto
    {
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
    }

    /// <summary>
    /// DTO para atualização de gênero
    /// </summary>
    public class GeneroUpdateDto
    {
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
    }

    /// <summary>
    /// DTO de resposta para gênero
    /// </summary>
    public class GeneroResponseDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public bool Ativo { get; set; }
    }
}