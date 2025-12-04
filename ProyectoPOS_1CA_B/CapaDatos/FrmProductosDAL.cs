using ProyectoPOS_1CA_B.CapaEntidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoPOS_1CA_B.CapaDatos
{
    public class FrmProductosDAL
    {
        public static int ObtenerStock(int idProducto)
        {
            int stock = 0;

            using (SqlConnection con = new SqlConnection(Conexion.Cadena))
            {
                string sql = "SELECT Stock FROM Producto WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Id", idProducto);

                    con.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null)
                        stock = Convert.ToInt32(result);
                }
            }

            return stock;
        }
        public static DataTable Listar()
        {
            DataTable tabla = new DataTable();

            using (SqlConnection con = new SqlConnection(Conexion.Cadena))
            {
                string sql = @"
                    SELECT p.Id, p.Nombre, p.Precio, p.Stock, c.Nombre AS Categoria
                    FROM Producto p
                    INNER JOIN Categoria c ON p.Id_Categoria = c.Id
                    WHERE p.Estado = 1;";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        tabla.Load(dr);
                    }
                }
            }

            return tabla;

        }

        internal int Insertar(Clientes2 c)
        {
            throw new NotImplementedException();
        }

        internal void Actualizar(Clientes2 c)
        {
            throw new NotImplementedException();
        }

        internal bool Eliminar(int id)
        {
            throw new NotImplementedException();
        }

        internal DataTable Buscar(string filtro)
        {
            throw new NotImplementedException();
        }

        internal bool Actualizar(Producto p)
        {
            throw new NotImplementedException();
        }

        internal bool Insertar(Producto p)
        {
            throw new NotImplementedException();
        }
    }
}

