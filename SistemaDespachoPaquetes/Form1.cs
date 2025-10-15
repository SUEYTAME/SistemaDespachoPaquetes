using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaDespachoPaquetes
{
    public partial class Form1 : Form
    {
        private List<Package> paquetes = new List<Package>();
        private int currentIndex = -1;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DeshabilitarCampos();
            CargarEstados();
        }


        private void DeshabilitarCampos()
        {
            txtPackageID.Enabled = false;
            txtAddress.Enabled = false;
            txtCity.Enabled = false;
            cmbState.Enabled = false;
            txtZip.Enabled = false;
            txtArrivedAt.Enabled = false;

            btnAdd.Enabled = false;
            btnEdit.Enabled = false;
            btnRemove.Enabled = false;
        }

        private void HabilitarCampos()
        {
            txtAddress.Enabled = true;
            txtCity.Enabled = true;
            cmbState.Enabled = true;
            txtZip.Enabled = true;
            txtArrivedAt.Enabled = true;
        }

        private void CargarEstados()
        {
            string[] estados = { "AL", "CA", "FL", "TX", "NY", "GA", "NV", "WA" };
            cmbState.Items.AddRange(estados);
            cmbFilterState.Items.AddRange(estados);
        }
        private void LimpiarCampos()
        {
            txtPackageID.Text = "";
            txtAddress.Text = "";
            txtCity.Text = "";
            cmbState.SelectedIndex = -1;
            txtZip.Text = "";
            txtArrivedAt.Text = "";

            DeshabilitarCampos();
        }
        private void MostrarPaquete(int index)
        {
            if (index >= 0 && index < paquetes.Count)
            {
                Package p = paquetes[index];
                txtPackageID.Text = p.ID;
                txtAddress.Text = p.Address;
                txtCity.Text = p.City;
                cmbState.SelectedItem = p.State;
                txtZip.Text = p.Zip;
                txtArrivedAt.Text = p.ArrivedAt.ToString("yyyy-MM-dd HH:mm");

                btnEdit.Enabled = true;
                btnRemove.Enabled = true;
            }
        }



        private void btnScanNew_Click(object sender, EventArgs e)
        {
            txtPackageID.Text = Guid.NewGuid().ToString().Substring(0, 8);
            txtAddress.Text = "";
            txtCity.Text = "";
            cmbState.SelectedIndex = -1;
            txtZip.Text = "";
            txtArrivedAt.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

            HabilitarCampos();
            btnAdd.Enabled = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddress.Text) ||
                 string.IsNullOrWhiteSpace(txtCity.Text) ||
                 cmbState.SelectedIndex == -1 ||
                 string.IsNullOrWhiteSpace(txtZip.Text) ||
                 txtZip.Text.Length != 5 || // ← Esta línea nueva
                 string.IsNullOrWhiteSpace(txtArrivedAt.Text))
            {
                MessageBox.Show("Por favor, completa todos los campos correctamente.\nEl código ZIP debe tener exactamente 5 números.");
                return;
            }


            // Verifica si ya existe un paquete con el mismo ID
            if (paquetes.Any(p => p.ID == txtPackageID.Text))
            {
                MessageBox.Show("Este paquete ya fue agregado.");
                return;
            }

            Package nuevo = new Package
            {
                ID = txtPackageID.Text,
                Address = txtAddress.Text,
                City = txtCity.Text,
                State = cmbState.SelectedItem?.ToString(),
                Zip = txtZip.Text,
                ArrivedAt = DateTime.Parse(txtArrivedAt.Text)
            };

            paquetes.Add(nuevo);
            lstPackages.Items.Add(nuevo);
            currentIndex = paquetes.Count - 1;

            MessageBox.Show("¡Paquete agregado!");
            LimpiarCampos();
        }


        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentIndex < paquetes.Count - 1)
            {
                currentIndex++;
                MostrarPaquete(currentIndex);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (currentIndex > 0)
            {
                currentIndex--;
                MostrarPaquete(currentIndex);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (currentIndex >= 0 && currentIndex < paquetes.Count)
            {
                var confirm = MessageBox.Show("¿Estás seguro de que deseas eliminar este paquete?", "Confirmar eliminación", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    lstPackages.Items.Remove(paquetes[currentIndex]);
                    paquetes.RemoveAt(currentIndex);

                    MessageBox.Show("Paquete eliminado.");
                    currentIndex = paquetes.Count - 1;

                    if (currentIndex >= 0)
                        MostrarPaquete(currentIndex);
                    else
                        LimpiarCampos();
                }
            }
        }


        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (currentIndex >= 0 && currentIndex < paquetes.Count)
            {
                Package p = paquetes[currentIndex];

                p.Address = txtAddress.Text;
                p.City = txtCity.Text;
                p.State = cmbState.SelectedItem?.ToString();
                p.Zip = txtZip.Text;
                p.ArrivedAt = DateTime.Parse(txtArrivedAt.Text);

                lstPackages.Items[currentIndex] = p;

                MessageBox.Show("Paquete actualizado.");
            }
        }
        private void cmbFilterState_SelectedIndexChanged(object sender, EventArgs e)
        {
            string estadoSeleccionado = cmbFilterState.SelectedItem?.ToString();

            if (estadoSeleccionado != null)
            {
                lstPackages.Items.Clear();

                foreach (var p in paquetes)
                {
                    if (p.State == estadoSeleccionado)
                        lstPackages.Items.Add(p);
                }
            }
        }

        private void txtZip_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Solo permite números y teclas de control (como Backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }

            // Limita a 5 caracteres
            if (txtZip.Text.Length >= 5 && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

    }
}
    