namespace BibliotecaOnline.Application.ViewModels
{
    /// <summary>
    /// ViewModel para paginação de resultados
    /// </summary>
    public class PaginatedResponseViewModel<T>
    {
        public List<T> Itens { get; set; } = new List<T>();
        public int PaginaAtual { get; set; }
        public int TamanhoPagina { get; set; }
        public int TotalPaginas { get; set; }
        public int TotalItens { get; set; }
        public bool TemProximaPagina { get; set; }
        public bool TemPaginaAnterior { get; set; }

        public PaginatedResponseViewModel(List<T> itens, int paginaAtual, int tamanhoPagina, int totalItens)
        {
            Itens = itens;
            PaginaAtual = paginaAtual;
            TamanhoPagina = tamanhoPagina;
            TotalItens = totalItens;
            TotalPaginas = (int)Math.Ceiling(totalItens / (double)tamanhoPagina);
            TemProximaPagina = PaginaAtual < TotalPaginas;
            TemPaginaAnterior = PaginaAtual > 1;
        }
    }
}