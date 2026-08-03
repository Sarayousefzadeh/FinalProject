namespace View
{
    partial class PersonForm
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
            button3 = new Button();
            btnRefresh = new Button();
            btnBack = new Button();
            lblFirstName = new Label();
            lblLastName = new Label();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            dgvname = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvname).BeginInit();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Snow;
            btnAdd.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(30, 22);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(134, 45);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += button1_Click;
            // 
            // btnEdite
            // 
            btnEdite.BackColor = Color.Snow;
            btnEdite.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEdite.Location = new Point(187, 22);
            btnEdite.Name = "btnEdite";
            btnEdite.Size = new Size(127, 45);
            btnEdite.TabIndex = 1;
            btnEdite.Text = "Edite";
            btnEdite.UseVisualStyleBackColor = false;
            btnEdite.Click += btnEdite_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Snow;
            button3.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.Location = new Point(338, 22);
            button3.Name = "button3";
            button3.Size = new Size(123, 45);
            button3.TabIndex = 2;
            button3.Text = "Delete";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.Snow;
            btnRefresh.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRefresh.Location = new Point(485, 22);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(125, 45);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Snow;
            btnBack.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(639, 22);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(125, 45);
            btnBack.TabIndex = 4;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.BackColor = Color.Snow;
            lblFirstName.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFirstName.Location = new Point(52, 100);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(64, 22);
            lblFirstName.TabIndex = 5;
            lblFirstName.Text = "FName";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.BackColor = Color.Snow;
            lblLastName.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLastName.Location = new Point(52, 156);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(64, 22);
            lblLastName.TabIndex = 6;
            lblLastName.Text = "LName";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(130, 97);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(344, 31);
            txtFirstName.TabIndex = 7;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(130, 156);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(344, 31);
            txtLastName.TabIndex = 8;
            // 
            // dgvname
            // 
            dgvname.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvname.Location = new Point(52, 218);
            dgvname.MultiSelect = false;
            dgvname.Name = "dgvname";
            dgvname.RowHeadersWidth = 62;
            dgvname.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvname.Size = new Size(678, 198);
            dgvname.TabIndex = 9;
            dgvname.CellClick += dgvname_CellClick;
            dgvname.CellContentClick += dgvname_CellContentClick;
            dgvname.Click += dgvname_Click;
            // 
            // PersonForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(827, 450);
            Controls.Add(dgvname);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(lblLastName);
            Controls.Add(lblFirstName);
            Controls.Add(btnBack);
            Controls.Add(btnRefresh);
            Controls.Add(button3);
            Controls.Add(btnEdite);
            Controls.Add(btnAdd);
            Name = "PersonForm";
            Text = "PersonForm";
            Load += btnAdd_Load;
            ((System.ComponentModel.ISupportInitialize)dgvname).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAdd;
        private Button btnEdite;
        private Button button3;
        private Button btnRefresh;
        private Button btnBack;
        private Label lblFirstName;
        private Label lblLastName;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private DataGridView dgvname;
    }
}