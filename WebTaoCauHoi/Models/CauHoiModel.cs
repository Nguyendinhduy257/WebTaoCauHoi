using System.Collections.Generic;
namespace WebTaoCauHoi.Models
{
    public class CauHoiModel
    {
    }
    //1. khuôn cho một đáp án
    public class DapAn
    {
        public string NoiDung { get; set; } = string.Empty; // Nội dung của đáp án
        public bool LaDapAnDung { get; set; } // Xác định đáp án đúng = 1, đáp án sai = 0
    }
    //2. khuôn cho một câu hỏi hoàn chỉnh
    public class CauHoi
    {
        public int Id { get; set; } //đánh số thứ tự câu hỏi
        public string NoiDungCauHoi { get; set; } = string.Empty; // Nội dung câu hỏi
        public List<DapAn> CacDapAn { get; set; } = new List<DapAn>(); // Danh sách các đáp án
        public string MucDo { get; set; } = string.Empty; //Giá trị sẽ là : "De", "TrungBinh","Kho"
    }
}
