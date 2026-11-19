namespace DesktopApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvProducts = new DataGridView();
            btnLoad = new Button();
            txtCustomerName = new TextBox();
            numQuantity = new NumericUpDown();
            btnPlaceOrder = new Button();
            label1 = new Label();
            label2 = new Label();
            btnOrders = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            SuspendLayout();
            // 
            // dgvProducts
            // 
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Location = new Point(80, 130);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.RowHeadersWidth = 50;
            dgvProducts.Size = new Size(552, 280);
            dgvProducts.TabIndex = 0;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(316, 25);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(94, 29);
            btnLoad.TabIndex = 1;
            btnLoad.Text = "Menu";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(460, 40);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(125, 27);
            txtCustomerName.TabIndex = 2;
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(100, 40);
            numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(150, 27);
            numQuantity.TabIndex = 3;
            numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnPlaceOrder
            // 
            btnPlaceOrder.Location = new Point(630, 40);
            btnPlaceOrder.Name = "btnPlaceOrder";
            btnPlaceOrder.Size = new Size(94, 29);
            btnPlaceOrder.TabIndex = 4;
            btnPlaceOrder.Text = "Place Order";
            btnPlaceOrder.UseVisualStyleBackColor = true;
            btnPlaceOrder.Click += btnPlaceOrder_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(461, 12);
            label1.Name = "label1";
            label1.Size = new Size(120, 20);
            label1.TabIndex = 5;
            label1.Text = "customer's name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(122, 12);
            label2.Name = "label2";
            label2.Size = new Size(118, 20);
            label2.TabIndex = 6;
            label2.Text = "number of items";
            // 
            // btnOrders
            // 
            btnOrders.Location = new Point(316, 60);
            btnOrders.Name = "btnOrders";
            btnOrders.Size = new Size(94, 29);
            btnOrders.TabIndex = 7;
            btnOrders.Text = "Orders";
            btnOrders.UseVisualStyleBackColor = true;
            btnOrders.Click += btnOrders_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnOrders);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnPlaceOrder);
            Controls.Add(numQuantity);
            Controls.Add(txtCustomerName);
            Controls.Add(btnLoad);
            Controls.Add(dgvProducts);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvProducts;
        private Button btnLoad;
        private TextBox txtCustomerName;
        private NumericUpDown numQuantity;
        private Button btnPlaceOrder;
        private Label label1;
        private Label label2;
        private Button btnOrders;
    }
}
