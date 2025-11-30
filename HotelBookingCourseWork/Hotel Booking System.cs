using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HotelBookingCourseWork.Models;

namespace HotelBookingCourseWork
{
    public partial class ListRooms : Form
    {
        private HotelBookingCourseWork.Models.HotelManager manager = new HotelBookingCourseWork.Models.HotelManager();
        private int nextRoomId = 1;

        public ListRooms()
        {
            InitializeComponent();
            InitializeUi();
        }

        private void InitializeUi()
        {
            // Inicializar ComboBox para tipo de habitación
            cbRoomType.Items.Clear();
            cbRoomType.Items.Add("Economy");
            cbRoomType.Items.Add("Standard");
            cbRoomType.Items.Add("Luxury");
            cbRoomType.SelectedIndex = 0;

            // Inicializar ComboBox para estado
            cbStatus.Items.Clear();
            cbStatus.Items.Add("Free");
            cbStatus.Items.Add("Booked");
            cbStatus.SelectedIndex = 0;

            // Hacer TextBox de precio de solo lectura
            txtPrice.ReadOnly = true;

            // Actualizar precio inicial
            UpdateRoomPrice();
        }

        private void UpdateRoomPrice()
        {
            string type = cbRoomType.SelectedItem?.ToString() ?? "Economy";

            double price = 0;
            switch (type)
            {
                case "Economy":
                    price = 50;
                    break;
                case "Standard":
                    price = 80;
                    break;
                case "Luxury":
                    price = 120;
                    break;
            }

            txtPrice.Text = price.ToString();
        }

        private void cbRoomType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateRoomPrice();
        }

        private void btnAddRoom_Click(object sender, EventArgs e)
        {
            try
            {
                string type = cbRoomType.SelectedItem.ToString();
                double price = double.Parse(txtPrice.Text);
                string status = cbStatus.SelectedItem.ToString();

                int capacity = 2;
                if (type == "Standard") capacity = 3;
                if (type == "Luxury") capacity = 4;

                HotelBookingCourseWork.Models.Room room;
                if (type == "Economy")
                    room = new HotelBookingCourseWork.Models.EconomyRoom(nextRoomId, capacity, price, status);
                else if (type == "Standard")
                    room = new HotelBookingCourseWork.Models.StandardRoom(nextRoomId, capacity, price, status);
                else
                    room = new HotelBookingCourseWork.Models.LuxuryRoom(nextRoomId, capacity, price, status);

                manager.AddRoom(room);
                nextRoomId++;

                lstRooms.Items.Add(
                    $"ID:{room.Id} | {type} | Cap:{capacity} | Price:{price} | {status}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding room: " + ex.Message);
            }
        }

        private void btnUpdateRoom_Click(object sender, EventArgs e)
        {
            // Por ahora sin lógica
        }

        private void btnDeleteRoom_Click(object sender, EventArgs e)
        {
            // Por ahora sin lógica
        }

        private void btnCreateReservation_Click(object sender, EventArgs e)
        {
            // Lógica comentada porque faltan métodos en HotelManager y constructor en Reservation.
            // Para implementar: Agrega métodos a HotelManager (GetRooms, GetRoomById, AddReservation, GetReservations)
            // y un constructor a Reservation que tome los parámetros necesarios.
            MessageBox.Show("Reservation logic not implemented yet.");
        }

        // Eventos vacíos o no utilizados (puedes eliminarlos si no los necesitas)
        private void tabPage1_Click(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void tabPage1_Click_1(object sender, EventArgs e)
        {
        }

        private void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void label7_Click(object sender, EventArgs e)
        {
        }

        private void label8_Click(object sender, EventArgs e)
        {
        }

        private void lblSummary_Click(object sender, EventArgs e)
        {
        }
    }
}
