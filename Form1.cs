using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Fruit_Inventory_System
{
    public partial class Form1 : Form
    {
        // SQL Server connection string
        private readonly string connString =
            @"Server=DATDATIMNIDA;Database=FruitInventoryDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public Form1()
        {
            InitializeComponent();

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            txtPrice.KeyPress += txtPrice_KeyPress;
            txtQuantity.KeyPress += txtQuantity_KeyPress;
            txtFruitSearch.TextChanged += txtFruitSearch_TextChanged;
            dgvFruits.CellContentClick += dgvFruits_CellContentClick;
            dgvFruits.CellMouseClick += dgvFruits_CellMouseClick;
            dgvFruits.ClearSelection();
            SetState_NoSelection();
            btnAdd.ShowActivityText = false;
            btnUpdate.ShowActivityText = false;
            btnDelete.ShowActivityText = false;
            btnClear.ShowActivityText = false;
            dgvFruits.RowHeadersVisible = false;
            dgvFruits.RowHeadersVisible = false;
            dgvFruits.AllowUserToAddRows = false;
            dgvFruits.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFruits.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvFruits.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        }
        private void UpdateButtonState()
        {
            btnAdd.Enabled = true;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
        }
        private void SetState_NoSelection()
        {
            btnAdd.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
        }

        private void SetState_RowSelected()
        {
            btnAdd.Enabled = false;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
        }

        private void dgvFruits_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                dgvFruits.ClearSelection();
                SetState_NoSelection();
                return;
            }

            DataGridView grid = (DataGridView)sender;

            lblFruitID.Text = grid.Rows[e.RowIndex].Cells["FruitID"].Value?.ToString();
            txtFruitName.Text = grid.Rows[e.RowIndex].Cells["FruitName"].Value?.ToString();
            txtPrice.Text = grid.Rows[e.RowIndex].Cells["Price"].Value?.ToString();
            txtQuantity.Text = grid.Rows[e.RowIndex].Cells["Quantity"].Value?.ToString();

            SetState_RowSelected();
        }

        private void dgvFruits_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridView grid = (DataGridView)sender;

            lblFruitID.Text = grid.Rows[e.RowIndex].Cells["FruitID"].Value?.ToString();
            txtFruitName.Text = grid.Rows[e.RowIndex].Cells["FruitName"].Value?.ToString();
            txtPrice.Text = grid.Rows[e.RowIndex].Cells["Price"].Value?.ToString();
            txtQuantity.Text = grid.Rows[e.RowIndex].Cells["Quantity"].Value?.ToString();
        }

        private void dgvFruits_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridView grid = (DataGridView)sender;

            lblFruitID.Text = grid.Rows[e.RowIndex].Cells["FruitID"].Value?.ToString();
            txtFruitName.Text = grid.Rows[e.RowIndex].Cells["FruitName"].Value?.ToString();
            txtPrice.Text = grid.Rows[e.RowIndex].Cells["Price"].Value?.ToString();
            txtQuantity.Text = grid.Rows[e.RowIndex].Cells["Quantity"].Value?.ToString();
        }

        // VALIDATION FUNCTION
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtFruitName.Text))
            {
                MessageBox.Show("Fruit name cannot be empty.");
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Price must be a valid number (e.g., 10.00).");
                return false;
            }
            if (price <= 0)
            {
                MessageBox.Show("Price cannot be zero or negative.");
                return false;
            }

            if (!int.TryParse(txtQuantity.Text, out int qty))
            {
                MessageBox.Show("Quantity must be a valid whole number.");
                return false;
            }
            if (qty <= 0)
            {
                MessageBox.Show("Quantity cannot be zero or negative.");
                return false;
            }

            return true;
        }

        private void txtFruitSearch_TextChanged(object sender, EventArgs e)
        {
            string search = txtFruitSearch.Text.Trim();

            using SqlConnection con = new(connString);
            con.Open();

            SqlDataAdapter da;

            if (string.IsNullOrWhiteSpace(search))
            {
                // If empty → load all fruits
                da = new SqlDataAdapter("SELECT * FROM Fruits ORDER BY FruitID ASC", con);
            }
            else
            {
                // Search by name (LIKE)
                da = new SqlDataAdapter(
                    "SELECT * FROM Fruits WHERE FruitName LIKE @search ORDER BY FruitID ASC", con);
                da.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");
            }

            DataTable dt = new();
            da.Fill(dt);
            dgvFruits.DataSource = dt;
        }


        private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow Backspace
            if (char.IsControl(e.KeyChar))
                return;

            // Allow digits
            if (char.IsDigit(e.KeyChar))
                return;

            // Allow ONLY one decimal point
            if (e.KeyChar == '.' && !txtPrice.Text.Contains("."))
                return;

            // BLOCK everything else (letters, symbols, minus sign)
            e.Handled = true;
        }

        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow Backspace
            if (char.IsControl(e.KeyChar))
                return;

            // Allow digits only
            if (char.IsDigit(e.KeyChar))
                return;

            // BLOCK everything else (letters, symbols, negative sign)
            e.Handled = true;
        }



        // TEST SQL CONNECTION
        private bool TestConnection()
        {
            try
            {
                using SqlConnection con = new(connString);
                con.Open();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("SQL Connection Failed:\n" + ex.Message);
                return false;
            }
        }


        // LOAD TABLE
        private void LoadFruits()
        {
            using SqlConnection con = new(connString);
            SqlDataAdapter da = new("SELECT * FROM Fruits ORDER BY FruitID ASC", con);
            DataTable dt = new();
            da.Fill(dt);
            dgvFruits.DataSource = dt;

            dgvFruits.ClearSelection();
            SetState_NoSelection();
        }


        // CLEAR FIELDS
        private void ClearFields()
        {
            txtFruitName.Text = "";
            txtPrice.Text = "";
            txtQuantity.Text = "";
            lblFruitID.Text = "";
            txtFruitName.Focus();
        }

        // FORM LOAD

        private void Form1_Load(object sender, EventArgs e)
        {
            if (TestConnection())
                LoadFruits();
        }

        // ============================================================
        // ADD NEW FRUIT
        // ============================================================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            using SqlConnection con = new(connString);
            con.Open();

            SqlCommand cmd = new(
                "INSERT INTO Fruits (FruitName, Price, Quantity) VALUES (@name, @price, @qty)", con);

            cmd.Parameters.AddWithValue("@name", txtFruitName.Text);
            cmd.Parameters.AddWithValue("@price", decimal.Parse(txtPrice.Text));
            cmd.Parameters.AddWithValue("@qty", int.Parse(txtQuantity.Text));

            cmd.ExecuteNonQuery();

            MessageBox.Show("Fruit added successfully!");
            LoadFruits();
            ClearFields();
        }

        // SELECT ROW → LOAD VALUES
        private void dgvFruits_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Cast sender to real DataGridView
            var grid = (DataGridView)sender;

            lblFruitID.Text = grid.Rows[e.RowIndex].Cells["FruitID"].Value?.ToString();
            txtFruitName.Text = grid.Rows[e.RowIndex].Cells["FruitName"].Value?.ToString();
            txtPrice.Text = grid.Rows[e.RowIndex].Cells["Price"].Value?.ToString();
            txtQuantity.Text = grid.Rows[e.RowIndex].Cells["Quantity"].Value?.ToString();
        }

        // UPDATE FRUIT
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (lblFruitID.Text == "")
            {
                MessageBox.Show("Please select a fruit to update.");
                return;
            }

            if (!ValidateInputs()) return;

            using SqlConnection con = new(connString);
            con.Open();

            SqlCommand cmd = new(
                "UPDATE Fruits SET FruitName=@name, Price=@price, Quantity=@qty WHERE FruitID=@id", con);

            cmd.Parameters.AddWithValue("@name", txtFruitName.Text);
            cmd.Parameters.AddWithValue("@price", decimal.Parse(txtPrice.Text));
            cmd.Parameters.AddWithValue("@qty", int.Parse(txtQuantity.Text));
            cmd.Parameters.AddWithValue("@id", int.Parse(lblFruitID.Text));

            cmd.ExecuteNonQuery();

            MessageBox.Show("Fruit updated successfully!");
            LoadFruits();
            ClearFields();
        }

        // DELETE FRUIT
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lblFruitID.Text == "")
            {
                MessageBox.Show("Please select a fruit to delete.");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this fruit?",
                                "Confirm Delete",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning) == DialogResult.No)
                return;

            using SqlConnection con = new(connString);
            con.Open();

            SqlCommand cmd = new("DELETE FROM Fruits WHERE FruitID=@id", con);
            cmd.Parameters.AddWithValue("@id", int.Parse(lblFruitID.Text));
            cmd.ExecuteNonQuery();

            MessageBox.Show("Fruit deleted successfully!");
            LoadFruits();
            ClearFields();
        }

        // CLEAR BUTTON
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            dgvFruits.ClearSelection();
            UpdateButtonState();
        }

        private void dgvFruits_Load(object sender, EventArgs e) { }
        private void txtFruitName_Click(object sender, EventArgs e) { }
        private void txtPrice_Click(object sender, EventArgs e) { }
        private void txtQuantity_Click(object sender, EventArgs e) { }
        private void txtSearchFruit_Click(object sender, EventArgs e)
        {

        }
    }
}
