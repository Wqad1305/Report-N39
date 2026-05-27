using System.Linq;
using System.Net.NetworkInformation;
using System.Windows;
using Ngày1.Models;

namespace Ngày1
{
    public partial class MainWindow : Window
    {
        KaraokeEntities db = new KaraokeEntities();

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            dgPhong.ItemsSource = db.PHONGs.ToList();
        }

        private void btnThem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                PHONG p = new PHONG();

                p.MaPhong = txtmaphong.Text;
                p.TenPhong = txttenphong.Text;
                p.SucChua = int.Parse(txtsucchua.Text);
                p.GiaPhong = double.Parse(txtgiaphong.Text);

                if (rdoQuat.IsChecked == true)
                {
                    p.KieuPhong = "Phòng quạt";
                }

                if (rdoMayLanh.IsChecked == true)
                {
                    p.KieuPhong = "Phòng máy lạnh";
                }

                p.MaNhom = txttangnha.SelectedIndex + 1;

                db.PHONGs.Add(p);
                db.SaveChanges();

                LoadData();

                MessageBox.Show("Thêm thành công");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}