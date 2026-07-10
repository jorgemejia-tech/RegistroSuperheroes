using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RegistroSuperheroes
{
    public partial class frmRegistroSuperheroes : Form
    {
        public frmRegistroSuperheroes()
        {
            InitializeComponent();
            ConfigurarGrid();
            CargarGrid();
        }

        private void ConfigurarGrid()
        {
            dgvHeroes.Columns.Clear();
            dgvHeroes.Columns.Add("Codigo", "Código");
            dgvHeroes.Columns.Add("NombreHeroe", "Nombre Héroe");
            dgvHeroes.Columns.Add("Identidad", "Identidad Secreta");
            dgvHeroes.Columns.Add("Fecha", "Fecha Debut");
            dgvHeroes.Columns.Add("Poder", "Poder");
            dgvHeroes.Columns.Add("Equipo", "Equipo");
        }

        private void CargarGrid()
        {
            dgvHeroes.Rows.Clear();
            foreach (var h in RepositorioHeroes.ObtenerTodos())
            {
                dgvHeroes.Rows.Add(h.Codigo, h.NombreHeroe, h.IdentidadSecreta,
                    h.FechaDebut.ToShortDateString(), h.Poder, h.Equipo);
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void dgvHeroes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var fila = dgvHeroes.Rows[e.RowIndex];

            txtCodigo.Text = fila.Cells["Codigo"].Value?.ToString();
            txtNombreHeroe.Text = fila.Cells["NombreHeroe"].Value?.ToString();
            txtIdentidad.Text = fila.Cells["Identidad"].Value?.ToString();
            dtpFechaDebut.Value = DateTime.Parse(fila.Cells["Fecha"].Value.ToString());
            cmbPoder.SelectedItem = fila.Cells["Poder"].Value?.ToString();
            cmbEquipo.SelectedItem = fila.Cells["Equipo"].Value?.ToString();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCodigo.Text = "";
            txtNombreHeroe.Text = "";
            txtIdentidad.Text = "";
            dtpFechaDebut.Value = DateTime.Now;
            cmbPoder.SelectedIndex = -1;
            cmbEquipo.SelectedIndex = -1;
            dgvHeroes.ClearSelection();
        }

        private void btnGrabar_Click(object sender, EventArgs e)
        {
            if (!validaRegistro()) return;

            if (RepositorioHeroes.Existe(txtCodigo.Text))
            {
                MessageBox.Show("Ya existe un héroe con ese código. Usa 'Actualizar' si deseas modificarlo.",
                    "Código duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RepositorioHeroes.Agregar(ObtenerHeroeDelFormulario());
            MessageBox.Show($"¡Superhéroe {txtNombreHeroe.Text} registrado correctamente!");
            CargarGrid();
            btnLimpiar_Click(sender, e);
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (!validaRegistro()) return;

            bool actualizado = RepositorioHeroes.Actualizar(ObtenerHeroeDelFormulario());
            if (!actualizado)
            {
                MessageBox.Show("No existe ningún héroe con ese código. Usa 'Grabar' para crearlo.",
                    "No encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"¡Datos de {txtNombreHeroe.Text} actualizados correctamente!");
            CargarGrid();
            btnLimpiar_Click(sender, e);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (txtCodigo.Text.Length == 0)
            {
                MessageBox.Show("Selecciona o escribe el código del héroe que deseas eliminar.");
                txtCodigo.Focus();
                return;
            }

            var confirmacion = MessageBox.Show(
                $"¿Seguro que deseas eliminar el registro con código '{txtCodigo.Text}'?",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacion != DialogResult.Yes) return;

            bool eliminado = RepositorioHeroes.Eliminar(txtCodigo.Text);
            if (!eliminado)
            {
                MessageBox.Show("No se encontró ningún registro con ese código.");
                return;
            }

            MessageBox.Show("Registro eliminado correctamente.");
            CargarGrid();
            btnLimpiar_Click(sender, e);
        }

        private Superheroe ObtenerHeroeDelFormulario()
        {
            return new Superheroe
            {
                Codigo = txtCodigo.Text,
                NombreHeroe = txtNombreHeroe.Text,
                IdentidadSecreta = txtIdentidad.Text,
                FechaDebut = dtpFechaDebut.Value,
                Poder = cmbPoder.SelectedItem?.ToString(),
                Equipo = cmbEquipo.SelectedItem?.ToString()
            };
        }

        private Boolean validaRegistro()
        {
            if (txtCodigo.Text.Length == 0)
            {
                MessageBox.Show("Ingrese un código válido");
                txtCodigo.Focus();
                return false;
            }
            if (txtNombreHeroe.Text.Length == 0)
            {
                MessageBox.Show("Ingrese un nombre de héroe válido");
                txtNombreHeroe.Focus();
                return false;
            }
            if (txtIdentidad.Text.Length == 0)
            {
                MessageBox.Show("Ingrese una identidad secreta válida");
                txtIdentidad.Focus();
                return false;
            }
            if (cmbPoder.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un poder principal");
                cmbPoder.Focus();
                return false;
            }
            if (cmbEquipo.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un equipo o facción");
                cmbEquipo.Focus();
                return false;
            }
            return true;
        }
    }
}
