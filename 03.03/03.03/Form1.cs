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
    public partial class Form1 : Form
    {
        //string connectionString = "server=cfif31.ru; port=3306; username=ISPr25-21_PrimakovaNS; password=ISPr25-21_PrimakovaNS; database=ISPr25-21_PrimakovaNS_praktika3; Sslmode=none";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text;
            string password = textBox2.Text;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль!");
                return;
            }

            using (var connection = new MySqlConnection("server=cfif31.ru; port=3306; username=ISPr25-21_PrimakovaNS; password=ISPr25-21_PrimakovaNS; database=ISPr25-21_PrimakovaNS_praktika3; Sslmode=none"))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT COUNT(*) FROM librarian WHERE login = @login AND password = @password";

                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@password", password);
                        int result = Convert.ToInt32(cmd.ExecuteScalar());

                        if (result > 0)
                        {
                            MessageBox.Show("Успешный вход!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Form2 mainForm = new Form2();
                            mainForm.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message, "Критическая ошибка");
                }
            }
        }
     }
 }

        //private void button2_Click(object sender, EventArgs e)
        //{
        //    //registration form3 = new registration();
        //    //form3.Show();
        //    //this.Hide();
        //}
    

