using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TestDemo2.models;
using TestDemo2.Tempates;
using TestDemo2.ModalForm;

namespace TestDemo2
{
    public partial class MainForm : Form
    {
        private readonly User? user;
        private readonly string connectionString = "Data Source=CUKW\\SQLEXPRESS;Initial Catalog=Demo;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        public MainForm(User? user = null)
        {
            InitializeComponent();
            this.user = user;

            if (user is null)
                UsePanel.Visible = false;

            else
            {
                switch (user.Role)
                {
                    case "Администратор":
                        break;
                    case "Менеджер":
                        break;
                    case "Авторизированный пользователь":
                        break;
                }
            }

        }

        private List<Product> GetListProduct()
        {
            var items = new List<Product>();
            using (var con = new SqlConnection(connectionString))
            {
                con.Open();
                using (var com = new SqlCommand("select * from items", con))
                {
                    using (var r = com.ExecuteReader())
                    {
                        while ( r.Read())
                        {

                            items.Add(new Product(
                                (string)r[0],
                                (string)r[1],
                                (string)r[2],
                                (double)r[3],
                                (string)r[4],
                                (string)r[5],
                                (string)r[6],
                                (double)r[7],
                                (double)r[8],
                                (string)r[9],
                                Image.FromFile(string.Concat("C:\\Users\\kan14\\source\\repos\\TestDemo2\\TestDemo2\\data\\", r.IsDBNull(10) ? "picture.png" : (string)r[10]))
                                ));

                        }
                    }
                }
            }
            return items;
        }

        private void LoadPanel(List<Product> items)
        {
            CardPanel.Controls.Clear();
            foreach (var item in items)
            {
                var card = new CardTemplates();
                if (item.Discount > 15)
                    card.BackColor = ColorTranslator.FromHtml("#2E8B57");

                card.SetData(item.Category, item.Name, item.Description, item.Creator, item.Dealer, item.Price, item.Unit, item.Count, item.Discount, item.Picture);



                card.Tag = item;
                card.Click += ClickCard;

                CardPanel.Controls.Add(card);
            }
        }

        private void ClickCard(object sender, EventArgs e)
        {
            if (sender is not CardTemplates card)
                return;

            var info = (Product)card.Tag;
            using (var mp = new ModalProduct())
            {
                mp.Owner = this;
                mp.ShowDialog();
            }
        }

        public async void UpdateList()
        {
            await LoadPanel(await GetListProduct());
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            Greeter.Text += user is null ? "Guest" : $"{user.Surname} {user.FName} {user.SName}";

            await LoadPanel(GetListProduct());


        }

        private void BackBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            var af = new AuthForm();
            af.Show();
        }

        private async void FindBox_TextChanged(object sender, EventArgs e)
        {
            var items = new List<Product>();
            using (var con = new SqlConnection(connectionString))
            {
                await con.OpenAsync();
                using (var com = new SqlCommand("select * from items where name=@var or unit=@var or dealer=@var or creator=@var or category=@var or description=@var", con))
                {
                    com.Parameters.AddWithValue("@var", FindBox.Text);

                    using (var r = await com.ExecuteReaderAsync())
                    {
                        while (await r.ReadAsync())
                        {

                            items.Add(new Product(
                                (string)r[0],
                                (string)r[1],
                                (string)r[2],
                                (double)r[3],
                                (string)r[4],
                                (string)r[5],
                                (string)r[6],
                                (double)r[7],
                                (double)r[8],
                                (string)r[9],
                                Image.FromFile(string.Concat("C:\\Users\\kan14\\source\\repos\\TestDemo2\\TestDemo2\\data\\", r.IsDBNull(10) ? "picture.png" : (string)r[10]))
                                ));

                        }
                    }
                }
            }

            await LoadPanel(items);
        }

