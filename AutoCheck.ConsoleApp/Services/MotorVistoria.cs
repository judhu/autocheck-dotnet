using AutoCheck.ConsoleApp.Models;

namespace AutoCheck.ConsoleApp.Services;

public class MotorVistoria
{
    public int ObterPontuacao(string status)
    {
        if (status == "Bom")
        {
            return 10;
        }
        else if (status == "Regular")
        {
            return 5;
        }
        else
        {
            return 0;
        }
    }

    public int CalcularPontuacao(Veiculo veiculo)
    {
        int pontuacao = 0;

        foreach (ItemVistoria item in veiculo.VistoriaRealizada)
        {
            pontuacao += ObterPontuacao(item.Status);
        }

        return pontuacao;
    }

    public double CalcularPercentual(Veiculo veiculo)
    {
        int pontuacao = CalcularPontuacao(veiculo);
        int pontuacaoMaxima = veiculo.VistoriaRealizada.Count * 10;

        if (pontuacaoMaxima == 0)
        {
            return 0;
        }

        return (double)pontuacao / pontuacaoMaxima * 100;
    }

    public string Classificar(double percentual)
    {
        if (percentual >= 90)
        {
            return "Aprovado com Excelência";
        }
        else if (percentual >= 60)
        {
            return "Aprovado com Apontamentos";
        }
        else
        {
            return "Reprovado na Vistoria";
        }
    }

    public void ExibirRelatorio(Veiculo veiculo)
    {
        int pontuacao = CalcularPontuacao(veiculo);
        int pontuacaoMaxima = veiculo.VistoriaRealizada.Count * 10;
        double percentual = CalcularPercentual(veiculo);
        string classificacao = Classificar(percentual);

        Console.WriteLine();
        Console.WriteLine("===================================================================");
        Console.WriteLine("              AUTOCHECK .NET - MOTOR DE VISTORIA");
        Console.WriteLine("===================================================================");

        Console.WriteLine();
Console.WriteLine("> DADOS DO VEÍCULO:");

if (veiculo is Carro carro)
{
    Console.WriteLine("  - Tipo: Carro");
    Console.WriteLine($"  - Marca: {veiculo.Marca}");
    Console.WriteLine($"  - Modelo: {veiculo.Modelo}");
    Console.WriteLine($"  - Ano: {veiculo.Ano} | Quilometragem: {veiculo.Quilometragem:N0} km");
    Console.WriteLine($"  - Atributo Específico: {carro.QuantidadePortas} Portas");
}
else if (veiculo is Moto moto)
{
    Console.WriteLine("  - Tipo: Moto");
    Console.WriteLine($"  - Marca: {veiculo.Marca}");
    Console.WriteLine($"  - Modelo: {veiculo.Modelo}");
    Console.WriteLine($"  - Ano: {veiculo.Ano} | Quilometragem: {veiculo.Quilometragem:N0} km");
    Console.WriteLine($"  - Atributo Específico: {moto.Cilindradas} Cilindradas");
}
else if (veiculo is Caminhao caminhao)
{
    Console.WriteLine("  - Tipo: Caminhão");
    Console.WriteLine($"  - Marca: {veiculo.Marca}");
    Console.WriteLine($"  - Modelo: {veiculo.Modelo}");
    Console.WriteLine($"  - Ano: {veiculo.Ano} | Quilometragem: {veiculo.Quilometragem:N0} km");
    Console.WriteLine($"  - Atributo Específico: {caminhao.QuantidadeEixos} Eixos | Cap. Carga: {caminhao.CapacidadeCargaToneladas:F1} Toneladas");
}
        Console.WriteLine();
        Console.WriteLine($"> AVALIAÇÃO DOS ITENS ({veiculo.VistoriaRealizada.Count} ITENS):");

        foreach (ItemVistoria item in veiculo.VistoriaRealizada)
        {
            int pontos = ObterPontuacao(item.Status);

            string simbolo;

            if (item.Status == "Bom")
            {
                simbolo = "[OK]";
            }
            else if (item.Status == "Regular")
            {
                simbolo = "[!]";
            }
            else
            {
                simbolo = "[X]";
            }

            Console.WriteLine(
                $"  {simbolo} {item.Nome} - Status: {item.Status} ({pontos} pts)"
            );
        }

        Console.WriteLine();
        Console.WriteLine("> RESUMO DA PONTUAÇÃO:");
        Console.WriteLine($"  - Pontuação Atingida: {pontuacao} de {pontuacaoMaxima} pontos");
        Console.WriteLine($"  - Percentual de Aprovação: {percentual:F1}%");
        Console.WriteLine($"  - Classificação Final: [ {classificacao.ToUpper()} ]");

        Console.WriteLine();
        Console.WriteLine("> RELATÓRIO DE MANUTENÇÃO E RECOMENDAÇÕES:");

        bool encontrouPendencia = false;

        foreach (ItemVistoria item in veiculo.VistoriaRealizada)
        {
            if (item.Status == "Ruim")
            {
                encontrouPendencia = true;
                Console.WriteLine(
                    $"  [CRÍTICO] {item.Nome}: realizar troca ou reparo obrigatório."
                );
            }
        }

        foreach (ItemVistoria item in veiculo.VistoriaRealizada)
        {
            if (item.Status == "Regular")
            {
                encontrouPendencia = true;
                Console.WriteLine(
                    $"  [ATENÇÃO] {item.Nome}: realizar revisão preventiva."
                );
            }
        }

        if (!encontrouPendencia)
        {
            Console.WriteLine("  [OK] Nenhuma pendência identificada.");
        }

        Console.WriteLine();
        Console.WriteLine();
Console.WriteLine("> RELATÓRIO DE MANUTENÇÃO E RECOMENDAÇÕES DA OFICINA:");

bool encontrouRuim = false;
bool encontrouRegular = false;

// Itens críticos
foreach (ItemVistoria item in veiculo.VistoriaRealizada)
{
    if (item.Status == "Ruim")
    {
        encontrouRuim = true;
    }
}

if (encontrouRuim)
{
    Console.WriteLine();
    Console.WriteLine("  🔴 ITENS CRÍTICOS / REPROVADOS (AÇÃO IMEDIATA):");

    foreach (ItemVistoria item in veiculo.VistoriaRealizada)
    {
        if (item.Status == "Ruim")
        {
            Console.WriteLine(
                $"     - {item.Nome}: realizar troca ou reparo obrigatório."
            );
        }
    }
}

// Itens regulares
foreach (ItemVistoria item in veiculo.VistoriaRealizada)
{
    if (item.Status == "Regular")
    {
        encontrouRegular = true;
    }
}

if (encontrouRegular)
{
    Console.WriteLine();
    Console.WriteLine("  🟡 ITENS DE ATENÇÃO (REVISÃO PREVENTIVA):");

    foreach (ItemVistoria item in veiculo.VistoriaRealizada)
    {
        if (item.Status == "Regular")
        {
            Console.WriteLine(
                $"     - {item.Nome}: realizar revisão preventiva."
            );
        }
    }
}

if (!encontrouRuim && !encontrouRegular)
{
    Console.WriteLine();
    Console.WriteLine(
        "  🟢 Nenhuma pendência mecânica identificada. Veículo liberado para operação!"
    );
}

Console.WriteLine();
Console.WriteLine("===================================================================");
    }
}