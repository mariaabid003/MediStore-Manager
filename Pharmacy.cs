using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmacyManagement99
{
    public partial class Pharmacy : Form
    {
        public Pharmacy()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-G67OTI2\SQLEXPRESS;Initial Catalog=PharDB;User ID=sa;Password=****;Trusted_Connection=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cnn = new SqlCommand("Insert into pharmacy values(@pharmacyid,@name,@address,@phone)", con);

            cnn.Parameters.AddWithValue("@PharmacyID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@Name", textBox2.Text);
            cnn.Parameters.AddWithValue("@Address", textBox3.Text);
            cnn.Parameters.AddWithValue("@Phone", textBox4.Text);

            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Saved Successfully");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-G67OTI2\SQLEXPRESS;Initial Catalog=PharDB;User ID=sa;Password=****;Trusted_Connection=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cnn = new SqlCommand("select * from pharmacy", con);

            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);

            dataGridView1.DataSource = table;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-G67OTI2\SQLEXPRESS;Initial Catalog=PharDB;User ID=sa;Password=****;Trusted_Connection=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cnn = new SqlCommand("update pharmacy set name=@name,address=@address,phone=@phone where pharmacyid=@pharmacyid", con);

            cnn.Parameters.AddWithValue("@PharmacyID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@Name", textBox2.Text);
            cnn.Parameters.AddWithValue("@Address", textBox3.Text);
            cnn.Parameters.AddWithValue("@Phone", textBox4.Text);

            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Updated Successfully");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-G67OTI2\SQLEXPRESS;Initial Catalog=PharDB;User ID=sa;Password=****;Trusted_Connection=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cnn = new SqlCommand("delete pharmacy where pharmacyid=@pharmacyid", con);
            cnn.Parameters.AddWithValue("@PharmacyID", int.Parse(textBox1.Text));

            cnn.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Deleted Succssfully");
        }

        private void Pharmacy_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-G67OTI2\SQLEXPRESS;Initial Catalog=PharDB;User ID=sa;Password=****;Trusted_Connection=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cnn = new SqlCommand("select * from pharmacy", con);

            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);

            dataGridView1.DataSource = table;
        }
    }
}
