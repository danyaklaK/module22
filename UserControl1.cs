using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Obuvnaya
{
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
        }

        public void Card(string manufacturer_name, string product_name, string category_name, int available_quantity, string composition, decimal current_price, string photo)
        {
            this.manufacturer_name.Text = manufacturer_name;
            razdelenie.Text = "|";
            this.product_name.Text = product_name;
            this.current_price.Text = current_price.ToString("F2") + " ₽";
            this.category_name.Text = "Категория: " + category_name;

            if (available_quantity > 5)
            {
                this.quantity.Text = "Количество: много";
            }
            else
            {
                this.quantity.Text = "Количество: мало";
            }

            this.composition.Text = "Состав: " + composition;

            string imgPath = Path.Combine(Application.StartupPath, photo);
            if (File.Exists(imgPath))
            {
                pictureBox1.Image = Image.FromFile(imgPath);
            }
            else
            {
                string defaultImg = Path.Combine(Application.StartupPath, "picture.png");
                if (File.Exists(defaultImg))
                    pictureBox1.Image = Image.FromFile(defaultImg);
                else
                    pictureBox1.Image = null;
            }

            if (available_quantity <= 3)
                this.BackColor = ColorTranslator.FromHtml("#FF8080");
            else
                this.BackColor = ColorTranslator.FromHtml("#D2F6E7");
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}