using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Text;

namespace consumoAPI.Controllers
{
    public class DolarController1 : Controller
    {


        [HttpGet]
        public async Task<IActionResult> ObtenerDolar()
        {
            string apiURL = $"https://mindicador.cl/api/dolar/25-09-2023";
            using (HttpClient httpClient = new HttpClient())
            {

                JObject datosDolar = JObject.Parse(await httpClient.GetStringAsync(apiURL));
                ViewBag.dolar = datosDolar["serie"][0]["valor"].ToString();
                ViewBag.fecha = datosDolar["serie"][0]["fecha"].ToString();
            }

                return View("/Views/Home/vistadolar");

        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
