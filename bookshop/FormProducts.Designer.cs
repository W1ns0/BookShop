namespace bookshop
{
    partial class FormProducts
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dvgProducts = new DataGridView();
            panelTop = new Panel();
            lblUserName = new Label();
            btnLogout = new Button();
            ((System.ComponentModel.ISupportInitialize)dvgProducts).BeginInit();
            panelTop.SuspendLayout();
            SuspendLayout();
            // 
            // dvgProducts
            // 
            dvgProducts.AllowUserToAddRows = false;
            dvgProducts.AllowUserToDeleteRows = false;
            dvgProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dvgProducts.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dvgProducts.BackgroundColor = Color.White;
            dvgProducts.BorderStyle = BorderStyle.None;
            dvgProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgProducts.ColumnHeadersVisible = false;
            dvgProducts.Dock = DockStyle.Fill;
            dvgProducts.Location = new Point(10, 10);
            dvgProducts.MultiSelect = false;
            dvgProducts.Name = "dvgProducts";
            dvgProducts.RowHeadersVisible = false;
            dvgProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dvgProducts.Size = new Size(964, 641);
            dvgProducts.TabIndex = 1;
            // 
            // panelTop
            // 
            panelTop.Controls.Add(lblUserName);
            panelTop.Controls.Add(btnLogout);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(10, 10);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(964, 37);
            panelTop.TabIndex = 1;
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Dock = DockStyle.Right;
            lblUserName.Location = new Point(784, 0);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(45, 19);
            lblUserName.TabIndex = 2;
            lblUserName.Text = "label1";
            // 
            // btnLogout
            // 
            btnLogout.Dock = DockStyle.Right;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Location = new Point(829, 0);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(135, 37);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "Выход";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += BtnLogout_Click;
            // 
            // FormProducts
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(984, 661);
            Controls.Add(panelTop);
            Controls.Add(dvgProducts);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4);
            Name = "FormProducts";
            Padding = new Padding(10);
            Text = "Список книг";
            ((System.ComponentModel.ISupportInitialize)dvgProducts).EndInit();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dvgProducts;
        private Panel panelTop;
        private Label lblUserName;
        private Button btnLogout;
    }
}