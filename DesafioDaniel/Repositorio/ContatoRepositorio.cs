using DesafioDaniel.Data;
using DesafioDaniel.Models;

namespace DesafioDaniel.Repositorio
{
    public class ContatoRepositorio : IContatoRepositorio
    {
        private readonly BancoContext context;

        public ContatoRepositorio(BancoContext context)
        {
            this.context = context;
        }

        public ContatoModel Adicionar(ContatoModel contato)
        {
            context.Contatos.Add(contato);
            context.SaveChanges();
            return contato;
        }

        public List<ContatoModel> BuscarTodos()
        {
            return context.Contatos.ToList();
        }

        public ContatoModel BuscarPorId(Guid id)
        {
            return context.Contatos.FirstOrDefault(c => c.Id == id);
        }

        public ContatoModel Atualizar(ContatoModel contato)
        {
            context.Contatos.Update(contato);
            context.SaveChanges();
            return contato;
        }

        public bool Apagar(Guid id)
        {
            var contato = BuscarPorId(id);
            if (contato == null) return false;

            context.Contatos.Remove(contato);
            context.SaveChanges();
            return true;
        }
    }
}