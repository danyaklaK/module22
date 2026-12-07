using Obuvnaya;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Obuvnaya
{
    public partial class Form1 : Form
    {
        string connection = "Server=XBOOK_16\\SQLEXPRESS;Database=Modulee;Integrated Security=True;TrustServerCertificate=True";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            SqlConnection sqlConnection = new SqlConnection(connection);
            {
                sqlConnection.Open();

                string query = @"SELECT
                    products.product_id,
                    manufacturers.manufacturer_name,
                    products.product_name,
                    categories.category_name,
                    stock_items.available_quantity,
                    products.composition,
                    products.current_price,
                    products.image_file,
                    order_items.order_id
                FROM products
                JOIN manufacturers ON products.manufacturer_id = manufacturers.manufacturer_id
                JOIN subcategories ON products.subcategory_id = subcategories.subcategory_id
                JOIN categories ON subcategories.category_id = categories.category_id
                JOIN stock_items ON products.product_id = stock_items.product_id
                JOIN order_items ON products.product_id = order_items.product_id";

                SqlCommand sqlCommand = new SqlCommand(query, sqlConnection);
                SqlDataReader reader = sqlCommand.ExecuteReader();

                flowLayoutPanel1.Controls.Clear();

                string shownProducts = ",";

                while (reader.Read())
                {
                    int productId = Convert.ToInt32(reader["product_id"]);


                    if (shownProducts.Contains("," + productId + ","))
                    {
                        continue;
                    }
                    shownProducts += productId + ",";

                    UserControl1 card = new UserControl1();

                    decimal price = Convert.ToDecimal(reader["current_price"]);


                    if (reader["order_id"] == DBNull.Value)
                    {
                        price = price * 0.75m;
                    }

                    card.Card(
                        reader["manufacturer_name"].ToString(),
                        reader["product_name"].ToString(),
                        reader["category_name"].ToString(),
                        Convert.ToInt32(reader["available_quantity"]),
                        reader["composition"].ToString(),
                        price,
                        reader["image_file"].ToString()
                    );

                    flowLayoutPanel1.Controls.Add(card);
                }
                reader.Close();
            }
        }
    }
}
