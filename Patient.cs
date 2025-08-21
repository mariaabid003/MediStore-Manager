using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace PharmacyManagement99
{
    public partial class Patient : Form
    {
        public Patient()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-G67OTI2\SQLEXPRESS;Initial Catalog=PharDB;User ID=sa;Password=****;Trusted_Connection=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cnn = new SqlCommand("select * from patient", con);

            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);

            dataGridView1.DataSource = table;

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-G67OTI2\SQLEXPRESS;Initial Catalog=PharDB;User ID=sa;Password=****;Trusted_Connection=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cnn = new SqlCommand("Insert into patient values(@patientid,@patientname,@gender,@phone,@address)", con);

            cnn.Parameters.AddWithValue("@PatientID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@PatientName", textBox2.Text);

            cnn.Parameters.AddWithValue("@Gender", comboBox1.GetItemText(comboBox1.SelectedItem));
            cnn.Parameters.AddWithValue("@Phone", textBox3.Text);
            cnn.Parameters.AddWithValue("@Address", textBox4.Text);

            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Saved Successfully");

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-G67OTI2\SQLEXPRESS;Initial Catalog=PharDB;User ID=sa;Password=****;Trusted_Connection=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cnn = new SqlCommand("update patient set patientname=@patientname,gender=@gender,phone=@phone,address=@address where patientid=@patientid", con);

            cnn.Parameters.AddWithValue("@PatientID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@PatientName", textBox2.Text);

            cnn.Parameters.AddWithValue("@Gender", comboBox1.GetItemText(comboBox1.SelectedItem));
            cnn.Parameters.AddWithValue("@Phone", textBox3.Text);
            cnn.Parameters.AddWithValue("@Address", textBox4.Text);

            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Updated Successfully");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-G67OTI2\SQLEXPRESS;Initial Catalog=PharDB;User ID=sa;Password=****;Trusted_Connection=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cnn = new SqlCommand("delete patient where patientid=@patientid", con);

            cnn.Parameters.AddWithValue("PatientID", int.Parse(textBox1.Text));

            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Deleted Successfully");

        }

        private void Patient_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-G67OTI2\SQLEXPRESS;Initial Catalog=PharDB;User ID=sa;Password=****;Trusted_Connection=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cnn = new SqlCommand("select * from patient", con);

            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);

            dataGridView1.DataSource = table;

        }
    }
}
