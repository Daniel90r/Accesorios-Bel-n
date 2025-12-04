using ProyectoPOS_1CA_B.CapaEntidades;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProyectoPOS_1CA_B.CapaNegocio; // Asegúrate de tener la referencia a la capa de negocio

namespace ProyectoPOS_1CA_B.CapaPresentacion
{
    public partial class FrmProducto : Form
    {
        private FrmProductosBLL bll; // Reemplaza 'object' por 'ProductoBLL'
        private List<Producto> listaProductos = new List<Producto>();

        public FrmProducto()
        {
            InitializeComponent();
            bll = new FrmProductosBLL(); // Inicializa la instancia de la BLL
        }

        internal IEnumerable<object> GetAll()
        {
            throw new NotImplementedException();
        }

        internal Producto GetById(int id)
        {
            throw new NotImplementedException();
        }

        private void FrmProducto_Load(object sender, EventArgs e)
        {
            CargarDatos();
            Limpiar();
        }

        private void CargarDatos()
        {
            throw new NotImplementedException();
        }

        private void Limpiar()
        {
            txtNombre.Clear();
            chkEstado.Checked = true;
            txtDescripcion.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
         



        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            try
            {
                Clientes2 c = new Clientes2()
                {
                    Nombre = txtNombre.Text.Trim(),
                    Dui = txtDescripcion.Text.Trim(),
                    Telefono = txtPrecio.Text.Trim(),
                    Correo = txtStock.Text.Trim(),
                    Estado = chkEstado.Checked
                };

                //llamamos al metodo guardar de la bll
                int id = bll.Guardar(c);
                MessageBox.Show("El Cliente se ha Guardado", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            
            //Evento para eliminar un producto
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Seleccione un producto valido para eliminar.", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var prod = listaProductos.FirstOrDefault(x => x.Id == id);
            if (prod == null)
            {
                MessageBox.Show("Producto no encontrado"); return;
            }
            if (MessageBox.Show("¿Esta seguro de eliminar el producto " +
                prod.Nombre + "?", "Confirmar", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                listaProductos.Remove(prod);
                MessageBox.Show("Producto eliminado exitosamente.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefrescarListaProductos();
                LimpiarCampos();
            }
        }

        private void LimpiarCampos()
        {
            throw new NotImplementedException();
        }

        private void RefrescarListaProductos()
        {
            throw new NotImplementedException();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            //validar que el ID sea correcto
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Seleccione un producto valido para eliminar.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var prod = listaProductos.FirstOrDefault(x => x.Id == id);
            if (prod == null)
            {
                MessageBox.Show("Producto no encontrado"); return;
            }
            //Validaciones basicas
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("EL nombre es obligartorio.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!Validaciones.EsDecimal(txtPrecio.Text))
            {
                MessageBox.Show("El precio debe ser un valor decimal.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!Validaciones.EsEntero(txtStock.Text))
            {
                MessageBox.Show("Stock invalido.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //Actualizar el producto
            prod.Nombre = txtNombre.Text.Trim();
            prod.Descripcion = txtDescripcion.Text.Trim();
            prod.Precio = decimal.Parse(txtPrecio.Text.Trim());
            prod.Stock = int.Parse(txtStock.Text.Trim());
            prod.Estado = chkEstado.Checked;
            MessageBox.Show("Producto actualizado exitosamente.", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefrescarListaProductos();
            LimpiarCampos();
        }
    }

}


