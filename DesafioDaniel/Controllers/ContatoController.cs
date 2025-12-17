using DesafioDaniel.Models;
using DesafioDaniel.Repositorio;
using Microsoft.AspNetCore.Mvc;

namespace DesafioDaniel.Controllers
{
    public class ContatoController : Controller
    {
        private readonly IContatoRepositorio contatoRepositorio;

        public ContatoController(IContatoRepositorio contatoRepositorio)
        {

            this.contatoRepositorio = contatoRepositorio;
        }

        public IActionResult Index()
        {
            var contatos = contatoRepositorio.BuscarTodos();
            return View(contatos);
        }

        public IActionResult Criar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Criar(ContatoModel contato)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    contatoRepositorio.Adicionar(contato);
                    TempData["MensagemSucesso"] = "Contato criado com sucesso!";
                    return RedirectToAction("Index");
                }

                return View(contato);
            }
            catch (System.Exception erro)
            {
                TempData["MensagemErro"] = $"Ops, nao conseguimos cadastrar seu contato, tente novamente, detalhe do erro: {erro}";
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public IActionResult Editar(Guid id)
        {
            var contato = contatoRepositorio.BuscarPorId(id);
            return View(contato);
        }

        [HttpPost]
        public IActionResult Editar(ContatoModel contato)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Se chegou aqui tá tudo válido, então atualiza
                    contatoRepositorio.Atualizar(contato);
                    TempData["MensagemSucesso"] = "Contato alterado com sucesso!";
                    return RedirectToAction("Index");
                }

                return View("Editar", contato);
            }
            catch (System.Exception erro)
            {
                TempData["MensagemErro"] = $"Ops!nao conseguimos cadastrar seu contato, tente novamente, detalhe do erro {erro.Message}";
                return RedirectToAction("Index");
            }

        }

        public IActionResult ApagarConfirmacao(Guid id)
        {
            var contato = contatoRepositorio.BuscarPorId(id);
            return View(contato);
        }

        [HttpPost]
        public IActionResult Apagar(Guid id)
        {
            try
                            {
                bool apagado = contatoRepositorio.Apagar(id);
                if (apagado)
                {
                    TempData["MensagemSucesso"] = "Contato apagado com sucesso!";
                }
                else
                {
                    TempData["MensagemErro"] = "Ops! Nao conseguimos apagar seu contato.";
                }
            }
            catch (System.Exception erro)
            {
                TempData["MensagemErro"] = $"Ops! Nao conseguimos apagar seu contato, tente novamente, detalhe do erro: {erro.Message}";
            }
            contatoRepositorio.Apagar(id);
            return RedirectToAction("Index");
        }
    }
}
