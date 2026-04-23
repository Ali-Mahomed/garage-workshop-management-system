using System;
using System.Linq;
using System.Windows.Forms;

namespace GarageWorkshopManagementSystem
{
    public partial class InventoryForm : Form
    {
        public InventoryForm()
        {
            InitializeComponent();
        }

        private void InventoryForm_Load(object sender, EventArgs e)
        {
            RefreshInventoryGrid();
            SetNextPartId();
        }

        private void btnAddPart_Click(object sender, EventArgs e)
        {
            if (!ValidateInventoryInput())
            {
                return;
            }

            try
            {
                if (AppData.Parts.Any(p => p.PartId.Equals(txtPartId.Text.Trim(), StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("Part ID already exists.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Part part = BuildPartFromFields();
                AppData.Parts.Add(part);
                AppData.SaveParts();

                RefreshInventoryGrid();
                ClearPartFields();
                SetNextPartId();
                MessageBox.Show("Part added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding part: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdatePart_Click(object sender, EventArgs e)
        {
            if (!ValidateInventoryInput())
            {
                return;
            }

            try
            {
                Part existingPart = AppData.Parts.FirstOrDefault(p => p.PartId.Equals(txtPartId.Text.Trim(), StringComparison.OrdinalIgnoreCase));
                if (existingPart == null)
                {
                    MessageBox.Show("Part not found for update.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Part updatedPart = BuildPartFromFields();
                existingPart.PartName = updatedPart.PartName;
                existingPart.Category = updatedPart.Category;
                existingPart.QuantityInStock = updatedPart.QuantityInStock;
                existingPart.UnitPrice = updatedPart.UnitPrice;

                AppData.SaveParts();
                RefreshInventoryGrid();
                MessageBox.Show("Part updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating part: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeletePart_Click(object sender, EventArgs e)
        {
            string partId = txtPartId.Text.Trim();
            if (string.IsNullOrWhiteSpace(partId))
            {
                MessageBox.Show("Select a part record to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this part?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Part partToDelete = AppData.Parts.FirstOrDefault(p => p.PartId.Equals(partId, StringComparison.OrdinalIgnoreCase));
                if (partToDelete == null)
                {
                    MessageBox.Show("Part not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                AppData.Parts.Remove(partToDelete);
                AppData.SaveParts();

                RefreshInventoryGrid();
                ClearPartFields();
                SetNextPartId();
                MessageBox.Show("Part deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting part: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRestock_Click(object sender, EventArgs e)
        {
            int restockQuantity;
            if (!int.TryParse(txtRestockQuantity.Text.Trim(), out restockQuantity) || restockQuantity <= 0)
            {
                MessageBox.Show("Enter a valid restock quantity greater than zero.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRestockQuantity.Focus();
                return;
            }

            try
            {
                Part existingPart = AppData.Parts.FirstOrDefault(p => p.PartId.Equals(txtPartId.Text.Trim(), StringComparison.OrdinalIgnoreCase));
                if (existingPart == null)
                {
                    MessageBox.Show("Select a valid part before restocking.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                existingPart.QuantityInStock += restockQuantity;
                AppData.SaveParts();

                RefreshInventoryGrid();
                txtQuantityInStock.Text = existingPart.QuantityInStock.ToString();
                txtRestockQuantity.Clear();
                MessageBox.Show("Stock updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error restocking part: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearPartFields();
            SetNextPartId();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvParts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvParts.Rows[e.RowIndex];
            txtPartId.Text = row.Cells["PartId"].Value?.ToString();
            txtPartName.Text = row.Cells["PartName"].Value?.ToString();
            txtCategory.Text = row.Cells["Category"].Value?.ToString();
            txtQuantityInStock.Text = row.Cells["QuantityInStock"].Value?.ToString();
            txtUnitPrice.Text = row.Cells["UnitPrice"].Value?.ToString();
        }

        private bool ValidateInventoryInput()
        {
            if (string.IsNullOrWhiteSpace(txtPartName.Text))
            {
                MessageBox.Show("Part name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPartName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCategory.Text))
            {
                MessageBox.Show("Category is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCategory.Focus();
                return false;
            }

            int quantity;
            if (!int.TryParse(txtQuantityInStock.Text.Trim(), out quantity) || quantity < 0)
            {
                MessageBox.Show("Quantity in stock must be numeric and non-negative.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantityInStock.Focus();
                return false;
            }

            decimal unitPrice;
            if (!decimal.TryParse(txtUnitPrice.Text.Trim(), out unitPrice) || unitPrice < 0)
            {
                MessageBox.Show("Unit price must be numeric and non-negative.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUnitPrice.Focus();
                return false;
            }

            return true;
        }

        private Part BuildPartFromFields()
        {
            int quantity;
            int.TryParse(txtQuantityInStock.Text.Trim(), out quantity);

            decimal unitPrice;
            decimal.TryParse(txtUnitPrice.Text.Trim(), out unitPrice);

            return new Part
            {
                PartId = txtPartId.Text.Trim(),
                PartName = txtPartName.Text.Trim(),
                Category = txtCategory.Text.Trim(),
                QuantityInStock = quantity,
                UnitPrice = unitPrice
            };
        }

        private void RefreshInventoryGrid()
        {
            dgvParts.DataSource = null;
            dgvParts.DataSource = AppData.Parts
                .Select(p => new
                {
                    p.PartId,
                    p.PartName,
                    p.Category,
                    p.QuantityInStock,
                    p.UnitPrice
                })
                .ToList();

            dgvParts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ClearPartFields()
        {
            txtPartName.Clear();
            txtCategory.Clear();
            txtQuantityInStock.Clear();
            txtUnitPrice.Clear();
            txtRestockQuantity.Clear();
        }

        private void SetNextPartId()
        {
            txtPartId.Text = AppData.GenerateNextId("P", AppData.Parts.Select(p => p.PartId));
        }
    }
}
