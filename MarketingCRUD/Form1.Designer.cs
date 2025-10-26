namespace MarketingCRUD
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btnAdd = new Button();
            lblName = new Label();
            txtName = new TextBox();
            lblBudget = new Label();
            numBudget = new NumericUpDown();
            lblStartDate = new Label();
            dtpStartDate = new DateTimePicker();
            lblEndDate = new Label();
            dtpEndDate = new DateTimePicker();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            dgvCampaigns = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)numBudget).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCampaigns).BeginInit();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.BackgroundImage = (Image)resources.GetObject("btnAdd.BackgroundImage");
            btnAdd.BackgroundImageLayout = ImageLayout.Stretch;
            btnAdd.Font = new Font("Segoe UI", 12F);
            btnAdd.Location = new Point(66, 458);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(263, 64);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add Campaign";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.BackColor = Color.Transparent;
            lblName.Font = new Font("Segoe UI", 12F);
            lblName.Location = new Point(66, 45);
            lblName.Name = "lblName";
            lblName.Size = new Size(198, 32);
            lblName.TabIndex = 1;
            lblName.Text = "Campaign Name:";
            // 
            // txtName
            // 
            txtName.BackColor = SystemColors.ScrollBar;
            txtName.Font = new Font("Segoe UI", 12F);
            txtName.Location = new Point(66, 90);
            txtName.Name = "txtName";
            txtName.Size = new Size(385, 39);
            txtName.TabIndex = 2;
            // 
            // lblBudget
            // 
            lblBudget.AutoSize = true;
            lblBudget.BackColor = Color.Transparent;
            lblBudget.Font = new Font("Segoe UI", 12F);
            lblBudget.Location = new Point(66, 132);
            lblBudget.Name = "lblBudget";
            lblBudget.Size = new Size(130, 32);
            lblBudget.TabIndex = 3;
            lblBudget.Text = "Budget ($):";
            // 
            // numBudget
            // 
            numBudget.BackColor = SystemColors.ScrollBar;
            numBudget.Font = new Font("Segoe UI", 12F);
            numBudget.Location = new Point(66, 172);
            numBudget.Name = "numBudget";
            numBudget.Size = new Size(385, 39);
            numBudget.TabIndex = 4;
            // 
            // lblStartDate
            // 
            lblStartDate.AutoSize = true;
            lblStartDate.BackColor = Color.Transparent;
            lblStartDate.Font = new Font("Segoe UI", 12F);
            lblStartDate.Location = new Point(66, 226);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(124, 32);
            lblStartDate.TabIndex = 5;
            lblStartDate.Text = "Start Date:";
            // 
            // dtpStartDate
            // 
            dtpStartDate.CalendarMonthBackground = SystemColors.ScrollBar;
            dtpStartDate.Font = new Font("Segoe UI", 12F);
            dtpStartDate.Location = new Point(66, 261);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(385, 39);
            dtpStartDate.TabIndex = 6;
            // 
            // lblEndDate
            // 
            lblEndDate.AutoSize = true;
            lblEndDate.BackColor = Color.Transparent;
            lblEndDate.Font = new Font("Segoe UI", 12F);
            lblEndDate.Location = new Point(66, 317);
            lblEndDate.Name = "lblEndDate";
            lblEndDate.Size = new Size(116, 32);
            lblEndDate.TabIndex = 7;
            lblEndDate.Text = "End Date:";
            // 
            // dtpEndDate
            // 
            dtpEndDate.CalendarMonthBackground = SystemColors.ScrollBar;
            dtpEndDate.Font = new Font("Segoe UI", 12F);
            dtpEndDate.Location = new Point(66, 352);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(385, 39);
            dtpEndDate.TabIndex = 8;
            // 
            // btnUpdate
            // 
            btnUpdate.BackgroundImage = (Image)resources.GetObject("btnUpdate.BackgroundImage");
            btnUpdate.BackgroundImageLayout = ImageLayout.Stretch;
            btnUpdate.Font = new Font("Segoe UI", 12F);
            btnUpdate.Location = new Point(349, 457);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(263, 65);
            btnUpdate.TabIndex = 9;
            btnUpdate.Text = "Update Campaign";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackgroundImage = (Image)resources.GetObject("btnDelete.BackgroundImage");
            btnDelete.BackgroundImageLayout = ImageLayout.Stretch;
            btnDelete.Font = new Font("Segoe UI", 12F);
            btnDelete.Location = new Point(713, 555);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(282, 56);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "Delete Campaign";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.BackgroundImage = (Image)resources.GetObject("btnClear.BackgroundImage");
            btnClear.BackgroundImageLayout = ImageLayout.Stretch;
            btnClear.Font = new Font("Segoe UI", 12F);
            btnClear.Location = new Point(1233, 553);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(282, 58);
            btnClear.TabIndex = 11;
            btnClear.Text = "Clear Form";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // dgvCampaigns
            // 
            dgvCampaigns.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCampaigns.Location = new Point(713, 68);
            dgvCampaigns.Name = "dgvCampaigns";
            dgvCampaigns.RowHeadersWidth = 62;
            dgvCampaigns.Size = new Size(802, 454);
            dgvCampaigns.TabIndex = 12;
            dgvCampaigns.CellClick += dgvCampaigns_CellClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SkyBlue;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1788, 801);
            Controls.Add(dgvCampaigns);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(dtpEndDate);
            Controls.Add(lblEndDate);
            Controls.Add(dtpStartDate);
            Controls.Add(lblStartDate);
            Controls.Add(numBudget);
            Controls.Add(lblBudget);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(btnAdd);
            FormBorderStyle = FormBorderStyle.SizableToolWindow;
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)numBudget).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCampaigns).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAdd;
        private Label lblName;
        private TextBox txtName;
        private Label lblBudget;
        private NumericUpDown numBudget;
        private Label lblStartDate;
        private DateTimePicker dtpStartDate;
        private Label lblEndDate;
        private DateTimePicker dtpEndDate;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private DataGridView dgvCampaigns;
    }
}
