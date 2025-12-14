using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiCaNhan_HQTCSDL
{
    public class ChiTietPMDTO
    {
        public string MaCTPM { get; set; }
        public string MaSach { get; set; }
        public DateTime? NgayTra { get; set; }
        public string GhiChu { get; set; }
    }

    public class PhieuMuonDTO
    {
        public string MaPM { get; set; }
        public string MaNV { get; set; }
        public string MaDG { get; set; }
        public DateTime NgayMuon { get; set; }
        public string TinhTrang { get; set; }

        public List<ChiTietPMDTO> ChiTietMuon { get; set; }
        public PhieuMuonDTO()
        {
            this.ChiTietMuon = new List<ChiTietPMDTO>();
        }
    }
}
