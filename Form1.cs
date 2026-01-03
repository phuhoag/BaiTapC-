namespace BaiTapWinform
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            dtpFromDate.Value = new DateTime(2022, 4, 14);
            dtpToDate.Value = new DateTime(2022, 5, 13);
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInputs())
                    return;

                int totalElectricity = int.Parse(txtTotalElectricity.Text);
                int households = int.Parse(txtHouseholds.Text);
                bool covidSupport = chkCovidSupport.Checked;

                double electricityPerHousehold = (double)totalElectricity / households;

                var tiers = CalculateTiers(electricityPerHousehold);

                dgvResult.Rows.Clear();

                double totalAmount = 0;

                foreach (var tier in tiers)
                {
                    double amount = tier.Consumption * tier.Price;
                    totalAmount += amount;

                    dgvResult.Rows.Add(
                        tier.Name,
                        tier.Price.ToString("N0"),
                        tier.Consumption.ToString("N0"),
                        amount > 0 ? amount.ToString("N0") : ""
                    );
                }

                totalAmount *= households;

                if (covidSupport)
                {
                    totalAmount *= 0.9;
                }

                double vat = totalAmount * 0.08;
                double total = totalAmount + vat;

                txtPreTax.Text = totalAmount.ToString("N0");
                txtVAT.Text = vat.ToString("N0");
                txtTotal.Text = total.ToString("N0");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtTotalElectricity.Text))
            {
                MessageBox.Show("Vui lòng nhập tổng điện năng tiêu thụ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTotalElectricity.Focus();
                return false;
            }

            if (!int.TryParse(txtTotalElectricity.Text, out int electricity) || electricity < 0)
            {
                MessageBox.Show("Tổng điện năng tiêu thụ phải là số nguyên không âm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTotalElectricity.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtHouseholds.Text))
            {
                MessageBox.Show("Vui lòng nhập số hộ dùng điện!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHouseholds.Focus();
                return false;
            }

            if (!int.TryParse(txtHouseholds.Text, out int households) || households <= 0)
            {
                MessageBox.Show("Số hộ dùng điện phải là số nguyên dương!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHouseholds.Focus();
                return false;
            }

            return true;
        }

        private List<ElectricityTier> CalculateTiers(double totalConsumption)
        {
            var tiers = new List<ElectricityTier>
            {
                new ElectricityTier { Name = "Bậc thang 1", Price = 1678, MaxKwh = 50 },
                new ElectricityTier { Name = "Bậc thang 2", Price = 1734, MaxKwh = 50 },
                new ElectricityTier { Name = "Bậc thang 3", Price = 2014, MaxKwh = 100 },
                new ElectricityTier { Name = "Bậc thang 4", Price = 2536, MaxKwh = 100 },
                new ElectricityTier { Name = "Bậc thang 5", Price = 2834, MaxKwh = 100 },
                new ElectricityTier { Name = "Bậc thang 6", Price = 2927, MaxKwh = double.MaxValue }
            };

            double remainingConsumption = totalConsumption;

            foreach (var tier in tiers)
            {
                if (remainingConsumption <= 0)
                {
                    tier.Consumption = 0;
                    continue;
                }

                if (remainingConsumption >= tier.MaxKwh)
                {
                    tier.Consumption = tier.MaxKwh;
                    remainingConsumption -= tier.MaxKwh;
                }
                else
                {
                    tier.Consumption = remainingConsumption;
                    remainingConsumption = 0;
                }
            }

            return tiers;
        }

        private class ElectricityTier
        {
            public string Name { get; set; }
            public double Price { get; set; }
            public double MaxKwh { get; set; }
            public double Consumption { get; set; }
        }
    }
}
