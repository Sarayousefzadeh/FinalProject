namespace View
{
    partial class ProductList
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
            btnAdd = new Button();
            btnEdite = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            btnBack = new Button();
            lblTitle = new Label();
            label2 = new Label();
            txtUnitPrice = new TextBox();
            txtTitle = new TextBox();
            txtQuantity = new TextBox();
            lblQuantity = new Label();
            dgvProduct = new DataGridView();
            lblUnitPrice = new Label();
            lblresult = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvProduct).BeginInit();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(29, 24);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdite
            // 
            btnEdite.Location = new Point(185, 24);
            btnEdite.Name = "btnEdite";
            btnEdite.Size = new Size(112, 34);
            btnEdite.TabIndex = 1;
            btnEdite.Text = "Edite";
            btnEdite.UseVisualStyleBackColor = true;
            btnEdite.Click += btnEdite_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(344, 24);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(504, 24);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(112, 34);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(639, 24);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 4;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(41, 91);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(53, 25);
            lblTitle.TabIndex = 5;
            lblTitle.Text = "Title :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 146);
            label2.Name = "label2";
            label2.Size = new Size(0, 25);
            label2.TabIndex = 6;
            // 
            // txtUnitPrice
            // 
            txtUnitPrice.Location = new Point(124, 140);
            txtUnitPrice.Name = "txtUnitPrice";
            txtUnitPrice.Size = new Size(468, 31);
            txtUnitPrice.TabIndex = 7;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(124, 91);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(468, 31);
            txtTitle.TabIndex = 8;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(124, 199);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(468, 31);
            txtQuantity.TabIndex = 10;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(4, 199);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(89, 25);
            lblQuantity.TabIndex = 11;
            lblQuantity.Text = "Quantity :";
            // 
            // dgvProduct
            // 
            dgvProduct.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProduct.Location = new Point(41, 267);
            dgvProduct.Name = "dgvProduct";
            dgvProduct.RowHeadersWidth = 62;
            dgvProduct.Size = new Size(710, 214);
            dgvProduct.TabIndex = 13;
            dgvProduct.CellClick += dgvProduct_CellClick;
            // 
            // lblUnitPrice
            // 
            lblUnitPrice.AutoSize = true;
            lblUnitPrice.Location = new Point(4, 143);
            lblUnitPrice.Name = "lblUnitPrice";
            lblUnitPrice.Size = new Size(90, 25);
            lblUnitPrice.TabIndex = 14;
            lblUnitPrice.Text = "UnitPrice :";
            // 
            // lblresult
            // 
            lblresult.AutoSize = true;
            lblresult.Location = new Point(707, 199);
            lblresult.Name = "lblresult";
            lblresult.Size = new Size(0, 25);
            lblresult.TabIndex = 15;
            // 
            // ProductList
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 493);
            Controls.Add(lblresult);
            Controls.Add(lblUnitPrice);
            Controls.Add(dgvProduct);
            Controls.Add(lblQuantity);
            Controls.Add(txtQuantity);
            Controls.Add(txtTitle);
            Controls.Add(txtUnitPrice);
            Controls.Add(label2);
            Controls.Add(lblTitle);
            Controls.Add(btnBack);
            Controls.Add(btnRefresh);
            Controls.Add(btnDelete);
            Controls.Add(btnEdite);
            Controls.Add(btnAdd);
            Name = "ProductList";
            Text = "ProductList";
            Load += ProductList_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProduct).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAdd;
        private Button btnEdite;
        private Button btnDelete;
        private Button btnRefresh;
        private Button btnBack;
        private Label lblTitle;
        private Label label2;
        private TextBox txtUnitPrice;
        private TextBox txtTitle;
        private TextBox txtQuantity;
        private Label lblQuantity;
        private DataGridView dgvProduct;
        private Label lblUnitPrice;
        private Label lblresult;
    }
}