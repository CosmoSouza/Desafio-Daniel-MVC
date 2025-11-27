using DesafioDaniel.Models;

namespace DesafioDaniel.Repositorio
{
    public class ContatoRepositorio : IContatoRepositorio
    {
        private readonly List<ContatoModel> _contatos = new();
        private int _proximoId = 1;

        // Construtor normal: roda uma vez só porque vamos usar Singleton
        public ContatoRepositorio()
        {
            // Dados iniciais em memória
            _contatos.Add(new ContatoModel
            {
                Id = _proximoId++,
                Nome = "Mark",
                Email = "mark@gmail.com",
                Celular = "45 909837284"
            });

            _contatos.Add(new ContatoModel
            {
                Id = _proximoId++,
                Nome = "Jacob",
                Email = "jacob@gmail.com",
                Celular = "47 90392893"
            });

            _contatos.Add(new ContatoModel
            {
                Id = _proximoId++,
                Nome = "John",
                Email = "john@gmail.com",
                Celular = "47 99834569"
            });
        }

        public List<ContatoModel> BuscarTodos()
        {
            return _contatos;
        }

        public ContatoModel BuscarPorId(int id)
        {
            return _contatos.FirstOrDefault(x => x.Id == id);
        }

        public ContatoModel Adicionar(ContatoModel contato)
        {
            contato.Id = _proximoId++;
            _contatos.Add(contato);
            return contato;
        }

        public ContatoModel Atualizar(ContatoModel contato)
        {
            var contatoExistente = BuscarPorId(contato.Id);

            if (contatoExistente == null)
                return null;

            contatoExistente.Nome = contato.Nome;
            contatoExistente.Email = contato.Email;
            contatoExistente.Celular = contato.Celular;

            return contatoExistente;
        }

        public bool Apagar(int id)
        {
            var contato = BuscarPorId(id);

            if (contato == null)
                return false;

            _contatos.Remove(contato);
            return true;
        }
    }
}
