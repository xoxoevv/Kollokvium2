using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kollokvium2
{
    public partial class MainForm : Form
    {
        private List<Equipment> equipmentList = new List<Equipment>();
        private List<Booking> bookingList = new List<Booking>();

        public MainForm()
        {
            InitializeComponent();
            LoadEquipment();
            UpdateAvailableList();
            UpdateBookedList();
        }

        private void LoadEquipment()
        {
            equipmentList.Add(new Equipment("Экскаватор", "Lamborgini", 3));
            equipmentList.Add(new Equipment("Бульдозер", "GYRKO D6", 2));
            equipmentList.Add(new Equipment("Кран", "KFC 71", 1));
            equipmentList.Add(new Equipment("Бетономешалка", "CHANGAN", 4));
        }

        public void UpdateAvailableList()
        {
            listBoxAvailable.Items.Clear();
            foreach (Equipment eq in equipmentList)
            {
                listBoxAvailable.Items.Add(eq.GetInfo());
            }
        }

        public void UpdateBookedList()
        {
            listBoxBooked.Items.Clear();
            foreach (Booking b in bookingList)
            {
                listBoxBooked.Items.Add(b.GetInfo());
            }
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            if (listBoxAvailable.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите технику!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = listBoxAvailable.SelectedIndex;
            Equipment selected = equipmentList[index];

            if (selected.Quantity <= 0)
            {
                MessageBox.Show("Нет доступных единиц!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Data form2 = new Data(selected);
            if (form2.ShowDialog() == DialogResult.OK)
            {
                Booking newBooking = new Booking(selected, form2.ForemanName, form2.StartDate, form2.EndDate);
                bookingList.Add(newBooking);
                selected.Quantity--;

                UpdateAvailableList();
                UpdateBookedList();

                MessageBox.Show("Бронирование успешно!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void btnCheck_Click(object sender, EventArgs e)
        {
            DateTime today = DateTime.Now.Date;
            List<Booking> overdue = new List<Booking>();

            foreach (Booking b in bookingList)
            {
                if (b.EndDate.Date <= today)
                {
                    overdue.Add(b);
                }
            }

            foreach (Booking b in overdue)
            {
                b.Equipment.Quantity++;
                bookingList.Remove(b);
            }

            UpdateAvailableList();
            UpdateBookedList();

            if (overdue.Count > 0)
                MessageBox.Show($"Возвращено на базу: {overdue.Count} единиц", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Нет просроченных бронирований", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}