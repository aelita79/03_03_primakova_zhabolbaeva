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
using System.Xml.Linq;

namespace _03._03
{
    public partial class Add : Form


    {

        private string connectionString = "server=cfif31.ru; port=3306; username=ISPr25-21_PrimakovaNS; password=ISPr25-21_PrimakovaNS; database=ISPr25-21_PrimakovaNS_praktika3; SslMode=none";
        public Add()
        {
            InitializeComponent();
            LoadAuthors();
        }
        private void LoadAuthors()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT idauthor, author_name FROM author ORDER BY author_name";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    
                    cbAuthor.DataSource = dt;
                    cbAuthor.DisplayMember = "author_name";   
                    cbAuthor.ValueMember = "idauthor"; 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки авторов: " + ex.Message, "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                MessageBox.Show("Введите название книги!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbName.Focus();
                return;
            }

            if (cbAuthor.SelectedValue == null)
            {
                MessageBox.Show("Выберите автора!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbAuthor.Focus();
                return;
            }

            decimal price;
            if (!decimal.TryParse(tbPrice.Text, out price) || price <= 0)
            {
                MessageBox.Show("Введите корректную цену (больше 0)!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbPrice.Focus();
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = "INSERT INTO book (name, author_id, cena) VALUES (@name, @author_id, @cena)";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@name", tbName.Text.Trim());
                    cmd.Parameters.AddWithValue("@author_id", cbAuthor.SelectedValue);
                    cmd.Parameters.AddWithValue("@cena", price);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Книга успешно добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось добавить книгу.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
