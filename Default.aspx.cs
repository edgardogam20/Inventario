using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;

namespace Inventario
{
    public partial class _Default : System.Web.UI.Page
    {
        // 1. Obtenemos la cadena de conexión del Web.config una sola vez
        readonly string connStr = ConfigurationManager.ConnectionStrings["conexionDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarGrid();
            }
        }

        // 2. Método para Guardar en la Base de Datos
        protected void ButtonGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    // La consulta SQL con parámetros para evitar errores de formato
                    string query = "INSERT INTO Productos (Nombre, Precio, Categoria, Stock) VALUES (@Nom, @Pre, @Cat, @Sto)";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    // Pasamos los valores de los TextBox a los parámetros
                    cmd.Parameters.AddWithValue("@Nom", TextBoxNombre.Text.Trim());
                    cmd.Parameters.AddWithValue("@Pre", decimal.Parse(TextBoxPrecio.Text.Trim()));
                    cmd.Parameters.AddWithValue("@Cat", TextBoxCategoria.Text.Trim());
                    cmd.Parameters.AddWithValue("@Sto", int.Parse(TextBoxStock.Text.Trim()));

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                // Si todo sale bien, limpiamos y refrescamos
                LimpiarCampos();
                CargarGrid();
                // Opcional: una alerta de éxito
                Response.Write("<script>alert('Producto guardado correctamente');</script>");
            }
            catch (Exception ex)
            {
                // Si falla, nos dirá exactamente por qué
                Response.Write("<script>alert('Error: " + ex.Message.Replace("'", "") + "');</script>");
            }
        }

        // 3. Método para leer los datos y llenar la tabla (GridView)
        void CargarGrid()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = "SELECT * FROM Productos ORDER BY Id DESC"; // Los más nuevos arriba
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                }
            }
            catch (Exception ex)
            {
                Response.Write("Error al cargar datos: " + ex.Message);
            }
        }

        void LimpiarCampos()
        {
            TextBoxNombre.Text = "";
            TextBoxPrecio.Text = "";
            TextBoxCategoria.Text = "";
            TextBoxStock.Text = "";
        }
    }
}