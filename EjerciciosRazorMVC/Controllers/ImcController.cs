using EjerciciosRazorMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace EjerciciosRazorMVC.Controllers
{
    public class ImcController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(new ImcModel());
        }

        [HttpPost]
        public IActionResult Index(ImcModel model)
        {
            if (model.Peso > 0 && model.Altura > 0)
            {
                model.Resultado = model.Peso / (model.Altura * model.Altura);

                if (model.Resultado < 18)
                {
                    model.Clasificacion = "Peso Bajo";
                    model.Imagen = "/img/peso-bajo.png";
                }
                else if (model.Resultado < 25)
                {
                    model.Clasificacion = "Peso Normal";
                    model.Imagen = "/img/peso-normal.jpg";
                }
                else if (model.Resultado < 27)
                {
                    model.Clasificacion = "Sobrepeso";
                    model.Imagen = "/img/sobrepeso.png";
                }
                else if (model.Resultado < 30)
                {
                    model.Clasificacion = "Obesidad grado I";
                    model.Imagen = "/img/obesidad1.jpg";
                }
                else if (model.Resultado < 40)
                {
                    model.Clasificacion = "Obesidad grado II";
                    model.Imagen = "/img/obesidad2.jpg";
                }
                else
                {
                    model.Clasificacion = "Obesidad grado III";
                    model.Imagen = "/img/obesidad3.jpg";
                }
            }

            return View(model);
        }
    }
}