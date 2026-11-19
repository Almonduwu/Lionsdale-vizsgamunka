using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DesktopApp
{
    public partial class Form1 : Form
    {
        private string connectionString = "Server=localhost;Database=mini_shop_db;Uid=root;Pwd=;";

        public Form1()
        {
            InitializeComponent();
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void LoadProducts()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT id, name, price, category FROM products";

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvProducts.DataSource = dt;
                    }
                }

                SetOrderControlsEnabled(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load products: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadOrders()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT o.id AS OrderId,
                               o.customer_name AS Customer,
                               p.name AS Product,
                               oi.quantity AS Qty,
                               o.total_amount AS Total,
                               o.order_date AS CreatedAt
                        FROM orders o
                        JOIN order_items oi ON o.id = oi.order_id
                        JOIN products p ON oi.product_id = p.id
                        ORDER BY o.id DESC;";

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvProducts.DataSource = dt;
                    }
                }

                SetOrderControlsEnabled(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load orders: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            string customerName = txtCustomerName.Text.Trim();
            int quantity = (int)numQuantity.Value;

            if (string.IsNullOrEmpty(customerName))
            {
                MessageBox.Show("Please enter a customer name.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Please select a product from the list first.", "No Product Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int productId = Convert.ToInt32(dgvProducts.CurrentRow.Cells["id"].Value);
            decimal unitPrice = Convert.ToDecimal(dgvProducts.CurrentRow.Cells["price"].Value);
            string productName = dgvProducts.CurrentRow.Cells["name"].Value.ToString();
            decimal totalAmount = unitPrice * quantity;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    using (MySqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            string insertOrderSql = @"
                                INSERT INTO orders (customer_name, total_amount)
                                VALUES (@customerName, @totalAmount);
                                SELECT LAST_INSERT_ID();";

                            long orderId;
                            using (MySqlCommand orderCmd = new MySqlCommand(insertOrderSql, conn, transaction))
                            {
                                orderCmd.Parameters.AddWithValue("@customerName", customerName);
                                orderCmd.Parameters.AddWithValue("@totalAmount", totalAmount);
                                orderId = Convert.ToInt64(orderCmd.ExecuteScalar());
                            }

                            string insertItemSql = @"
                                INSERT INTO order_items (order_id, product_id, quantity)
                                VALUES (@orderId, @productId, @quantity);";

                            using (MySqlCommand itemCmd = new MySqlCommand(insertItemSql, conn, transaction))
                            {
                                itemCmd.Parameters.AddWithValue("@orderId", orderId);
                                itemCmd.Parameters.AddWithValue("@productId", productId);
                                itemCmd.Parameters.AddWithValue("@quantity", quantity);
                                itemCmd.ExecuteNonQuery();
                            }

                            transaction.Commit();

                            MessageBox.Show(
                                $"Order #{orderId} placed for {customerName}!\n{quantity}x {productName} — Total: {totalAmount:0.00}",
                                "Order Saved",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            txtCustomerName.Clear();
                            numQuantity.Value = 1;
                            LoadProducts();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error placing order: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetOrderControlsEnabled(bool isMenuView)
        {
            btnPlaceOrder.Enabled = isMenuView;
            txtCustomerName.Enabled = isMenuView;
            numQuantity.Enabled = isMenuView;
        }
    }
}