using System;
using System.Windows.Forms;

namespace Kollokvium2
{
    public partial class Data : Form
    {
        public string ForemanName { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }

        private Equipment equipmentToBook;

        public Data(Equipment equipment)
        {
            InitializeComponent();

            buttonOk.Click += btnOk_Click;
            buttonCancel.Click += btnCancel_Click;

            equipmentToBook = equipment;
            lblTitle.Text = $"Бронирование: {equipment.Type} {equipment.Brand}";
            dateStart.Value = DateTime.Now;
            dateEnd.Value = DateTime.Now.AddDays(3);
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtForeman.Text))
            {
                MessageBox.Show("Введите имя прораба!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dateEnd.Value.Date < dateStart.Value.Date)
            {
                MessageBox.Show("Дата возврата не может быть раньше даты начала!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ForemanName = txtForeman.Text;
            StartDate = dateStart.Value;
            EndDate = dateEnd.Value;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}