using Microsoft.Data.SqlClient;

namespace TestDemo2
{
    public partial class AuthForm : Form
    {
        public AuthForm()
        {
            InitializeComponent();
            this.CenterToScreen();
        }

        private readonly string connectionString = "Data Source=CUKW\\SQLEXPRESS;Initial Catalog=Demo;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        private async void AuthForm_Load(object sender, EventArgs e)
        {

        }

        private async void AuthUser_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(LoginBox.Text) || string.IsNullOrWhiteSpace(PwdBox.Text))
            {
                MessageBox.Show("Не заполнены все поля", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (var con = new SqlConnection(connectionString))
            {
                await con.OpenAsync();
                using (var com = new SqlCommand("select * from users where login=@login and password=@password", con))
                {
                    com.Parameters.AddWithValue("@login", LoginBox.Text.Trim());
                    com.Parameters.AddWithValue("@password", PwdBox.Text.Trim());

                    using (var r = await com.ExecuteReaderAsync())
                    {
                        if (!await r.ReadAsync())
                        {
                            MessageBox.Show("Не удалось найти пользователя", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        this.Hide();
                        var mf = new MainForm(new User((string)r[1], (string)r[2], (string)r[3], (string)r[4]));
                        mf.Show();
                    }
                }
            }
        }

        private void AuthGuest_Click(object sender, EventArgs e)
        {
            this.Hide();
            var mf = new MainForm();
            mf.Show();
        }
    }
}
