using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Globalization;

class Program
{
    static async Task Main()
    {
        Console.WriteLine("=== Conversor de Moedas (Frankfurter API) ===");

        while (true)
        {
            Console.Write("\nDigite a moeda de origem (ex: USD) ou 'sair' para encerrar: ");
            string? fromInput = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(fromInput)) continue;
            string from = fromInput.Trim().ToUpper();
            if (from == "SAIR") break;

            Console.Write("Digite a moeda de destino (ex: BRL): ");
            string? toInput = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(toInput)) continue;
            string to = toInput.Trim().ToUpper();

            Console.Write("Digite o valor: ");
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input)) continue;

            string valorString = input.Replace(',', '.');
            if (!decimal.TryParse(valorString, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal amount))
            {
                Console.WriteLine("Valor inválido!");
                continue;
            }

            string url = $"https://api.frankfurter.app/latest?amount={amount}&from={from}&to={to}";

            using HttpClient client = new HttpClient();
            try
            {
                string resposta = await client.GetStringAsync(url);
                using JsonDocument doc = JsonDocument.Parse(resposta);

                if (doc.RootElement.TryGetProperty("rates", out JsonElement ratesElement) &&
                    ratesElement.TryGetProperty(to, out JsonElement valorConvertido))
                {
                    decimal resultado = valorConvertido.GetDecimal();
                    Console.WriteLine($"{amount} {from} = {resultado} {to}");
                }
                else
                {
                    Console.WriteLine("Erro: resposta da API inesperada. Verifique se os códigos das moedas estão corretos.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao acessar a API: " + ex.Message);
            }
        }

        Console.WriteLine("\nPrograma encerrado. Obrigado por usar o Conversor de Moedas!");
    }
}

