using ControleFinanceiroMEI.Models;
using System.Text.Json;

namespace ControleFinanceiroMEI.Services;

public class ServicoFinanceiroStore
{
    private readonly string _dataFilePath;
    private readonly List<ServicoFinanceiro> _servicos;
    private readonly object _syncRoot = new();
    private int _nextId;

    public ServicoFinanceiroStore(IWebHostEnvironment environment)
    {
        var appDataPath = Path.Combine(environment.ContentRootPath, "App_Data");
        Directory.CreateDirectory(appDataPath);

        _dataFilePath = Path.Combine(appDataPath, "servicos-financeiros.json");
        _servicos = LoadServices();
        _nextId = _servicos.Count == 0 ? 1 : _servicos.Max(servico => servico.Id) + 1;
    }

    public IReadOnlyList<ServicoFinanceiro> Listar()
    {
        lock (_syncRoot)
        {
            return _servicos
                .OrderByDescending(servico => servico.DataPagamento)
                .ThenByDescending(servico => servico.Id)
                .Select(Clone)
                .ToList();
        }
    }

    public void Adicionar(ServicoFinanceiro servico)
    {
        lock (_syncRoot)
        {
            servico.Id = _nextId++;
            _servicos.Add(Clone(servico));
            Salvar();
        }
    }

    public bool Atualizar(ServicoFinanceiro servicoAtualizado)
    {
        lock (_syncRoot)
        {
            var index = _servicos.FindIndex(servico => servico.Id == servicoAtualizado.Id);

            if (index < 0)
            {
                return false;
            }

            _servicos[index] = Clone(servicoAtualizado);
            Salvar();

            return true;
        }
    }

    public void Remover(int id)
    {
        lock (_syncRoot)
        {
            var servico = _servicos.FirstOrDefault(item => item.Id == id);

            if (servico is not null)
            {
                _servicos.Remove(servico);
                Salvar();
            }
        }
    }

    private List<ServicoFinanceiro> LoadServices()
    {
        if (!File.Exists(_dataFilePath))
        {
            var servicosIniciais = CriarServicosIniciais();
            File.WriteAllText(_dataFilePath, JsonSerializer.Serialize(servicosIniciais, JsonOptions));

            return servicosIniciais;
        }

        var json = File.ReadAllText(_dataFilePath);

        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        return JsonSerializer.Deserialize<List<ServicoFinanceiro>>(json, JsonOptions) ?? [];
    }

    private void Salvar()
    {
        File.WriteAllText(_dataFilePath, JsonSerializer.Serialize(_servicos, JsonOptions));
    }

    private static JsonSerializerOptions JsonOptions => new()
    {
        WriteIndented = true
    };

    private static List<ServicoFinanceiro> CriarServicosIniciais() =>
    [
        new()
        {
            Id = 1,
            Cliente = "Mariana Souza",
            Aparelho = "iPhone 12",
            Valor = 420,
            Lucro = 185,
            DataServico = DateTime.Today.AddDays(-18),
            DataPagamento = DateTime.Today.AddDays(-16)
        },
        new()
        {
            Id = 2,
            Cliente = "Carlos Lima",
            Aparelho = "Notebook Dell Inspiron",
            Valor = 680,
            Lucro = 310,
            DataServico = DateTime.Today.AddDays(-9),
            DataPagamento = DateTime.Today.AddDays(-8)
        },
        new()
        {
            Id = 3,
            Cliente = "Ana Pereira",
            Aparelho = "Samsung Galaxy A54",
            Valor = 260,
            Lucro = 120,
            DataServico = DateTime.Today.AddDays(-3),
            DataPagamento = DateTime.Today.AddDays(-2)
        }
    ];

    private static ServicoFinanceiro Clone(ServicoFinanceiro servico) => new()
    {
        Id = servico.Id,
        Cliente = servico.Cliente,
        Aparelho = servico.Aparelho,
        Valor = servico.Valor,
        Lucro = servico.Lucro,
        DataServico = servico.DataServico,
        DataPagamento = servico.DataPagamento
    };
}
