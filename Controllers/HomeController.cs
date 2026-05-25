using System.Diagnostics;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using ControleFinanceiroMEI.Models;
using ControleFinanceiroMEI.Services;

namespace ControleFinanceiroMEI.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ServicoFinanceiroStore _store;
    private readonly IWebHostEnvironment _environment;

    public HomeController(ILogger<HomeController> logger, ServicoFinanceiroStore store, IWebHostEnvironment environment)
    {
        _logger = logger;
        _store = store;
        _environment = environment;
    }

    public IActionResult Index(
        int? mes,
        int? ano,
        string? busca,
        string? cliente,
        string? aparelho,
        decimal? valorMinimo,
        decimal? valorMaximo,
        DateTime? data)
    {
        var hoje = DateTime.Today;
        var mesSelecionado = mes.GetValueOrDefault(hoje.Month);
        var anoSelecionado = ano.GetValueOrDefault(hoje.Year);
        var servicos = _store.Listar();
        var filtrados = AplicarFiltros(servicos, busca, cliente, aparelho, valorMinimo, valorMaximo, data);
        var servicosDoAno = servicos.Where(servico => servico.DataPagamento.Year == anoSelecionado).ToList();
        var servicosDoMes = servicosDoAno
            .Where(servico => servico.DataPagamento.Month == mesSelecionado)
            .ToList();

        var model = new DashboardFinanceiroViewModel
        {
            NovoServico = new ServicoFinanceiro
            {
                DataServico = hoje,
                DataPagamento = hoje
            },
            Servicos = filtrados,
            ResumoMensal = CriarResumoMensal(servicosDoAno),
            AnosDisponiveis = servicos
                .Select(servico => servico.DataPagamento.Year)
                .Append(hoje.Year)
                .Distinct()
                .OrderByDescending(item => item)
                .ToList(),
            MesSelecionado = mesSelecionado,
            AnoSelecionado = anoSelecionado,
            Busca = busca,
            Cliente = cliente,
            Aparelho = aparelho,
            ValorMinimo = valorMinimo,
            ValorMaximo = valorMaximo,
            Data = data,
            FaturamentoMensal = servicosDoMes.Sum(servico => servico.Valor),
            LucroMensal = servicosDoMes.Sum(servico => servico.Lucro),
            FaturamentoAnual = servicosDoAno.Sum(servico => servico.Valor),
            LucroAnual = servicosDoAno.Sum(servico => servico.Lucro),
            TotalAparelhos = servicosDoMes.Count,
            TotalServicosMes = servicosDoMes.Count
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Criar(DashboardFinanceiroViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var servicos = _store.Listar();
            model.Servicos = AplicarFiltros(servicos, model.Busca, model.Cliente, model.Aparelho, model.ValorMinimo, model.ValorMaximo, model.Data);
            model.ResumoMensal = CriarResumoMensal(servicos.Where(servico => servico.DataPagamento.Year == model.AnoSelecionado).ToList());
            model.AnosDisponiveis = servicos
                .Select(servico => servico.DataPagamento.Year)
                .Append(DateTime.Today.Year)
                .Distinct()
                .OrderByDescending(item => item)
                .ToList();

            return View("Index", model);
        }

        _store.Adicionar(model.NovoServico);

        return RedirectToAction(nameof(Index), new { mes = model.NovoServico.DataPagamento.Month, ano = model.NovoServico.DataPagamento.Year });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remover(int id, int mes, int ano)
    {
        _store.Remover(id);

        return RedirectToAction(nameof(Index), new { mes, ano });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Editar(ServicoFinanceiro servico)
    {
        if (!ModelState.IsValid)
        {
            return RedirectToAction(nameof(Index), new { mes = servico.DataPagamento.Month, ano = servico.DataPagamento.Year });
        }

        _store.Atualizar(servico);

        return RedirectToAction(nameof(Index), new { mes = servico.DataPagamento.Month, ano = servico.DataPagamento.Year });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AtualizarLogo(IFormFile? logo)
    {
        if (logo is null || logo.Length == 0)
        {
            TempData["LogoMessage"] = "Selecione uma imagem para atualizar a logo.";
            return RedirectToConfiguracoes();
        }

        var extensao = Path.GetExtension(logo.FileName).ToLowerInvariant();
        var extensoesPermitidas = new HashSet<string> { ".png", ".jpg", ".jpeg", ".webp", ".gif" };

        if (!extensoesPermitidas.Contains(extensao))
        {
            TempData["LogoMessage"] = "Use uma imagem PNG, JPG, JPEG, WEBP ou GIF.";
            return RedirectToConfiguracoes();
        }

        if (logo.Length > 2 * 1024 * 1024)
        {
            TempData["LogoMessage"] = "A logo deve ter no maximo 2 MB.";
            return RedirectToConfiguracoes();
        }

        var uploadPath = Path.Combine(_environment.WebRootPath, "uploads");
        Directory.CreateDirectory(uploadPath);

        foreach (var arquivoExistente in Directory.GetFiles(uploadPath, "logo.*"))
        {
            System.IO.File.Delete(arquivoExistente);
        }

        var logoPath = Path.Combine(uploadPath, $"logo{extensao}");

        await using (var stream = System.IO.File.Create(logoPath))
        {
            await logo.CopyToAsync(stream);
        }

        TempData["LogoMessage"] = "Logo atualizada com sucesso.";

        return RedirectToConfiguracoes();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private IActionResult RedirectToConfiguracoes()
    {
        return Redirect($"{Url.Action(nameof(Index))}#configuracoes");
    }

    private static IReadOnlyList<ServicoFinanceiro> AplicarFiltros(
        IReadOnlyList<ServicoFinanceiro> servicos,
        string? busca,
        string? cliente,
        string? aparelho,
        decimal? valorMinimo,
        decimal? valorMaximo,
        DateTime? data)
    {
        var resultado = servicos.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var normalizedBusca = busca.Replace(".", string.Empty).Replace(",", ".");

            resultado = resultado.Where(servico =>
                servico.Cliente.Contains(busca, StringComparison.OrdinalIgnoreCase) ||
                servico.Aparelho.Contains(busca, StringComparison.OrdinalIgnoreCase) ||
                servico.Valor.ToString("0.##").Contains(normalizedBusca, StringComparison.OrdinalIgnoreCase) ||
                servico.Lucro.ToString("0.##").Contains(normalizedBusca, StringComparison.OrdinalIgnoreCase) ||
                servico.DataServico.ToString("dd/MM/yyyy").Contains(busca, StringComparison.OrdinalIgnoreCase) ||
                servico.DataServico.ToString("yyyy-MM-dd").Contains(busca, StringComparison.OrdinalIgnoreCase) ||
                servico.DataPagamento.ToString("yyyy-MM-dd").Contains(busca, StringComparison.OrdinalIgnoreCase) ||
                servico.DataPagamento.ToString("dd/MM/yyyy").Contains(busca, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(cliente))
        {
            resultado = resultado.Where(servico => servico.Cliente.Contains(cliente, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(aparelho))
        {
            resultado = resultado.Where(servico => servico.Aparelho.Contains(aparelho, StringComparison.OrdinalIgnoreCase));
        }

        if (valorMinimo.HasValue)
        {
            resultado = resultado.Where(servico => servico.Valor >= valorMinimo.Value);
        }

        if (valorMaximo.HasValue)
        {
            resultado = resultado.Where(servico => servico.Valor <= valorMaximo.Value);
        }

        if (data.HasValue)
        {
            resultado = resultado.Where(servico => servico.DataServico.Date == data.Value.Date || servico.DataPagamento.Date == data.Value.Date);
        }

        return resultado.ToList();
    }

    private static IReadOnlyList<ResumoMensalViewModel> CriarResumoMensal(IReadOnlyList<ServicoFinanceiro> servicosDoAno)
    {
        var cultura = CultureInfo.GetCultureInfo("pt-BR");

        return Enumerable.Range(1, 12)
            .Select(mes =>
            {
                var servicosDoMes = servicosDoAno
                    .Where(servico => servico.DataPagamento.Month == mes)
                    .ToList();

                return new ResumoMensalViewModel
                {
                    Mes = mes,
                    NomeMes = cultura.TextInfo.ToTitleCase(cultura.DateTimeFormat.GetMonthName(mes)),
                    TotalAparelhos = servicosDoMes.Count,
                    Faturamento = servicosDoMes.Sum(servico => servico.Valor),
                    Lucro = servicosDoMes.Sum(servico => servico.Lucro)
                };
            })
            .ToList();
    }
}
