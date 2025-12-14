using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace test_DB
{
    public class DocGia
    {
        string _MaDocGia;

        public string MaDocGia
        {
            get { return _MaDocGia; }
            set { _MaDocGia = value; }
        }
        string _TenDocGia;

        public string TenDocGia
        {
            get { return _TenDocGia; }
            set { _TenDocGia = value; }
        }
        string _GioiTinh;

        public string GioiTinh
        {
            get { return _GioiTinh; }
            set { _GioiTinh = value; }
        }
        string _DiaChi;

        public string DiaChi
        {
            get { return _DiaChi; }
            set { _DiaChi = value; }
        }
        string _MaTheThuVien;

        public string MaTheThuVien
        {
            get { return _MaTheThuVien; }
            set { _MaTheThuVien = value; }
        }
        public DocGia() { }
    }
}
