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
    public partial class Doctor : Form
    {
        public Doctor()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-G67OTI2\SQLEXPRESS;Initial Catalog=PharDB;User ID=sa;Password=****;Trusted_Connection=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cnn = new SqlCommand("Insert into doctor values(@doctorid,@doctorname,@skill,@phone)", con);

            cnn.Parameters.AddWithValue("@DoctorID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@DoctorName", textBox2.Text);
            cnn.Parameters.AddWithValue("@Skill", textBox3.Text);
            cnn.Parameters.AddWithValue("@Phone", textBox4.Text);

            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Saved Successfully");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-G67OTI2\SQLEXPRESS;Initial Catalog=PharDB;User ID=sa;Password=****;Trusted_Connection=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cnn = new SqlCommand("select * from doctor", con);

            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);

            dataGridView1.DataSource = table;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-G67OTI2\SQLEXPRESS;Initial Catalog=PharDB;User ID=sa;Password=****;Trusted_Connection=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cnn = new SqlCommand("update doctor set doctorname=@doctorname,skill=@skill,phone=@phone where doctorid=@doctorid", con);

            cnn.Parameters.AddWithValue("@DoctorID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@DoctorName", textBox2.Text);
            cnn.Parameters.AddWithValue("@Skill", textBox3.Text);
            cnn.Parameters.AddWithValue("@Phone", textBox4.Text);

            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Updated Successfully");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-G67OTI2\SQLEXPRESS;Initial Catalog=PharDB;User ID=sa;Password=****;Trusted_Connection=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cnn = new SqlCommand("delete doctor where doctorid=@doctorid", con);

            cnn.Parameters.AddWithValue("@DoctorID", int.Parse(textBox1.Text));
           

            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Deleted Successfully");
        }

        private void Doctor_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-G67OTI2\SQLEXPRESS;Initial Catalog=PharDB;User ID=sa;Password=****;Trusted_Connection=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cnn = new SqlCommand("select * from doctor", con);

            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);

            dataGridView1.DataSource = table;
        }
    }
}
