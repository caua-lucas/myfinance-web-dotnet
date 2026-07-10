using Microsoft.AspNetCore.Mvc;
using myfinance_web_dotnet.Models;
using myfinance_web_dotnet_domain.Entities;
using myfinance_web_dotnet_service.Interfaces;

namespace myfinance_web_dotnet.Controllers
{
    [Route("[controller]")]
    public class PlanoContaController : Controller
    {
        private readonly ILogger<PlanoContaController> _logger;
        private readonly IPlanoContaService _planoContaService;

        public PlanoContaController(
            ILogger<PlanoContaController> logger,
            IPlanoContaService planoContaService)
        {
            _logger = logger;
            _planoContaService = planoContaService;
        }

        // GET: /PlanoConta/Index
        [HttpGet("Index")]
        public IActionResult Index()
        {
            var listaPlanoContas = _planoContaService.ListarRegistros();

            List<PlanoContaModel> listaPlanoContaModel = new List<PlanoContaModel>();

            foreach (var item in listaPlanoContas)
            {
                listaPlanoContaModel.Add(new PlanoContaModel
                {
                    Id = item.Id,
                    Descricao = item.Descricao,
                    Tipo = item.Tipo
                });
            }

            ViewBag.ListaPlanoConta = listaPlanoContaModel;

            return View();
        }


        // GET: /PlanoConta/Cadastrar
        [HttpGet("Cadastrar")]
        [HttpGet("Cadastrar/{id}")]
        public IActionResult Cadastrar(int? id)
        {
            if (id.HasValue)
            {
                var planoConta = _planoContaService.RetornarRegistro(id.Value);

                if (planoConta == null)
                {
                    return NotFound();
                }

                var planoContaModel = new PlanoContaModel
                {
                    Id = planoConta.Id,
                    Descricao = planoConta.Descricao,
                    Tipo = planoConta.Tipo
                };

                return View(planoContaModel);
            }

            return View(new PlanoContaModel());
        }


        // POST: /PlanoConta/Cadastrar
        [HttpPost("Cadastrar")]
        [ValidateAntiForgeryToken]
        public IActionResult Cadastrar(PlanoContaModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var planoConta = new PlanoConta
            {
                Id = model.Id,
                Descricao = model.Descricao,
                Tipo = model.Tipo
            };

            _planoContaService.Cadastrar(planoConta);

            return RedirectToAction("Index");
        }


        // GET: /PlanoConta/Excluir/{id}
        [HttpGet("Excluir/{id}")]
        public IActionResult Excluir(int? id)
        {
            if (!id.HasValue)
            {
                return NotFound();
            }

            _planoContaService.Excluir(id.Value);

            return RedirectToAction("Index");
        }


        // Página de erro
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error");
        }
    }
}