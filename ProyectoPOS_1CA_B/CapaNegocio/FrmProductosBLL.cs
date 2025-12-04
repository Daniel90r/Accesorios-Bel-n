using ProyectoPOS_1CA_B.CapaDatos;
using ProyectoPOS_1CA_B.CapaEntidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoPOS_1CA_B.CapaNegocio
{
    public class FrmProductosBLL
    {
        private FrmProductosDAL dal = new FrmProductosDAL();

        // MÉTODO PARA LISTAR TODOS LOS PRODUCTOS
        public DataTable Listar()
        {
            return FrmProductosDAL.Listar();
        }

        // MÉTODO PARA GUARDAR (INSERTAR O ACTUALIZAR) UN PRODUCTO
        public bool Guardar(Producto p)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(p.Nombre))
                throw new ArgumentException("El nombre del producto es obligatorio.");

            if (p.Precio <= 0)
                throw new ArgumentException("El precio debe ser mayor que cero.");

            if (p.Stock < 0)
                throw new ArgumentException("El stock no puede ser negativo.");

            // Si el Id es 0, INSERTA un nuevo registro
            if (p.Id == 0)
            {
                return dal.Insertar(p);
            }
            else
            {
                // Si el Id es diferente de 0, ACTUALIZA
                bool actualizado = dal.Actualizar(p);

                if (actualizado)
                    MessageBox.Show("Producto actualizado correctamente.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                return actualizado;
            }
        }

        // MÉTODO PARA ELIMINAR UN PRODUCTO POR ID
        public bool Eliminar(int id)
        {
            bool eliminado = dal.Eliminar(id);

            if (eliminado)
                MessageBox.Show("Producto eliminado correctamente.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

            return eliminado;
        }

        // MÉTODO PARA BUSCAR PRODUCTOS POR NOMBRE O CODIGO
        public DataTable Buscar(string filtro)
        {
            return dal.Buscar(filtro);
        }

        internal int Guardar(Clientes2 c)
        {
            throw new NotImplementedException();
        }
    }
}
