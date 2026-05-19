using EjerciciosRazorMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace EjerciciosRazorMVC.Controllers
{
    public class BinomioController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(new BinomioModel());
        }

        [HttpPost]
        public IActionResult Index(BinomioModel model)
        {
            double ax = model.A * model.X;
            double by = model.B * model.Y;

            model.Resultado = Math.Pow(ax + by, model.N);

            model.Desarrollo = "";

            for (int k = 0; k <= model.N; k++)
            {
                double combinacion = Factorial(model.N) / (Factorial(k) * Factorial(model.N - k));
                double termino = combinacion * Math.Pow(ax, model.N - k) * Math.Pow(by, k);

                model.Desarrollo += $"Término {k + 1}: {termino}\n";
            }

            return View(model);
        }

        private double Factorial(int numero)
        {
            double resultado = 1;

            for (int i = 1; i <= numero; i++)
            {
                resultado *= i;
            }

            return resultado;
        }
    }
}