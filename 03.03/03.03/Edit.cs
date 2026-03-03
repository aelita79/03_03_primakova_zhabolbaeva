using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _03._03
{
    public partial class Edit : Form
    {
        private int bookId;
        public Edit(int id, string name, string author, decimal price)
        {
            InitializeComponent();
            bookId = id;
            textBox1.Text = name;
            textBox2.Text = author;
            textBox3.Text = price.ToString();
        }

        private void Edit_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string connectionString = "server=cfif31.ru; port=3306; username=ISPr25-21_PrimakovaNS; password=ISPr25-21_PrimakovaNS; database=ISPr25-21_PrimakovaNS_praktika3; Sslmode=none";
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "UPDATE book SET name = @name, author_id = @author, cena = @price WHERE idbook = @idbook";
                    MySqlCommand command = new MySqlCommand(query, connection);
                    command.Parameters.AddWithValue("@name", textBox1.Text);
                    command.Parameters.AddWithValue("@author", textBox2.Text);
                    command.Parameters.AddWithValue("@price", Convert.ToDecimal(textBox3.Text));
                    command.Parameters.AddWithValue("@idbook", bookId);
                    command.ExecuteNonQuery();

                    MessageBox.Show("Запись успешно обновлена.");
                    this.Close(); 
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }
    }
}
