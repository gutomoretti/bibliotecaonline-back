using FluentValidation;

namespace BibliotecaOnline.Domain.Entities
{
    /// <summary>
    /// Entidade base para todas as entidades do domínio
    /// </summary>
    public abstract class BaseEntity
    {
        public int Id { get; protected set; }
        public DateTime DataCriacao { get; protected set; }
        public DateTime? DataAtualizacao { get; protected set; }
        public bool Ativo { get; protected set; }

        protected BaseEntity()
        {
            DataCriacao = DateTime.Now;
            Ativo = true;
        }

        public void Inativar()
        {
            Ativo = false;
            DataAtualizacao = DateTime.Now;
        }

        public void Ativar()
        {
            Ativo = true;
            DataAtualizacao = DateTime.Now;
        }
    }
}