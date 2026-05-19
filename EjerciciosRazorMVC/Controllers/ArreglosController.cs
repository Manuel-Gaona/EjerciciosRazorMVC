using EjerciciosRazorMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace EjerciciosRazorMVC.Controllers
{
    public class ArreglosController : Controller
    {
        public IActionResult Index()
        {
            ArreglosModel model = new ArreglosModel();

            Random random = new Random();

            model.Numeros = new List<int>();

            for (int i = 0; i < 20; i++)
            {
                model.Numeros.Add(random.Next(0, 101));
            }

            model.Suma = model.Numeros.Sum();
            model.Promedio = model.Numeros.Average();

            model.Ordenados = model.Numeros.OrderBy(n => n).ToList();

            int mitad = model.Ordenados.Count / 2;
            model.Mediana = (model.Ordenados[mitad - 1] + model.Ordenados[mitad]) / 2.0;

            int mayorRepeticion = model.Numeros
                .GroupBy(n => n)
                .Max(g => g.Count());

            model.Moda = model.Numeros
                .GroupBy(n => n)
                .Where(g => g.Count() == mayorRepeticion)
                .Select(g => g.Key)
                .ToList();

            return View(model);
        }
    }
}