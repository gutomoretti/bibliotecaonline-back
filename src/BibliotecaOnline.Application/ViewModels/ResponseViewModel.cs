namespace BibliotecaOnline.Application.ViewModels
{
    /// <summary>
    /// ViewModel para respostas padronizadas da API
    /// </summary>
    public class ResponseViewModel<T>
    {
        public bool Sucesso { get; set; }
        public string Mensagem { get; set; } = string.Empty;
        public T? Dados { get; set; }
        public List<string> Erros { get; set; } = new List<string>();
        public DateTime Timestamp { get; set; }

        public ResponseViewModel()
        {
            Timestamp = DateTime.Now;
        }

        public static ResponseViewModel<T> SucessoResponse(T dados, string mensagem = "Operação realizada com sucesso")
        {
            return new ResponseViewModel<T>
            {
                Sucesso = true,
                Mensagem = mensagem,
                Dados = dados
            };
        }

        public static ResponseViewModel<T> ErroResponse(string mensagem, List<string> erros)
        {
            return new ResponseViewModel<T>
            {
                Sucesso = false,
                Mensagem = mensagem,
                Erros = erros
            };
        }

        public static ResponseViewModel<T> ErroResponse(string mensagem, string erro)
        {
            return new ResponseViewModel<T>
            {
                Sucesso = false,
                Mensagem = mensagem,
                Erros = new List<string> { erro }
            };
        }
    }

    /// <summary>
    /// ViewModel para respostas simples sem dados
    /// </summary>
    public class ResponseViewModel
    {
        public bool Sucesso { get; set; }
        public string Mensagem { get; set; } = string.Empty;
        public List<string> Erros { get; set; } = new List<string>();
        public DateTime Timestamp { get; set; }

        public ResponseViewModel()
        {
            Timestamp = DateTime.Now;
        }

        public static ResponseViewModel SucessoResponse(string mensagem = "Operação realizada com sucesso")
        {
            return new ResponseViewModel
            {
                Sucesso = true,
                Mensagem = mensagem
            };
        }

        public static ResponseViewModel ErroResponse(string mensagem, List<string> erros)
        {
            return new ResponseViewModel
            {
                Sucesso = false,
                Mensagem = mensagem,
                Erros = erros
            };
        }

        public static ResponseViewModel ErroResponse(string mensagem, string erro)
        {
            return new ResponseViewModel
            {
                Sucesso = false,
                Mensagem = mensagem,
                Erros = new List<string> { erro }
            };
        }
    }
}