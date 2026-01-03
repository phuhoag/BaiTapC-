namespace BaiTapWinform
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
            lblFromDate = new Label();
            lblToDate = new Label();
            lblTotalElectricity = new Label();
            lblHouseholds = new Label();
            dtpFromDate = new DateTimePicker();
            dtpToDate = new DateTimePicker();
            txtTotalElectricity = new TextBox();
            txtHouseholds = new TextBox();
            chkCovidSupport = new CheckBox();
            btnCalculate = new Button();
            lblResult = new Label();
            dgvResult = new DataGridView();
            colTier = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colConsumption = new DataGridViewTextBoxColumn();
            colAmount = new DataGridViewTextBoxColumn();
            lblPayment = new Label();
            lblPreTax = new Label();
            lblVAT = new Label();
            lblTotal = new Label();
            txtPreTax = new TextBox();
            txtVAT = new TextBox();
            txtTotal = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvResult).BeginInit();
            SuspendLayout();
            // 
            // lblFromDate
            // 
            lblFromDate.AutoSize = true;
            lblFromDate.Location = new Point(25, 30);
            lblFromDate.Name = "lblFromDate";
            lblFromDate.Size = new Size(109, 15);
            lblFromDate.TabIndex = 0;
            lblFromDate.Text = "Từ ngày - đến ngày";
            // 
            // lblToDate
            // 
            lblToDate.AutoSize = true;
            lblToDate.Location = new Point(435, 30);
            lblToDate.Name = "lblToDate";
            lblToDate.Size = new Size(0, 15);
            lblToDate.TabIndex = 1;
            // 
            // lblTotalElectricity
            // 
            lblTotalElectricity.AutoSize = true;
            lblTotalElectricity.Location = new Point(25, 70);
            lblTotalElectricity.Name = "lblTotalElectricity";
            lblTotalElectricity.Size = new Size(169, 15);
            lblTotalElectricity.TabIndex = 2;
            lblTotalElectricity.Text = "Tổng điện năng tiêu thụ (kWh)";
            // 
            // lblHouseholds
            // 
            lblHouseholds.AutoSize = true;
            lblHouseholds.Location = new Point(25, 110);
            lblHouseholds.Name = "lblHouseholds";
            lblHouseholds.Size = new Size(119, 15);
            lblHouseholds.TabIndex = 3;
            lblHouseholds.Text = "Số hộ dùng điện (hộ)";
            // 
            // dtpFromDate
            // 
            dtpFromDate.Format = DateTimePickerFormat.Short;
            dtpFromDate.Location = new Point(435, 24);
            dtpFromDate.Name = "dtpFromDate";
            dtpFromDate.Size = new Size(150, 23);
            dtpFromDate.TabIndex = 4;
            // 
            // dtpToDate
            // 
            dtpToDate.Format = DateTimePickerFormat.Short;
            dtpToDate.Location = new Point(645, 24);
            dtpToDate.Name = "dtpToDate";
            dtpToDate.Size = new Size(150, 23);
            dtpToDate.TabIndex = 5;
            // 
            // txtTotalElectricity
            // 
            txtTotalElectricity.Location = new Point(435, 67);
            txtTotalElectricity.Name = "txtTotalElectricity";
            txtTotalElectricity.Size = new Size(360, 23);
            txtTotalElectricity.TabIndex = 6;
            txtTotalElectricity.Text = "0";
            txtTotalElectricity.TextAlign = HorizontalAlignment.Right;
            // 
            // txtHouseholds
            // 
            txtHouseholds.Location = new Point(435, 107);
            txtHouseholds.Name = "txtHouseholds";
            txtHouseholds.Size = new Size(360, 23);
            txtHouseholds.TabIndex = 7;
            txtHouseholds.Text = "1";
            txtHouseholds.TextAlign = HorizontalAlignment.Right;
            // 
            // chkCovidSupport
            // 
            chkCovidSupport.AutoSize = true;
            chkCovidSupport.Location = new Point(25, 147);
            chkCovidSupport.Name = "chkCovidSupport";
            chkCovidSupport.Size = new Size(128, 19);
            chkCovidSupport.TabIndex = 8;
            chkCovidSupport.Text = "Hỗ trợ COVID đợt 4";
            chkCovidSupport.UseVisualStyleBackColor = true;
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.RoyalBlue;
            btnCalculate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCalculate.ForeColor = Color.White;
            btnCalculate.Location = new Point(435, 137);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(195, 35);
            btnCalculate.TabIndex = 9;
            btnCalculate.Text = "🔍 Tính toán";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblResult.ForeColor = Color.Crimson;
            lblResult.Location = new Point(25, 190);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(60, 19);
            lblResult.TabIndex = 10;
            lblResult.Text = "Kết quả";
            // 
            // dgvResult
            // 
            dgvResult.AllowUserToAddRows = false;
            dgvResult.AllowUserToDeleteRows = false;
            dgvResult.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResult.Columns.AddRange(new DataGridViewColumn[] { colTier, colPrice, colConsumption, colAmount });
            dgvResult.Location = new Point(25, 220);
            dgvResult.Name = "dgvResult";
            dgvResult.ReadOnly = true;
            dgvResult.RowHeadersWidth = 51;
            dgvResult.Size = new Size(770, 200);
            dgvResult.TabIndex = 11;
            // 
            // colTier
            // 
            colTier.HeaderText = "";
            colTier.MinimumWidth = 6;
            colTier.Name = "colTier";
            colTier.ReadOnly = true;
            colTier.Width = 120;
            // 
            // colPrice
            // 
            colPrice.HeaderText = "ĐƠN GIÁ THEO QĐ 648/QĐ-BCT (đồng/kWh)";
            colPrice.MinimumWidth = 6;
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            colPrice.Width = 200;
            // 
            // colConsumption
            // 
            colConsumption.HeaderText = "SẢN LƯỢNG (kWh)";
            colConsumption.MinimumWidth = 6;
            colConsumption.Name = "colConsumption";
            colConsumption.ReadOnly = true;
            colConsumption.Width = 180;
            // 
            // colAmount
            // 
            colAmount.HeaderText = "THÀNH TIỀN (đồng)";
            colAmount.MinimumWidth = 6;
            colAmount.Name = "colAmount";
            colAmount.ReadOnly = true;
            colAmount.Width = 180;
            // 
            // lblPayment
            // 
            lblPayment.AutoSize = true;
            lblPayment.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPayment.ForeColor = Color.Crimson;
            lblPayment.Location = new Point(25, 440);
            lblPayment.Name = "lblPayment";
            lblPayment.Size = new Size(78, 19);
            lblPayment.TabIndex = 12;
            lblPayment.Text = "Thành tiền";
            // 
            // lblPreTax
            // 
            lblPreTax.AutoSize = true;
            lblPreTax.Location = new Point(25, 480);
            lblPreTax.Name = "lblPreTax";
            lblPreTax.Size = new Size(111, 15);
            lblPreTax.TabIndex = 13;
            lblPreTax.Text = "Tiền điện chưa thuế";
            // 
            // lblVAT
            // 
            lblVAT.AutoSize = true;
            lblVAT.Location = new Point(25, 515);
            lblVAT.Name = "lblVAT";
            lblVAT.Size = new Size(139, 15);
            lblVAT.TabIndex = 14;
            lblVAT.Text = "Thuế GTGT (8%) tiền điện";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotal.ForeColor = Color.Crimson;
            lblTotal.Location = new Point(25, 550);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(193, 15);
            lblTotal.TabIndex = 15;
            lblTotal.Text = "Tổng cộng tiền thanh toán (đồng)";
            // 
            // txtPreTax
            // 
            txtPreTax.Location = new Point(435, 477);
            txtPreTax.Name = "txtPreTax";
            txtPreTax.ReadOnly = true;
            txtPreTax.Size = new Size(360, 23);
            txtPreTax.TabIndex = 16;
            txtPreTax.TextAlign = HorizontalAlignment.Right;
            // 
            // txtVAT
            // 
            txtVAT.Location = new Point(435, 512);
            txtVAT.Name = "txtVAT";
            txtVAT.ReadOnly = true;
            txtVAT.Size = new Size(360, 23);
            txtVAT.TabIndex = 17;
            txtVAT.TextAlign = HorizontalAlignment.Right;
            // 
            // txtTotal
            // 
            txtTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtTotal.Location = new Point(435, 547);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(360, 23);
            txtTotal.TabIndex = 18;
            txtTotal.TextAlign = HorizontalAlignment.Right;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 600);
            Controls.Add(txtTotal);
            Controls.Add(txtVAT);
            Controls.Add(txtPreTax);
            Controls.Add(lblTotal);
            Controls.Add(lblVAT);
            Controls.Add(lblPreTax);
            Controls.Add(lblPayment);
            Controls.Add(dgvResult);
            Controls.Add(lblResult);
            Controls.Add(btnCalculate);
            Controls.Add(chkCovidSupport);
            Controls.Add(txtHouseholds);
            Controls.Add(txtTotalElectricity);
            Controls.Add(dtpToDate);
            Controls.Add(dtpFromDate);
            Controls.Add(lblHouseholds);
            Controls.Add(lblTotalElectricity);
            Controls.Add(lblToDate);
            Controls.Add(lblFromDate);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tính Tiền Điện";
            ((System.ComponentModel.ISupportInitialize)dgvResult).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFromDate;
        private Label lblToDate;
        private Label lblTotalElectricity;
        private Label lblHouseholds;
        private DateTimePicker dtpFromDate;
        private DateTimePicker dtpToDate;
        private TextBox txtTotalElectricity;
        private TextBox txtHouseholds;
        private CheckBox chkCovidSupport;
        private Button btnCalculate;
        private Label lblResult;
        private DataGridView dgvResult;
        private DataGridViewTextBoxColumn colTier;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colConsumption;
        private DataGridViewTextBoxColumn colAmount;
        private Label lblPayment;
        private Label lblPreTax;
        private Label lblVAT;
        private Label lblTotal;
        private TextBox txtPreTax;
        private TextBox txtVAT;
        private TextBox txtTotal;
    }
}
