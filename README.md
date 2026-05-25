# ControleFinanceiroMEI

Sistema ASP.NET Core MVC para controle financeiro de MEI em assistência técnica.

## Recursos

- Dashboard financeiro com cards de faturamento, lucro, aparelhos e anual.
- Cadastro, edição e exclusão de serviços.
- Tabela com DataTables, pesquisa dinâmica e filtros.
- Resumo mensal por ano com aparelhos, faturamento e lucro.
- Upload de logo personalizada.
- Layout administrativo responsivo com Bootstrap 5 e tema verde profissional.

## Campos do serviço

- Cliente
- Aparelho
- Valor
- Lucro
- Data do serviço
- Data do pagamento

## Como abrir

Abra o arquivo de solução no Visual Studio:

```text
ControleFinanceiroMEI.sln
```

Para executar pelo terminal:

```powershell
dotnet run --project ControleFinanceiroMEI.csproj
```

Depois acesse a URL exibida no terminal.

## Dados locais

Os serviços cadastrados ficam salvos localmente em:

```text
App_Data/servicos-financeiros.json
```

Esse arquivo está no `.gitignore` para evitar publicar dados reais no GitHub.

Logos enviadas ficam em:

```text
wwwroot/uploads/
```

Essa pasta também fica fora do GitHub por padrão.
