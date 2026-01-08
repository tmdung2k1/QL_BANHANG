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
            //khi form moi load len thi an cac nut sua va xoa
            btn_sua.Enabled = false;
            btn_xoa.Enabled = false;
            EnabledControl(false);// khong cho phep cac control hoat dong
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

        private void btn_them_Click(object sender, EventArgs e)
        {
            lbl_tieude.Text = "THÊM MẶT HÀNG";
            SetDefaultControl();
            EnabledControl(true); // Mở khóa để nhập

            btn_them.Enabled = false; // Đang thêm thì khóa nút thêm
            btn_sua.Enabled = false;
            btn_xoa.Enabled = false;
            btn_luu.Enabled = true;   // Cho phép lưu
            btn_boqua.Enabled = true; // Cho phép hủy
            txt_masp.Focus();

        }
        //dat trang thai mac dinh va xoa trang cac textbox
        private void SetDefaultControl()
        {
            //xoa trang cac control trong frame chi tiet
            txt_masp.Clear();
            txt_tensp.Clear();
            dtp_Ngaysx.Value = DateTime.Now; //gan ngay hien tai
            dtp_ngayhethan.Value = DateTime.Now;
            txt_dvt.Clear();
            txt_dongia.Text = "0";
            txt_ghichu.Clear();
        }
        //khoa va mo control de hoat dong hoac khong hoat dong
        private void EnabledControl(Boolean hien)
        {
            this.txt_masp.Enabled = hien;
            this.txt_tensp.Enabled = hien;
            this.dtp_Ngaysx.Enabled = hien;
            this.dtp_ngayhethan.Enabled = hien;
            this.txt_dvt.Enabled = hien;
            this.txt_dongia.Enabled = hien;
            this.txt_ghichu.Enabled = hien;
            //an hien 2 nut luu huy
            this.btn_luu.Enabled = hien;
            this.btn_boqua.Enabled = hien;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //hien thi nut sua
            btn_sua.Enabled = true;
            btn_xoa.Enabled = true;
            btn_them.Enabled = false;
            btn_boqua.Enabled = true;
            //bat loi nguoi dung khi kich linh tinh len dataGridView
            try
            {
                txt_masp.Text = dataGridView1[0, e.RowIndex].Value.ToString();
                txt_tensp.Text = dataGridView1[1, e.RowIndex].Value.ToString();
                dtp_Ngaysx.Value = (DateTime)dataGridView1[2, e.RowIndex].Value;
                dtp_ngayhethan.Value = (DateTime)dataGridView1[3, e.RowIndex].Value;
                txt_dvt.Text = dataGridView1[4, e.RowIndex].Value.ToString();
                txt_dongia.Text = dataGridView1[5, e.RowIndex].Value.ToString();
                txt_ghichu.Text = dataGridView1[6, e.RowIndex].Value.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi: " + ex.Message);
            }
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            string sql = "";
            //1.kiem tra ket noi chua mo thi mo ket noi
            if (cnn.State != ConnectionState.Open)
                cnn.Open();
            if (txt_masp.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn mẫu tin để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;//dung lenh xoa khi gap loi
            }
            //neu nut xoa enabled thi thuc hien xoa
            if (btn_xoa.Enabled == true)
                sql = "Delete From tbmathang Where masp = N'" + txt_masp.Text + "'";
            DialogResult t = MessageBox.Show("Bạn có chắc chắn xóa mẫu tin này không?", "Xác Nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (t == DialogResult.Yes)
            {
                //thuc thi cau lenh xoa
                cmd = new SqlCommand(sql, cnn);
                cmd.ExecuteNonQuery();

                //cap nhat lai dataGridView
                sql = "Select * From tbmathang";
                Loaddulieu(sql);
                //dong ket noi
                cnn.Close();
                //khoa nut sua xoa, mo lai nut them
                btn_sua.Enabled = false;
                btn_xoa.Enabled = false;
                btn_them.Enabled = true;
                //hien cac nut phu hop voi chuc nang
                EnabledControl(false);//khoa text
                SetDefaultControl();//dat lai trang thai mac dinh
            }
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            EnabledControl(true);
            btn_them.Enabled = false;
            btn_xoa.Enabled = false;
            this.txt_masp.Enabled = false; //khong cho phep sua ma sp
        }

        private void btn_luu_Click(object sender, EventArgs e)
        {
            string sql = "";

            //1.kiem tra ket noi chua mo thi mo ket noi
            if (cnn.State != ConnectionState.Open) cnn.Open();

            //2. kiem tra du lieu nhap hop le
            Boolean ck = checkDataInput();
            if (ck == true)
            {
                // --- TRƯỜNG HỢP THÊM ---
                if (btn_them.Enabled == false && txt_masp.Enabled == true) // Logic: Đang thêm thì Masp được nhập
                {
                    //kiem tra ma sp da ton tai chua
                    sql = "Select count(*) From tbmathang where masp = '" + txt_masp.Text.Trim() + "'";
                    cmd = new SqlCommand(sql, cnn);
                    int val = (int)cmd.ExecuteScalar();
                    if (val > 0)
                    {
                        MessageBox.Show("Mã sản phẩm đã tồn tại, bạn phải nhập mã khác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        errChitiet.SetError(txt_masp, "Mã sản phẩm đã tồn tại");
                        txt_masp.Focus();
                        return;
                    }

                    //insert vao CSDL - Dùng yyyy-MM-dd để chuẩn định dạng ngày
                    sql = "INSERT INTO tbmathang(MaSP, TenSP, NgaySX, NgayHH, DonVi, DonGia, GhiChu) VALUES (";
                    sql += "N'" + txt_masp.Text.Trim() + "',";
                    sql += "N'" + txt_tensp.Text.Trim() + "',";
                    sql += "'" + dtp_Ngaysx.Value.ToString("yyyy-MM-dd") + "',";
                    sql += "'" + dtp_ngayhethan.Value.ToString("yyyy-MM-dd") + "',"; 
                    sql += "N'" + txt_dvt.Text.Trim() + "',";
                    sql += txt_dongia.Text.Trim() + ",";
                    sql += "N'" + txt_ghichu.Text.Trim() + "')";
                }

                
                // Nếu ô Mã SP bị khóa (Enabled = false) nghĩa là đang sửa
                else if (txt_masp.Enabled == false)
                {
                    sql = "UPDATE tbmathang SET ";
                    sql += "TenSP = N'" + txt_tensp.Text.Trim() + "',";
                    sql += "NgaySX = '" + dtp_Ngaysx.Value.ToString("yyyy-MM-dd") + "',";
                    sql += "NgayHH = '" + dtp_ngayhethan.Value.ToString("yyyy-MM-dd") + "',"; 
                    sql += "DonVi = N'" + txt_dvt.Text.Trim() + "',";
                    sql += "DonGia = " + txt_dongia.Text.Trim() + ",";
                    sql += "GhiChu = N'" + txt_ghichu.Text.Trim() + "'";

                    // QUAN TRỌNG: Thêm điều kiện WHERE
                    sql += " WHERE MaSP = N'" + txt_masp.Text.Trim() + "'";
                }

                // Kiểm tra sql có dữ liệu không trước khi chạy
                if (sql != "")
                {
                    cmd = new SqlCommand(sql, cnn);
                    cmd.ExecuteNonQuery();

                    //cap nhat lai dataGridView
                    sql = "Select * From tbmathang";
                    Loaddulieu(sql);

                    //dong ket noi
                    cnn.Close();

                    //khoa nut sua xoa, an luu/boqua, mo them
                    btn_sua.Enabled = false;
                    btn_xoa.Enabled = false;
                    btn_them.Enabled = true;
                    EnabledControl(false);
                    SetDefaultControl();
                    MessageBox.Show("Thực hiện thành công!", "Thông báo");
                }
            }
        }
        private Boolean checkDataInput()//ham kiem tra du lieu nhap hop le
        {
            Boolean check = true;
            //kiem tra ma san pham khong duoc de trong
            if (txt_masp.Text.Trim() == "")
            {
                errChitiet.SetError(txt_masp, "Bạn phải nhập mã sản phẩm");
                check = false;
                return check;
            }
            else
            {
                errChitiet.Clear();
            }
            //ten sp
            if (txt_tensp.Text.Trim() == "")
            {
                errChitiet.SetError(txt_tensp, "Bạn phải nhập tên sản phẩm");
                check = false;
                return check;
            }
            else
            {
                errChitiet.Clear();
            }
            //don gia phai la so
            decimal dongia;
            if (!decimal.TryParse(txt_dongia.Text.Trim(), out dongia))
            {
                errChitiet.SetError(txt_dongia, "Đơn giá phải là số hợp lệ");
                check = false;
                return check;
            }
            else
            {
                errChitiet.Clear();
            }
            return check;
        }

        private void btn_boqua_Click(object sender, EventArgs e)
        {
            // Hủy lỗi validate
            errChitiet.Clear();

            // Khóa các control nhập và tắt nút Lưu/Boqua
            EnabledControl(false);
            btn_luu.Enabled = false;
            btn_boqua.Enabled = false;

            // Nếu đang có hàng được chọn trên grid thì phục hồi giá trị của hàng đó vào các control chi tiết
            try
            {
                if (dataGridView1.CurrentCell != null)
                {
                    int row = dataGridView1.CurrentCell.RowIndex;
                    if (row >= 0 && row < dataGridView1.RowCount)
                    {
                        txt_masp.Text = dataGridView1[0, row].Value?.ToString() ?? "";
                        txt_tensp.Text = dataGridView1[1, row].Value?.ToString() ?? "";
                        dtp_Ngaysx.Value = dataGridView1[2, row].Value is DateTime ? (DateTime)dataGridView1[2, row].Value : DateTime.Now;
                        dtp_ngayhethan.Value = dataGridView1[3, row].Value is DateTime ? (DateTime)dataGridView1[3, row].Value : DateTime.Now;
                        txt_dvt.Text = dataGridView1[4, row].Value?.ToString() ?? "";
                        txt_dongia.Text = dataGridView1[5, row].Value?.ToString() ?? "0";
                        txt_ghichu.Text = dataGridView1[6, row].Value?.ToString() ?? "";

                        // Phục hồi trạng thái nút khi có bản ghi được chọn
                        btn_sua.Enabled = true;
                        btn_xoa.Enabled = true;
                        btn_them.Enabled = false;
                    }
                    else
                    {
                        // Không có hàng hợp lệ -> về trạng thái mặc định
                        SetDefaultControl();
                        btn_sua.Enabled = false;
                        btn_xoa.Enabled = false;
                        btn_them.Enabled = true;
                    }
                }
                else
                {
                    // Không có hàng được chọn -> về trạng thái mặc định
                    SetDefaultControl();
                    btn_sua.Enabled = false;
                    btn_xoa.Enabled = false;
                    btn_them.Enabled = true;
                }
            }
            catch (Exception)
            {
                // Nếu có lỗi khi khôi phục, về trạng thái mặc định
                SetDefaultControl();
                btn_sua.Enabled = false;
                btn_xoa.Enabled = false;
                btn_them.Enabled = true;
            }
        }
        private void btn_thoat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
