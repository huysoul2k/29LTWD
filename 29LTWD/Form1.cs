namespace _29LTWD
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public delegate void delPassData(TextBox text);

        private void button1_Click_1(object sender, EventArgs e)
        {
            string taiKhoan = "HySouL2K";
            string matKhau = "huyhoi123";
            string taiKhoan2 = "ChoNguyet";
            string matKhau2 = "123";
            string userInput = textBox1.Text;
            string passInput = textBox2.Text;
            if (userInput == taiKhoan && passInput == matKhau) 
            {
                MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);  
                Form2 frm2 = new Form2(userInput);
                frm2.Show();
                this.Hide();
            }
            else
            if (userInput == taiKhoan2 && passInput == matKhau2)
            {
                MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Form2 frm2 = new Form2(userInput);
                frm2.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Sai tên tài khoản hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}