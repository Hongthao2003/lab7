using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ThucHanh4
{
    public partial class Form1 : Form
    {
        // Chuỗi kết nối
        string strCon = @"Data Source=(LocalDB)\MSSQLLocalDB;
            AttachDbFilename=""D:\Thuc hanh Csharp - VUA\lab_thuc_hanh-vnua\Lab7\Thuchanh1\QuanLyBanSach.mdf"";
            Integrated Security=True";

        // Đối tượng kết nối và bộ điều hợp
        SqlConnection sqlCon = null;
        SqlDataAdapter adapter = null;
        DataSet ds = null;

        public Form1()
        {
            InitializeComponent();
        }

        // Hàm mở kết nối
        private void MoKetNoi()
        {
            if (sqlCon == null)
                sqlCon = new SqlConnection(strCon);

            if (sqlCon.State == ConnectionState.Closed)
                sqlCon.Open();
        }

        // Hàm đóng kết nối
        private void DongKetNoi()
        {
            if (sqlCon != null && sqlCon.State == ConnectionState.Open)
                sqlCon.Close();
        }

        // Hàm hiển thị dữ liệu lên DataGridView
        private void HienThiDuLieu()
        {
            MoKetNoi();
            string query = "SELECT * FROM NhaXuatBan";  // Đúng tên bảng trong CSDL của bạn
            adapter = new SqlDataAdapter(query, sqlCon);
            SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
            ds = new DataSet();
            adapter.Fill(ds, "tblNhaXuatBan");
            dgvDanhSach.DataSource = ds.Tables["tblNhaXuatBan"];
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            HienThiDuLieu();
        }

        int vt = -1;

        private void dgvDanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            vt = e.RowIndex;
        }

        private void btnXoaDuLieu_Click(object sender, EventArgs e)
        {
            if (vt == -1)
            {
                MessageBox.Show("Bạn chưa chọn dữ liệu để xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có thực sự muốn xóa hay không?",
                "Cảnh báo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                XoaDuLieu();
                HienThiDuLieu();
            }
        }

        // Hàm xóa dữ liệu
        private void XoaDuLieu()
        {
            DataRow row = ds.Tables["tblNhaXuatBan"].Rows[vt];
            row.Delete();
            int kq = adapter.Update(ds.Tables["tblNhaXuatBan"]);
            if (kq > 0)
            {
                MessageBox.Show("Xóa dữ liệu thành công!");
            }
            else
            {
                MessageBox.Show("Xóa dữ liệu không thành công!");
            }
        }
    }
}
