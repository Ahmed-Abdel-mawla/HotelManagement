using HotelManagement_BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class frmAddNewClient : Form
    {
        public frmAddNewClient()
        {
            InitializeComponent();
        }

        private void frmAddNewClient_Load(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtClientName.Text) ||
                string.IsNullOrWhiteSpace(txtClientPhone.Text) ||
                string.IsNullOrWhiteSpace(txtClientCountry.Text))
            {
                MessageBox.Show("Please fill in name, phone and country.",
                    "Missing data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }
                clsClient client = new clsClient
                {
                    ClientName = txtClientName.Text.Trim(),
                    ClientPhone = txtClientPhone.Text.Trim(),
                    ClientCountry = txtClientCountry.Text.Trim()
                };

                try
                {
                    client.Save();
                    MessageBox.Show("Client saved. ID: " + client.ClientID,
                        "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not save the client.\n" + ex.Message,
                        "Save failed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
        }
    } 

