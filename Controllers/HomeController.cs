using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Linq;
using System.Globalization;
using Exemplo01.Models;
using Microsoft.AspNetCore.Mvc;

namespace Exemplo01.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Variables()
        {
            string retorno = string.Empty;

            //escrita implícita
            int userCount = 10;

            //Tipo de anotação
            int totalUsers;
            totalUsers = 20;

            //Constante
            const int interestRate = 5;

            retorno += $"Contagem de usuários: {userCount}\n";
            retorno += $"Total de usuários: {totalUsers}\n";
            retorno += $"Taxa de juros: {interestRate}%\n";

            return View("Variables", retorno);
        }


        [HttpGet]
        public IActionResult Isaias()
        {
            string retorno = string.Empty;

            string name = "Isaias Morais";
            int idade = 20;
            string cidade = "Videira";
            string cor = "Verde";
            string email = "xaolinmatadordeporco@yahoo.com";
            string pais = "Bostil"; 
            

            retorno += $"Nome: {name}\n";
            retorno += $"Idade: {idade}\n";
            retorno += $"Cidade: {cidade}\n";
            retorno += $"Cor: {cor}\n";
            retorno += $"Email: {email}\n";
            retorno += $"País: {pais}\n";


            return View("Isaias", retorno);
        }
        [HttpGet]
        public async Task<IActionResult> Numbers()
        {
            string retorno = string.Empty;

            retorno += $"Valor máximo para int: {int.MaxValue}<br/>";
            retorno += $"Valor mínimo para int: {int.MinValue}<br/>";
            retorno += $"Valor máximo para double: {double.MaxValue}<br/>";
            retorno += $"Valor mínimo para double: {double.MinValue}<br/>";
            retorno += $"Valor máximo para decimal: {decimal.MaxValue}<br/>";
            retorno += $"Valor mínimo para decimal: {decimal.MinValue}<br/>";
            retorno += $"Valor máximo para long: {long.MaxValue}<br/>";
            retorno += $"Valor mínimo para long: {long.MinValue}<br/>";
            retorno += $"Valor máximo para float: {float.MaxValue}<br/>";
            retorno += $"Valor mínimo para float: {float.MinValue}<br/>";
            retorno += $"Valor máximo para short: {short.MaxValue}<br/>";
            retorno += $"Valor mínimo para short: {short.MinValue}<br/>";
            retorno += $"Valor máximo para sbyte: {sbyte.MaxValue}<br/>";
            retorno += $"Valor mínimo para sbyte: {sbyte.MinValue}<br/>";
            retorno += $"Valor máximo para uint: {uint.MaxValue}<br/>";
            retorno += $"Valor mínimo para uint: {uint.MinValue}<br/>";

            return View("Numbers", retorno);
        }

        [HttpGet]

        public async Task<IActionResult> Dictionary()
        {
            // Dicionário exibido pela view: chave numérica, valor "Nome - Nota"
            var data = new Dictionary<int, string>();

            // Conjunto de 10 alunos com notas de exemplo
            var samples = new List<(string Nome, double Nota)>
            {
                ("Ana", 8.5), ("João", 6.0), ("Carlos", 4.2), ("Mariana", 7.5), ("Pedro", 5.5),
                ("Lúcia", 9.0), ("Rafaela", 6.8), ("Bruno", 7.0), ("Fernanda", 8.0), ("Lucas", 4.9)
            };

            // Permite passar dados via textarea ou query string no formato:
            // Ana:8.5;Joao:6.0;Carlos:4.2 ou linhas separadas
            var raw = Request.Query["data"].ToString();

            if (!string.IsNullOrWhiteSpace(raw))
            {
                var notas = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
                var entries = raw.Split(new[] { '\n', ';' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var e in entries)
                {
                    var parts = e.Split(new char[] { ':', '=' }, 2);
                    if (parts.Length != 2) continue;
                    var nome = parts[0].Trim();
                    if (double.TryParse(parts[1].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var nota))
                    {
                        notas[nome] = nota;
                    }
                }

                int i = 1;
                foreach (var kv in notas)
                {
                    data.Add(i++, $"{kv.Key} - {kv.Value.ToString(CultureInfo.InvariantCulture)}");
                }

                // Calcula relatório e disponibiliza para a view
                if (notas.Count > 0)
                {
                    var media = notas.Values.Average();
                    var maior = notas.Values.Max();
                    var menor = notas.Values.Min();
                    var aprovados = notas.Values.Count(v => v >= 7.0);
                    var recuperacao = notas.Values.Count(v => v >= 5.0 && v < 7.0);
                    var reprovados = notas.Values.Count(v => v < 5.0);

                    string report = "Relatório de notas da turma:\n";
                    report += "-------------------------\n";
                    foreach (var kv in notas)
                    {
                        report += $"{kv.Key}: {kv.Value.ToString(CultureInfo.InvariantCulture)}\n";
                    }
                    report += "-------------------------\n";
                    report += $"Média da turma: {media.ToString(CultureInfo.InvariantCulture)}\n";
                    report += $"Maior nota: {maior.ToString(CultureInfo.InvariantCulture)}\n";
                    report += $"Menor nota: {menor.ToString(CultureInfo.InvariantCulture)}\n";
                    report += $"Aprovados (>=7): {aprovados}\n";
                    report += $"Recuperação (5 - 6.9): {recuperacao}\n";
                    report += $"Reprovados (<5): {reprovados}\n";

                    ViewBag.Report = report;
                }
                else
                {
                    ViewBag.Report = string.Empty;
                }
            }
            else
            {
                int i = 1;
                foreach (var s in samples)
                {
                    data.Add(i++, $"{s.Nome} - {s.Nota.ToString(CultureInfo.InvariantCulture)}");
                }
                ViewBag.Report = string.Empty;
            }

            return View("Dictionary", data);

        }



        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
