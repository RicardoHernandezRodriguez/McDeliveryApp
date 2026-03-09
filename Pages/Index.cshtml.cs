using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient; // Si te sale error aquí, ahorita lo arreglamos

namespace McDeliveryApp.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IConfiguration _configuration;
        public List<string> Productos { get; set; } = new List<string>();
        public string MensajeError { get; set; }

        public IndexModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void OnGet()
        {
            // Busca la conexión 'DefaultConnection' que pusimos en el portal de Azure
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    var sql = "SELECT Name FROM Products"; // La tabla que creamos
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read()) { Productos.Add(rdr["Name"].ToString()); }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Este es el "Error Controlado" que pide la tarea
                MensajeError = "Aviso: No se pudo conectar con el servidor de hamburguesas. Intente más tarde.";
            }
        }
    }
}