using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using myfinance_web_dotnet.Models;
using myfinance_web_dotnet_domain.Entities;
using myfinance_web_dotnet_service.Interfaces;

namespace myfinance_web_dotnet.Controllers
{
    [Route("[controller]")]
    public class TransacaoController : Controller
    {
        private readonly ILogger<TransacaoController> _logger;
        private readonly ITransacaoService _transacaoService;
        private readonly IPlanoContaService _planoContaService;

        public TransacaoController(
            ILogger<TransacaoController> logger,
            ITransacaoService transacaoService,
            IPlanoContaService planoContaService)
        {
            _logger = logger;
            _transacaoService = transacaoService;
            _planoContaService = planoContaService;
        }

        private List<SelectListItem> CarregarPlanoContas()
        {
            return _planoContaService
                .ListarRegistros()
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.Descricao
                })
                .ToList();
        }

        [HttpGet("Index")]
        public IActionResult Index()
        {
            var lista = _transacaoService.ListarRegistros();

            List<TransacaoModel> model = new();

            foreach (var item in lista)
            {
                model.Add(new TransacaoModel
                {
                    Id = item.Id,
                    Historico = item.Historico,
                    Data = item.Data,
                    Valor = item.Valor,
                    PlanoContaId = item.PlanoContaId,
                    Tipo = item.PlanoConta?.Tipo
                });
            }

            return View(model);
        }

        [HttpGet("Cadastrar")]
        [HttpGet("Cadastrar/{id}")]
        public IActionResult Cadastrar(int? id)
        {
            if (id.HasValue)
            {
                var transacao = _transacaoService.RetornarRegistro(id.Value);

                if (transacao == null)
                    return NotFound();

                var model = new TransacaoModel
                {
                    Id = transacao.Id,
                    Historico = transacao.Historico,
                    Data = transacao.Data,
                    Valor = transacao.Valor,
                    PlanoContaId = transacao.PlanoContaId,
                    Tipo = transacao.PlanoConta?.Tipo,
                    PlanoConta = CarregarPlanoContas()
                };

                return View(model);
            }

            return View(new TransacaoModel
            {
                Data = DateTime.Today,
                PlanoConta = CarregarPlanoContas()
            });
        }

        [HttpPost("Cadastrar")]
        [ValidateAntiForgeryToken]
        public IActionResult Cadastrar(TransacaoModel model)
        {
            if (!ModelState.IsValid)
            {
                model.PlanoConta = CarregarPlanoContas();
                return View(model);
            }

            var entidade = new Transacao
            {
                Id = model.Id,
                Historico = model.Historico,
                Data = model.Data,
                Valor = model.Valor,
                PlanoContaId = model.PlanoContaId
            };

            _transacaoService.Cadastrar(entidade);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet("Excluir/{id}")]
        public IActionResult Excluir(int id)
        {
            _transacaoService.Excluir(id);
            return RedirectToAction(nameof(Index));
        }
    }
}