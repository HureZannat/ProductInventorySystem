using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace InventoryOOP
{
    public partial class InventoryForm : Form
    {
        private Inventory inventory;
        public InventoryForm()
        {
            InitializeComponent();
        }


        // FORM LOAD
        private void InventoryOOP_Load(object sender, EventArgs e)
        {
            try
            {
                inventory = new Inventory();

                productBindingSource.DataSource = inventory.Items;
                dgvProducts.DataSource = productBindingSource;

                dgvProducts.ReadOnly = true;
                dgvProducts.AllowUserToAddRows = false;
                dgvProducts.AllowUserToDeleteRows = false;
                dgvProducts.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;
                dgvProducts.MultiSelect = false;
                dgvProducts.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                rdoGeneral.Checked = true;
                dtpExpiry.Enabled = false;

                UpdateTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // CREATE PRODUCT
        private Product ReadProduct()
        {
            if (rdoPerishable.Checked)
            {
                return new PerishableProduct(
                    txtId.Text,
                    txtName.Text,
                    nudPrice.Value,
                    (int)nudQty.Value,
                    dtpExpiry.Value
                );
            }

            return new GeneralProduct(
                txtId.Text,
                txtName.Text,
                nudPrice.Value,
                (int)nudQty.Value
            );
        }

        // ADD BUTTON
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                inventory.Add(ReadProduct());

                ApplySearch();
                UpdateTotal();
                ClearForm();

                MessageBox.Show("Product added successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Cannot add",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        // UPDATE BUTTON
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                inventory.Update(ReadProduct());

                ApplySearch();
                UpdateTotal();
                ClearForm();

                MessageBox.Show("Product updated successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Cannot update",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        // DELETE BUTTON
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtId.Text.Trim() == "")
                return;

            DialogResult result = MessageBox.Show(
                "Delete product " + txtId.Text + "?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                inventory.Remove(txtId.Text);

                ApplySearch();
                UpdateTotal();
                ClearForm();

                MessageBox.Show("Product deleted successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // CLEAR BUTTON
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // CLEAR INPUT FIELDS
        private void ClearForm()
        {
            txtId.Clear();
            txtName.Clear();

            nudPrice.Value = 0;
            nudQty.Value = 0;

            txtId.ReadOnly = false;

            rdoGeneral.Checked = true;

            dtpExpiry.Value = DateTime.Today;
            dtpExpiry.Enabled = false;

            dgvProducts.ClearSelection();
        }

        // UPDATE TOTAL STOCK VALUE
        private void UpdateTotal()
        {
            lblTotal.Text =
                "Total stock value: Tk " +
                inventory.TotalValue.ToString("N2");
        }

        // SELECT A PRODUCT FROM THE GRID
        private void dgvProducts_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            Product p = (Product)dgvProducts
                .Rows[e.RowIndex].DataBoundItem;

            txtId.Text = p.Id;
            txtId.ReadOnly = true;

            txtName.Text = p.Name;
            nudPrice.Value = p.Price;
            nudQty.Value = p.Quantity;

            PerishableProduct perishable = p as PerishableProduct;

            if (perishable != null)
            {
                rdoPerishable.Checked = true;
                dtpExpiry.Value = perishable.ExpiryDate;
            }
            else
            {
                rdoGeneral.Checked = true;
            }
        }

        // SEARCH PRODUCTS
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplySearch();
        }

        private void ApplySearch()
        {
            string key = txtSearch.Text.Trim().ToLower();

            if (key == "")
            {
                productBindingSource.DataSource = inventory.Items;
            }
            else
            {
                productBindingSource.DataSource =
                    new BindingList<Product>(
                        inventory.Items.Where(p =>
                            p.Name.ToLower().Contains(key) ||
                            p.Id.ToLower().Contains(key)
                        ).ToList()
                    );
            }
        }

        // ENABLE OR DISABLE EXPIRY DATE
        private void rdoPerishable_CheckedChanged(
            object sender,
            EventArgs e)
        {
            dtpExpiry.Enabled = rdoPerishable.Checked;
        }

        // KEEP EXISTING DESIGNER EVENT HANDLERS
        private void lblExpiry_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void nudPrice_ValueChanged(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}