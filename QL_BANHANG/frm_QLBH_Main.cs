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

namespace QL_BANHANG
{
    public partial class frm_QLBH_Main : Form
    {
        //khai bao bien toan cuc
        SqlConnection cnn;//ket noi CSDL
        SqlCommand cmd; //thuc thi cau lenh truy van
        SqlDataAdapter myAdater; //chuyen du lieu ve DataTable
        DataSet dset; //luu tru tam thoi du lieu
        public frm_QLBH_Main()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {


        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cnn = new SqlConnection(); //khoi tao doi tuong ket noi
            cnn.ConnectionString = "Data Source=LAPTOP-8GA3B18K\\SQLEXPRESS;Initial Catalog=QUANLYBANHANG;User ID=sa; Password=123456;";
            //nap du lieu len dataGridView
            String sql = "select * From tbmathang";
            Loaddulieu(sql);
        }
        private void Loaddulieu(String sql)
        {
            dset = new DataSet(); //khoi tao doi tuong dataset
            //khoi tao doi tuong SqlDataAdapter va cung cap cau lenh sql va ket noi
            myAdater = new SqlDataAdapter(sql, cnn);
            //dung phuong thuc fill cua datatadapter de nap du lieu vao dataset
            myAdater.Fill(dset);
            //dua du lieu vao dataGridView
            this.dataGridView1.DataSource = dset.Tables[0];
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void bindingSource1_CurrentChanged(object sender, EventArgs e)
        {

        }
    }
}
