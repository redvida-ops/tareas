using System;
using System.Drawing;
using System.Windows.Forms;

namespace tareas
{
    public partial class Form1 : Form
    {
        private TextBox txtTarea;
        private Button btnAgregar;
        private Button btnEliminar;
        private Button btnCompletar;
        private Button btnEditar;
        private Button btnGuardarEdicion;
        private ListBox lstTareas;
        private Label lblTitulo;
        private Label lblEditar;
        private Label lblContador;
        private TextBox txtEditar;
        private int indiceEdicion = -1;
        private const string PlaceholderText = "Escribe una tarea...";
        private const string CheckMark = "✔ ";

        public Form1()
        {
            CrearInterfaz();
        }

        private void CrearInterfaz()
        {
            this.Text = "Lista de Tareas";
            this.Size = new Size(420, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Título
            lblTitulo = new Label();
            lblTitulo.Text = "Mis Tareas";
            lblTitulo.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitulo.Location = new Point(130, 20);
            lblTitulo.AutoSize = true;

            // Contador
            lblContador = new Label();
            lblContador.Text = "0 tareas | 0 completadas";
            lblContador.Font = new Font("Segoe UI", 9);
            lblContador.ForeColor = Color.Gray;
            lblContador.Location = new Point(20, 60);
            lblContador.AutoSize = true;

            // TextBox agregar
            txtTarea = new TextBox();
            txtTarea.Location = new Point(20, 85);
            txtTarea.Size = new Size(260, 30);
            txtTarea.Font = new Font("Segoe UI", 11);
            txtTarea.Text = PlaceholderText;
            txtTarea.ForeColor = Color.Gray;
            txtTarea.Enter += TxtTarea_Enter;
            txtTarea.Leave += TxtTarea_Leave;

            // Botón Agregar
            btnAgregar = new Button();
            btnAgregar.Text = "Agregar";
            btnAgregar.Location = new Point(295, 84);
            btnAgregar.Size = new Size(100, 30);
            btnAgregar.BackColor = Color.MediumSeaGreen;
            btnAgregar.ForeColor = Color.White;
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.Click += BtnAgregar_Click;

            // ListBox
            lstTareas = new ListBox();
            lstTareas.Location = new Point(20, 130);
            lstTareas.Size = new Size(375, 230);
            lstTareas.Font = new Font("Segoe UI", 11);
            lstTareas.DrawMode = DrawMode.OwnerDrawFixed;
            lstTareas.ItemHeight = 28;
            lstTareas.DrawItem += LstTareas_DrawItem;

            // Botón Completar
            btnCompletar = new Button();
            btnCompletar.Text = "✔ Completar";
            btnCompletar.Location = new Point(20, 375);
            btnCompletar.Size = new Size(120, 35);
            btnCompletar.BackColor = Color.MediumSeaGreen;
            btnCompletar.ForeColor = Color.White;
            btnCompletar.FlatStyle = FlatStyle.Flat;
            btnCompletar.Click += BtnCompletar_Click;

            // Botón Editar
            btnEditar = new Button();
            btnEditar.Text = "✏ Editar";
            btnEditar.Location = new Point(155, 375);
            btnEditar.Size = new Size(110, 35);
            btnEditar.BackColor = Color.SteelBlue;
            btnEditar.ForeColor = Color.White;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.Click += BtnEditar_Click;

            // Botón Eliminar
            btnEliminar = new Button();
            btnEliminar.Text = "🗑 Eliminar";
            btnEliminar.Location = new Point(280, 375);
            btnEliminar.Size = new Size(115, 35);
            btnEliminar.BackColor = Color.IndianRed;
            btnEliminar.ForeColor = Color.White;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Click += BtnEliminar_Click;

            // Sección editar
            lblEditar = new Label();
            lblEditar.Text = "✏ Editando tarea:";
            lblEditar.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblEditar.ForeColor = Color.SteelBlue;
            lblEditar.Location = new Point(20, 430);
            lblEditar.AutoSize = true;
            lblEditar.Visible = false;

            txtEditar = new TextBox();
            txtEditar.Location = new Point(20, 460);
            txtEditar.Size = new Size(260, 30);
            txtEditar.Font = new Font("Segoe UI", 11);
            txtEditar.Visible = false;

            btnGuardarEdicion = new Button();
            btnGuardarEdicion.Text = "Guardar";
            btnGuardarEdicion.Location = new Point(295, 459);
            btnGuardarEdicion.Size = new Size(100, 30);
            btnGuardarEdicion.BackColor = Color.DarkOrange;
            btnGuardarEdicion.ForeColor = Color.White;
            btnGuardarEdicion.FlatStyle = FlatStyle.Flat;
            btnGuardarEdicion.Visible = false;
            btnGuardarEdicion.Click += BtnGuardarEdicion_Click;

            // Agregar controles
            this.Controls.Add(lblTitulo);
            this.Controls.Add(lblContador);
            this.Controls.Add(txtTarea);
            this.Controls.Add(btnAgregar);
            this.Controls.Add(lstTareas);
            this.Controls.Add(btnCompletar);
            this.Controls.Add(btnEditar);
            this.Controls.Add(btnEliminar);
            this.Controls.Add(lblEditar);
            this.Controls.Add(txtEditar);
            this.Controls.Add(btnGuardarEdicion);
        }

        // ── Dibujar items del ListBox ────────────────────
        private void LstTareas_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            string tarea = lstTareas.Items[e.Index].ToString(); // ← corregido: era "item"
            bool completada = tarea.StartsWith(CheckMark);

            Color fondo = completada ? Color.FromArgb(200, 240, 200) : Color.White;
            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
                fondo = completada ? Color.MediumSeaGreen : Color.LightSteelBlue;

            e.Graphics.FillRectangle(new SolidBrush(fondo), e.Bounds);

            Color textoColor = completada ? Color.DarkGreen : Color.Black;
            FontStyle estilo = completada ? FontStyle.Strikeout : FontStyle.Regular;
            Font fuente = new Font("Segoe UI", 10, estilo);

            e.Graphics.DrawString(tarea, fuente, new SolidBrush(textoColor), // ← corregido: era "item"
                new Point(e.Bounds.X + 5, e.Bounds.Y + 4));

            e.DrawFocusRectangle();
        }

