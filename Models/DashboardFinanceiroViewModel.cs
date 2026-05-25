namespace ControleFinanceiroMEI.Models;

public class DashboardFinanceiroViewModel
{
    public ServicoFinanceiro NovoServico { get; set; } = new();
    public IReadOnlyList<ServicoFinanceiro> Servicos { get; set; } = [];
    public IReadOnlyList<ResumoMensalViewModel> ResumoMensal { get; set; } = [];
    public IReadOnlyList<int> AnosDisponiveis { get; set; } = [];

    public int MesSelecionado { get; set; } = DateTime.Today.Month;
    public int AnoSelecionado { get; set; } = DateTime.Today.Year;
    public string? Busca { get; set; }
    public string? Cliente { get; set; }
    public string? Aparelho { get; set; }
    public decimal? ValorMinimo { get; set; }
    public decimal? ValorMaximo { get; set; }
    public DateTime? Data { get; set; }

    public decimal FaturamentoMensal { get; set; }
    public decimal LucroMensal { get; set; }
    public decimal FaturamentoAnual { get; set; }
    public decimal LucroAnual { get; set; }
    public int TotalAparelhos { get; set; }
    public int TotalServicosMes { get; set; }
}

public class ResumoMensalViewModel
{
    public int Mes { get; set; }
    public string NomeMes { get; set; } = string.Empty;
    public int TotalAparelhos { get; set; }
    public decimal Faturamento { get; set; }
    public decimal Lucro { get; set; }
}
