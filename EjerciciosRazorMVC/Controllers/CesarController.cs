using EjerciciosRazorMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace EjerciciosRazorMVC.Controllers
{
    public class CesarController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(new CesarModel());
        }

        [HttpPost]
        public IActionResult Index(CesarModel model)
        {
            string alfabeto = "ABCDEFGHIJKLMNÑOPQRSTUVWXYZ";
            string resultado = "";

            int desplazamiento = model.N % alfabeto.Length;

            foreach (char caracter in model.Mensaje.ToUpper())
            {
                int indice = alfabeto.IndexOf(caracter);

                if (indice == -1)
                {
                    resultado += caracter;
                }
                else
                {
                    int nuevoIndice;

                    if (model.Accion == "Codificar")
                    {
                        nuevoIndice = (indice + desplazamiento) % alfabeto.Length;
                    }
                    else
                    {
                        nuevoIndice = (indice - desplazamiento + alfabeto.Length) % alfabeto.Length;
                    }

                    resultado += alfabeto[nuevoIndice];
                }
            }

            model.Resultado = resultado;

            return View(model);
        }
    }
}