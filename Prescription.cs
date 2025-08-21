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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace PharmacyManagement99
{
    public partial class Prescription : Form
    {
        public Prescription()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker1.CustomFormat = "dd/MM/yyyy";
        }

        private void dateTimePicker1_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Back)
            {
                dateTimePicker1.CustomFormat = "";

            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-G67OTI2\SQLEXPRESS;Initial Catalog=PharDB;User ID=sa;Password=****;Trusted_Connection=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cnn = new SqlCommand("Insert into prescription values(@pid,@patientname,@doctorname,@drugname,@quantity,@date)", con);

            cnn.Parameters.AddWithValue("@PID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@PatientName", textBox2.Text);

            cnn.Parameters.AddWithValue("@DoctorName", textBox3.Text);
            cnn.Parameters.AddWithValue("@DrugName", textBox4.Text);
            cnn.Parameters.AddWithValue("@Quantity", int.Parse(textBox5.Text));
            cnn.Parameters.AddWithValue("@Date", dateTimePicker1.Value);


            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Saved Successfully");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-G67OTI2\SQLEXPRESS;Initial Catalog=PharDB;User ID=sa;Password=****;Trusted_Connection=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cnn = new SqlCommand("select * from prescription", con);

            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);

            dataGridView1.DataSource = table;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-G67OTI2\SQLEXPRESS;Initial Catalog=PharDB;User ID=sa;Password=****;Trusted_Connection=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cnn = new SqlCommand("update prescription set paientname=@patientname,doctorname=@doctorname,drugname=@drugname,quantity=@quantity,date=@date where pid=@pid", con);

            cnn.Parameters.AddWithValue("@PID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@PatientName", textBox2.Text);

            cnn.Parameters.AddWithValue("@DoctorName", textBox3.Text);
            cnn.Parameters.AddWithValue("@DrugName", textBox4.Text);
            cnn.Parameters.AddWithValue("@Quantity", int.Parse(textBox5.Text));
            cnn.Parameters.AddWithValue("@Date", dateTimePicker1.Value);


            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Updated Successfully");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-G67OTI2\SQLEXPRESS;Initial Catalog=PharDB;User ID=sa;Password=****;Trusted_Connection=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cnn = new SqlCommand("delete prescription where pid=@pid", con);

            cnn.Parameters.AddWithValue("@PID", int.Parse(textBox1.Text));

            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Deleted Successfully");
        }

        private void Prescription_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-G67OTI2\SQLEXPRESS;Initial Catalog=PharDB;User ID=sa;Password=****;Trusted_Connection=True;TrustServerCertificate=True");
            con.Open();
            SqlCommand cnn = new SqlCommand("select * from prescription", con);

            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);

            dataGridView1.DataSource = table;
        }
    }
}
