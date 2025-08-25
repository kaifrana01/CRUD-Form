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

namespace CRUDForm2
{
    public partial class Form1 : Form
    {
        private string id;

        public Form1()
        {
            InitializeComponent();
            
        }

        //private void Form1_Load(object sender, EvetArgs e)
        //{
        //     int id = 12;
        //    string name = "John";
        //    float age = 25.5f;
        //    string email = "";
        //}

        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=DESKTOP-SM9HTTP;Initial Catalog=CRUDForm2;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "INSERT INTO tt (id, name, age, email) VALUES (@id, @name, @age, @email)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", int.Parse(textBox1.Text));
                    cmd.Parameters.AddWithValue("@name", textBox2.Text);
                    cmd.Parameters.AddWithValue("@age", int.Parse(textBox3.Text));   // Assuming textbox3 is Age
                    cmd.Parameters.AddWithValue("@email", textBox4.Text);            // Assuming textbox4 is Email

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Details inserted successfully!");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=DESKTOP-SM9HTTP;Initial Catalog=CRUDForm2;Integrated Security=True;TrustServerCertificate=True";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "UPDATE tt SET name = @name, age = @age, email = @email WHERE id = @id";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", int.Parse(textBox1.Text));
                    cmd.Parameters.AddWithValue("@name", textBox2.Text);
                    cmd.Parameters.AddWithValue("@age", int.Parse(textBox3.Text));   // Assuming textbox3 is Age
                    cmd.Parameters.AddWithValue("@email", textBox4.Text);            // Assuming textbox4 is Email

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Details updated successfully!");
                    }
                    else
                    {
                        MessageBox.Show("No record found with that ID.");
                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=DESKTOP-SM9HTTP;Initial Catalog=CRUDForm2;Integrated Security=True;TrustServerCertificate=True";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "DELETE FROM tt WHERE id = @id";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (!int.TryParse(textBox1.Text, out int id))
                    {
                        MessageBox.Show("Invalid ID. Please enter a number.");
                        return;
                    }

                    cmd.Parameters.AddWithValue("@id", id);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Details deleted successfully!");
                    }
                    else
                    {
                        MessageBox.Show("No record found with that ID.");
                    }
                }
            }
        }

    }
}
