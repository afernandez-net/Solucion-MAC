using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using ASPNET_Core_2_1.Models;

namespace ASPNET_Core_2_1.Controllers
{
    public class InstitutoController : Controller
    {
        public IActionResult Index()
        {
            // Información del instituto y carreras
            ViewData["InstitutoNombre"] = "Instituto de Educación Superior Tecnológico Público Manuel Arévalo Cáceres";
            ViewData["Descripcion"] = "Proyecto de tesis: Optimizar la captación de vacantes con una página web intuitiva y amigable.";
            var carreras = new List<CarreraTecnica>
            {
                new CarreraTecnica { Nombre = "Desarrollo de Sistemas de Información", Imagen = "/Images/email_1.jpg", Descripcion = "Formación en desarrollo de software y sistemas informáticos." },
                new CarreraTecnica { Nombre = "Enfermería Técnica", Imagen = "/Images/email_2.jpg", Descripcion = "Formación en atención y cuidado de la salud." },
                new CarreraTecnica { Nombre = "Industria de Alimentos y Bebidas", Imagen = "/Images/email_3.jpg", Descripcion = "Formación en procesos de producción de alimentos y bebidas." }
            };
            ViewData["Carreras"] = carreras;
            return View();
        }
    }
}
