using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using progeto_css_Gomes.Models;

namespace progeto_css_Gomes.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Cadastro_Carro()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Cadastro_Carro(int numero, string modelo, string marca, int ano, double preco)
        {

            if (string.IsNullOrEmpty(modelo) || string.IsNullOrEmpty(marca) || numero <= 0 || preco <= 0 || ano <= 0)
            {
                ViewData["Mensagem"] = "Por favor, preencha todos os campos corretamente.";
            }
            string connectionString = "server=localhost;database=concessionaria;user=root;password=123456;";
            string query = "INSERT INTO Tcarros (numero, modelo, marca, preco, ano) VALUES (@numero, @modelo, @marca, @preco, @ano)";
            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@numero", numero);
                command.Parameters.AddWithValue("@modelo", modelo);
                command.Parameters.AddWithValue("@marca", marca);
                command.Parameters.AddWithValue("@preco", preco);
                command.Parameters.AddWithValue("@ano", ano);

                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();

                ViewData["Menssagem"] = linhasAfetadas > 0
                    ? "Usuário cadastrado com sucesso!"
                    : "Falha ao cadastrar o usuário.";
            }
            catch (Exception ex)
            {
                ViewData["Menssagem"] = $"Erro ao cadastrar o usuario: {ex.Message}";
            }
            return View();
        }
        public IActionResult EditarC()
        {
            return View();
        }
        [HttpPost]
        public IActionResult EditarC(string )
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
