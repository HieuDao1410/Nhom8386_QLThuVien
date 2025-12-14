using System;
using System.Collections.Generic;

namespace FormNhap
{
    public class ChiTietPNDTO
    {
        public string MaCTPN { get; set; }
        public string MaSach { get; set; }
        public decimal Gia { get; set; }
        public int SoLuong { get; set; }
    }

    public class PhieuNhapDTO
    {
        public string MaPN { get; set; }
        public string MaNCC { get; set; }
        public string MaNV { get; set; }
        public DateTime NgayNhap { get; set; }
        public string TinhTrang { get; set; }

        public List<ChiTietPNDTO> ChiTietNhap { get; set; }

        public PhieuNhapDTO()
        {
            this.ChiTietNhap = new List<ChiTietPNDTO>();
        }
    }
}