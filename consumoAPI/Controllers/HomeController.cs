using System.Diagnostics;
using consumoAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Http.Timeouts;
using consumoAPI.Models;
using Microsoft.Extensions.Options;
using System.ComponentModel;
using Newtonsoft.Json;
using System.Net;


namespace consumoAPI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
        List<registro> lista = new List<registro>();


        public async Task<IActionResult> ObtenerDivisas()
        {
            List<string> lista = new List<string>();
            string apiUrl = "https://www.mindicador.cl/api";//url de la api que vamos a consumir
            string jsonString = "{}";//objectos tipo json vacio

            using (WebClient http = new WebClient())
            {
                http.Headers.Add(HttpRequestHeader.Accept, "application/json");
                jsonString = http.DownloadString(apiUrl);
            }

            // Deserializar el JSON en un diccionario
            var indicatorsObject = JsonConvert.DeserializeObject<Dictionary<string, object>>(jsonString);

            // Crear una lista para almacenar solo los códigos
            List<string> codes = new List<string>();

            // Iterar por las claves del objeto JSON
            foreach (var key in indicatorsObject.Keys)
            {
                var item = indicatorsObject[key];

                // Verificar si el valor actual es un objeto JSON
                if (item is Newtonsoft.Json.Linq.JObject itemObject)
                {
                    // Extraer el valor de la propiedad "codigo" y agregarlo a la lista
                    if (itemObject["codigo"] != null)
                    {
                        string codigo = itemObject["codigo"].ToString();
                        if (!codes.Contains(codigo)) // Evitar duplicados
                        {
                            codes.Add(codigo);
                        }
                    }
                }
            }

            // Mostrar los códigos obtenidos
            foreach (var code in codes)
            {
                Console.WriteLine($"Código: {code}");
                lista.Add(code);
            }

            ViewBag.listadivisas = lista;
            return View("Index");
        }

        public async Task<IActionResult> ObtenerDolar(string tipo, DateTime fecha)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://mindicador.cl/api/");//url donde vamos hacer el request
                HttpResponseMessage response = await client.GetAsync(tipo + "/" + fecha.ToString("dd-MM-yyyy"));//añadimos los parametros para filtrar tipo y fecha
                if (response.IsSuccessStatusCode)// si el response esta ok  
                {
                    string data = await response.Content.ReadAsStringAsync();//parseamos la respuesta a una cadena 
                    JObject json = JObject.Parse(data);//y despues parseamos a formato JSON

                    var valor = json["serie"]?[0]?["valor"];//recuperamos los valores especificos valor y fecha
                    var fechaIndicador = json["serie"]?[0]?["fecha"];

                    ViewBag.Tipo = tipo;
                    ViewBag.Valor = valor;
                    ViewBag.Fecha = fechaIndicador;
                    return View("vistadolar");//retornamos a la vista dolar
                }
                else
                {
                    ViewBag.Error = "Error al consumir la API: " + response.StatusCode;
                    return View("Error");
                }
            }
        }


        [HttpGet]
        public IActionResult guardar(string tipo, DateTime fecha, string valor)
        {

            //int valor1 = int.Parse(valor);
            SqlConnection con = new SqlConnection(@"Data Source = (localdb)\MSSQLLocalDB; Initial Catalog = bddAPI");
            con.Open();
            var sentencia = new SqlCommand();
            sentencia.CommandType = System.Data.CommandType.Text;
            sentencia.CommandText = "insert into valores (tipo,fecha,valor) values (@ptipo,@pfecha,@pvalor)";
            sentencia.Parameters.Add(new SqlParameter("ptipo", tipo));
            sentencia.Parameters.Add(new SqlParameter("pfecha", fecha));
            sentencia.Parameters.Add(new SqlParameter("pvalor", valor));
            sentencia.Connection = con;

            var result = sentencia.ExecuteNonQuery();
            
            var mensaje = "";
            if (result == 1)
            {
                mensaje = "REGISTRO GRABADO";
            }
            else {
                mensaje = "ERROR";
            
            }
            con.Close();
            ViewBag.mensaje = mensaje;
           
            //return View("/Views/Home/resultado.cshtml",lista);
            return RedirectToAction("mostrar");
        }

        [HttpGet]
        public IActionResult mostrar()
        {
            
            SqlConnection con = new SqlConnection(@"Data Source = (localdb)\MSSQLLocalDB; Initial Catalog = bddAPI");//conexion a la base de datos
            var sentencia = new SqlCommand();//crea un objecto tipo command
            SqlDataReader dr; // para recorrer 
            sentencia.Connection = con; // relacionamos la sentencia con la conexion
            sentencia.CommandText = "select * from VALORES"; //query para hacer la consulta en la tabla contacto
            sentencia.CommandType = System.Data.CommandType.Text;
            con.Open();
            dr = sentencia.ExecuteReader();

            while (dr.Read()) {
                registro registro = new registro
                {

                    tipo = dr["tipo"].ToString(),
                    fecha = dr["fecha"].ToString(),
                    valor = dr["valor"].ToString(),

               };
                lista.Add(registro);
                
            }

            return View("resultado",lista);
        }
        public IActionResult Index()
        {
            ObtenerDivisas();
            return View();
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