        // ── Completar ────────────────────────────────────
        private void BtnCompletar_Click(object sender, EventArgs e)
        {
            if (lstTareas.SelectedIndex != -1)
            {
                int i = lstTareas.SelectedIndex;
                string tarea = lstTareas.Items[i].ToString();

                lstTareas.Items[i] = tarea.StartsWith(CheckMark)
                    ? tarea.Substring(CheckMark.Length)  // desmarcar
                    : CheckMark + tarea;                 // marcar

                ActualizarContador();
            }
            else
            {
                MessageBox.Show("Selecciona una tarea para marcar.", "Aviso");
            }
        }

        // ── Contador ─────────────────────────────────────
        private void ActualizarContador()
        {
            int total = lstTareas.Items.Count;
            int completadas = 0;
            foreach (var item in lstTareas.Items)
            {
                if (item.ToString().StartsWith(CheckMark))
                    completadas++;
            } // ← corregido: llaves bien puestas
            lblContador.Text = $"{total} tareas | {completadas} completadas";
        }

        // ── Placeholder ──────────────────────────────────
        private void TxtTarea_Enter(object sender, EventArgs e)
        {
            if (txtTarea.Text == PlaceholderText)
            {
                txtTarea.Text = string.Empty;
                txtTarea.ForeColor = Color.Black;
            }
        }

        private void TxtTarea_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTarea.Text))
            {
                txtTarea.Text = PlaceholderText;
                txtTarea.ForeColor = Color.Gray;
            }
        }

        // ── Agregar ──────────────────────────────────────
        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtTarea.Text) && txtTarea.Text != PlaceholderText)
            {
                lstTareas.Items.Add(txtTarea.Text);
                txtTarea.Text = PlaceholderText;
                txtTarea.ForeColor = Color.Gray;
                ActualizarContador();
            }
            else
            {
                MessageBox.Show("Por favor escribe una tarea.", "Aviso");
            }
        }

        // ── Editar ───────────────────────────────────────
        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (lstTareas.SelectedIndex != -1)
            {
                indiceEdicion = lstTareas.SelectedIndex;
                string tarea = lstTareas.Items[indiceEdicion].ToString();
                txtEditar.Text = tarea.StartsWith(CheckMark) ? tarea.Substring(CheckMark.Length) : tarea;
                lblEditar.Visible = true;
                txtEditar.Visible = true;
                btnGuardarEdicion.Visible = true;
                txtEditar.Focus();
            }
            else
            {
                MessageBox.Show("Selecciona una tarea para editar.", "Aviso");
            }
        }

        private void BtnGuardarEdicion_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtEditar.Text))
            {
                lstTareas.Items[indiceEdicion] = txtEditar.Text;
                lblEditar.Visible = false;
                txtEditar.Visible = false;
                btnGuardarEdicion.Visible = false;
                txtEditar.Text = string.Empty;
                indiceEdicion = -1;
                ActualizarContador();
            }
            else
            {
                MessageBox.Show("La tarea no puede estar vacía.", "Aviso");
            }
        }

        // ── Eliminar ─────────────────────────────────────
        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (lstTareas.SelectedIndex != -1)
            {
                lstTareas.Items.RemoveAt(lstTareas.SelectedIndex);
                ActualizarContador();
            }
            else
            {
                MessageBox.Show("Selecciona una tarea para eliminar.", "Aviso");
            }
        }
    }
}