        private async void FindBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back)
            {
                var items = new List<Product>();
                using (var con = new SqlConnection(connectionString))
                {
                    await con.OpenAsync();
                    using (var com = new SqlCommand("select * from items where name=@var or unit=@var or dealer=@var or creator=@var or category=@var or description=@var", con))
                    {
                        com.Parameters.AddWithValue("@var", FindBox.Text);

                        using (var r = await com.ExecuteReaderAsync())
                        {
                            while (await r.ReadAsync())
                            {

                                items.Add(new Product(
                                    (string)r[0],
                                    (string)r[1],
                                    (string)r[2],
                                    (double)r[3],
                                    (string)r[4],
                                    (string)r[5],
                                    (string)r[6],
                                    (double)r[7],
                                    (double)r[8],
                                    (string)r[9],
                                    Image.FromFile(string.Concat("C:\\Users\\kan14\\source\\repos\\TestDemo2\\TestDemo2\\data\\", r.IsDBNull(10) ? "picture.png" : (string)r[10]))
                                    ));

                            }
                        }
                    }
                }

                await LoadPanel(items);
            }
        }

        private async void возростаниюToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var items = new List<Product>();
            using (var con = new SqlConnection(connectionString))
            {
                await con.OpenAsync();
                using (var com = new SqlCommand("select * from items order by count asc", con))
                {
                    com.Parameters.AddWithValue("@var", FindBox.Text);

                    using (var r = await com.ExecuteReaderAsync())
                    {
                        while (await r.ReadAsync())
                        {

                            items.Add(new Product(
                                (string)r[0],
                                (string)r[1],
                                (string)r[2],
                                (double)r[3],
                                (string)r[4],
                                (string)r[5],
                                (string)r[6],
                                (double)r[7],
                                (double)r[8],
                                (string)r[9],
                                Image.FromFile(string.Concat("C:\\Users\\kan14\\source\\repos\\TestDemo2\\TestDemo2\\data\\", r.IsDBNull(10) ? "picture.png" : (string)r[10]))
                                ));

                        }
                    }
                }
            }

            await LoadPanel(items);
        }

        private async void убываниюToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var items = new List<Product>();
            using (var con = new SqlConnection(connectionString))
            {
                await con.OpenAsync();
                using (var com = new SqlCommand("select * from items order by count desc", con))
                {
                    com.Parameters.AddWithValue("@var", FindBox.Text);

                    using (var r = await com.ExecuteReaderAsync())
                    {
                        while (await r.ReadAsync())
                        {

                            items.Add(new Product(
                                (string)r[0],
                                (string)r[1],
                                (string)r[2],
                                (double)r[3],
                                (string)r[4],
                                (string)r[5],
                                (string)r[6],
                                (double)r[7],
                                (double)r[8],
                                (string)r[9],
                                Image.FromFile(string.Concat("C:\\Users\\kan14\\source\\repos\\TestDemo2\\TestDemo2\\data\\", r.IsDBNull(10) ? "picture.png" : (string)r[10]))
                                ));

                        }
                    }
                }
            }

            await LoadPanel(items);
        }

        private async void всеПоставщикиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await LoadPanel(await GetListProduct());
        }

        private async void обувьДляВасToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var items = new List<Product>();
            using (var con = new SqlConnection(connectionString))
            {
                await con.OpenAsync();
                using (var com = new SqlCommand("select * from items where dealer=@var", con))
                {
                    com.Parameters.AddWithValue("@var", "Обувь для вас");

                    using (var r = await com.ExecuteReaderAsync())
                    {
                        while (await r.ReadAsync())
                        {

                            items.Add(new Product(
                                (string)r[0],
                                (string)r[1],
                                (string)r[2],
                                (double)r[3],
                                (string)r[4],
                                (string)r[5],
                                (string)r[6],
                                (double)r[7],
                                (double)r[8],
                                (string)r[9],
                                Image.FromFile(string.Concat("C:\\Users\\kan14\\source\\repos\\TestDemo2\\TestDemo2\\data\\", r.IsDBNull(10) ? "picture.png" : (string)r[10]))
                                ));

                        }
                    }
                }
            }
            await LoadPanel(items);
        }

        private async void kariToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var items = new List<Product>();
            using (var con = new SqlConnection(connectionString))
            {
                await con.OpenAsync();
                using (var com = new SqlCommand("select * from items where dealer=@var", con))
                {
                    com.Parameters.AddWithValue("@var", "kari");

                    using (var r = await com.ExecuteReaderAsync())
                    {
                        while (await r.ReadAsync())
                        {

                            items.Add(new Product(
                                (string)r[0],
                                (string)r[1],
                                (string)r[2],
                                (double)r[3],
                                (string)r[4],
                                (string)r[5],
                                (string)r[6],
                                (double)r[7],
                                (double)r[8],
                                (string)r[9],
                                Image.FromFile(string.Concat("C:\\Users\\kan14\\source\\repos\\TestDemo2\\TestDemo2\\data\\", r.IsDBNull(10) ? "picture.png" : (string)r[10]))
                                ));

                        }
                    }
                }
            }
            await LoadPanel(items);
        }
    }
}
