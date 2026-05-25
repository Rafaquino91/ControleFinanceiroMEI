using System.ComponentModel.DataAnnotations;

namespace ControleFinanceiroMEI.Models;

public class ServicoFinanceiro
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o cliente.")]
    [StringLength(120)]
    public string Cliente { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o aparelho.")]
    [StringLength(120)]
    public string Aparelho { get; set; } = string.Empty;

    [Range(0.01, 999999.99, ErrorMessage = "Informe um valor válido.")]
    public decimal Valor { get; set; }

    [Range(0, 999999.99, ErrorMessage = "Informe um lucro válido.")]
    public decimal Lucro { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Data do serviço")]
    public DateTime DataServico { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    [Display(Name = "Data do pagamento")]
    public DateTime DataPagamento { get; set; } = DateTime.Today;
}
