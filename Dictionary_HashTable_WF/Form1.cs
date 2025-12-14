using Dictionary_HashTable_WF;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Dictionary_HashTable_WF
{
    public partial class Form1 : Form
    {
        private HashTable<string, string> tabla;
        private Diccionario<string, string> diccionario;

        public Form1()
        {
            InitializeComponent();

            tabla = new HashTable<string, string>();
            diccionario = new Diccionario<string, string>();

            dgvDatos.AutoGenerateColumns = true;
            dgvDatos.ReadOnly = true;
            dgvDatos.AllowUserToAddRows = false;

            cmbEstructura.Items.AddRange(new string[] { "HashTable", "Diccionario" });
            cmbEstructura.SelectedIndex = 0;

            btnInsertar.Click += btnInsertar_Click;
            btnBuscar.Click += btnBuscar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnMostrar.Click += btnMostrar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
        }

        private void ActualizarGrid()
        {
            if (cmbEstructura.SelectedItem.ToString() == "HashTable")
            {
                var lista = tabla.GetKeys()
                                 .Select(k =>
                                 {
                                     tabla.TryGetValue(k, out string valor);
                                     return new { Clave = k, Valor = valor };
                                 })
                                 .ToList();
                dgvDatos.DataSource = lista.Count > 0 ? lista : null;
            }
            else
            {
                var lista = diccionario.GetKeys()
                                       .Select(k =>
                                       {
                                           diccionario.TryGetValue(k, out string valor);
                                           return new { Clave = k, Valor = valor };
                                       })
                                       .ToList();
                dgvDatos.DataSource = lista.Count > 0 ? lista : null;
            }
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            string clave = txtClave.Text.Trim();
            string valor = txtValor.Text.Trim();
            if (string.IsNullOrEmpty(clave))
            {
                lblMensaje.Text = "La clave no puede estar vacía.";
                return;
            }

            bool insertado = cmbEstructura.SelectedItem.ToString() == "HashTable"
                ? tabla.Insertar(clave, valor)
                : diccionario.Insertar(clave, valor);

            lblMensaje.Text = insertado ? "Clave insertada." : "Clave existente, valor reemplazado.";
            txtClave.Clear();
            txtValor.Clear();
            ActualizarGrid();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string filtro = txtClave.Text.Trim();
            var resultados = cmbEstructura.SelectedItem.ToString() == "HashTable"
                ? tabla.Buscar(filtro).Select(x => new { Clave = x.Clave, Valor = x.Valor }).ToList()
                : diccionario.Buscar(filtro).Select(x => new { Clave = x.Clave, Valor = x.Valor }).ToList();

            dgvDatos.DataSource = resultados.Count > 0 ? resultados : null;
            lblMensaje.Text = resultados.Count > 0
                ? $"Se encontraron {resultados.Count} coincidencias."
                : "No se encontraron coincidencias.";
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string clave = txtClave.Text.Trim();
            if (string.IsNullOrEmpty(clave))
            {
                lblMensaje.Text = "Debe ingresar una clave para eliminar.";
                return;
            }

            bool eliminado = cmbEstructura.SelectedItem.ToString() == "HashTable"
                ? tabla.Eliminar(clave)
                : diccionario.Eliminar(clave);

            lblMensaje.Text = eliminado ? "Clave eliminada." : "Clave no encontrada.";
            ActualizarGrid();
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            ActualizarGrid();
            int total = cmbEstructura.SelectedItem.ToString() == "HashTable"
                ? tabla.Count()
                : diccionario.Count();
            lblMensaje.Text = $"Total de elementos: {total}";
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            if (cmbEstructura.SelectedItem.ToString() == "HashTable")
                tabla.Clear();
            else
                diccionario.Clear();

            dgvDatos.DataSource = null;
            lblMensaje.Text = "Estructura limpiada.";
        }
    }
}
