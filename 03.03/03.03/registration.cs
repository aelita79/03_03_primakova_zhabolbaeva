using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace _03._03
{
    public partial class registration : Form
    {
        private string connectionString = "server=cfif31.ru; port=3306; username=ISPr25-21_PrimakovaNS; password=ISPr25-21_PrimakovaNS; database=ISPr25-21_PrimakovaNS_praktika3; SslMode=none";
        public registration()
        {
            InitializeComponent();
            LoadRoles();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            
                string lastname = textBox1.Text.Trim();
                string firstname = textBox2.Text.Trim();
                string surname = textBox3.Text.Trim();
                string login = textBox4.Text.Trim();
                string password = textBox5.Text.Trim();

                if (string.IsNullOrWhiteSpace(lastname) ||
                    string.IsNullOrWhiteSpace(firstname) ||
                    string.IsNullOrWhiteSpace(surname) ||
                    string.IsNullOrWhiteSpace(login) ||
                    string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    using (var conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();

                        
                        var checkCmd = new MySqlCommand("SELECT COUNT(*) FROM librarian WHERE login = @login", conn);
                        checkCmd.Parameters.AddWithValue("@login", login);

                        if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Такой логин уже занят!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            textBox4.Focus();
                            return;
                        }

                        
                        var insertCmd = new MySqlCommand(
                            "INSERT INTO librarian (last_name, first_name, surname, login, password) VALUES (@ln, @fn, @sn, @log, @pas)",
                            conn);

                        insertCmd.Parameters.AddWithValue("@ln", lastname);
                        insertCmd.Parameters.AddWithValue("@fn", firstname);
                        insertCmd.Parameters.AddWithValue("@sn", surname);
                        insertCmd.Parameters.AddWithValue("@log", login);
                        insertCmd.Parameters.AddWithValue("@pas", password);

                        if (insertCmd.ExecuteNonQuery() > 0)
                        {
                            MessageBox.Show($"Успех! Добро пожаловать, {lastname} {firstname}!", "Регистрация",
            
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            ClearFields();
                            new Form1().Show();
                            this.Hide();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
        }


            private void ClearFields()
            {
                textBox1.Focus();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                textBox5.Clear();


            }
            private void LoadRoles()
            {
                
            }

            private void label1_Click(object sender, EventArgs e)
            {

            }

            private void label3_Click(object sender, EventArgs e)
            {

            }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}