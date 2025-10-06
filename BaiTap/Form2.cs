using System;
using System.Drawing;
using System.Windows.Forms;

namespace BaiTap
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        public Form2(string fileName)
        {
            InitializeComponent();
            pictureBox2.Image = new Bitmap(fileName);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            this.Text = System.IO.Path.GetFileName(fileName);
        }
    }
}
