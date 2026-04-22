using Microsoft.AspNetCore.Mvc;
using WebTaoCauHoi.Models;
namespace WebTaoCauHoi.Controllers
{
    public class GiangVienController : Controller
    {
        //giả lập Database lưu tạm trong RAM (Tắt máy Server đang chạy là mất hết dữ liệu)
        public static List<CauHoi> _NganHangCauHoi = new List<CauHoi>();
        // Biến này để lưu tạm cái đề vừa mới sinh ra (để lát nữa xuất file còn biết lấy cái gì mà xuất)
        public static List<CauHoi> _DeThiVuaTao = new List<CauHoi>();
        //1. màn hình danh sách câu hỏi đã tạo
        public IActionResult Index()
        {
            return View(_NganHangCauHoi);
        }
        //2. Màn hình cho Giảng viên nhập liệu
        public IActionResult TaoDeThi()
        {
            return View();
        }
        //3. xử lý logic tách chuỗi nhập liệu từ form thành các đối tượng câu hỏi, đáp án
        [HttpPost]
        public IActionResult TaoDeThi(string dulieuTho)
        {
            if (string.IsNullOrWhiteSpace(dulieuTho))
            {
                ViewBag.ThongBaoLoi = "Vui lòng nhập dữ liệu đề thi!";
                return View();
            }
            //A. tách các câu hỏi bằng cách nhận diện 2 dấu xuống dòng liên tiếp
            var cacKhoi = dulieuTho.Split(new[] { "\r\n\r\n", "\n\n" }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var khoi in cacKhoi)
            {
                //B. tách từng dòng trong 1 khối để lấy câu hỏi và các đáp án
                var cacDong = khoi.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                //nếu chỉ có 1 dòng không có đáp án thì bỏ qua
                if (cacDong.Length < 2)
                    continue;
                var cauHoiMoi = new CauHoi()
                {
                    Id = _NganHangCauHoi.Count + 1,
                    NoiDungCauHoi = cacDong[0].Trim()
                };
                //C. Duyệt từ dòng 2 trở đi để lấy đáp án
                for (int i = 1; i < cacDong.Length; i++)
                {
                    string dongHienTai = cacDong[i].Trim();
                    bool laDapAnDung = false;
                    string noiDungDapAn = dongHienTai;
                    //kiem tra  ký tự đầu: 1. hay 0.
                    if (dongHienTai.StartsWith("1."))
                    {
                        laDapAnDung = true;
                        noiDungDapAn = dongHienTai.Substring(2).Trim(); //cắt ký tự "1."
                    }
                    else if (dongHienTai.StartsWith("0."))
                    {
                        laDapAnDung = false;
                        noiDungDapAn = dongHienTai.Substring(2).Trim(); //cắt ký tự "0."
                    }
                    else
                    {
                        //nếu không đúng định dạng thì bỏ qua dòng này
                        continue;
                    }
                    cauHoiMoi.CacDapAn.Add(new DapAn
                    {
                        NoiDung = noiDungDapAn,
                        LaDapAnDung = laDapAnDung
                    });
                }
                _NganHangCauHoi.Add(cauHoiMoi);
            }
            return RedirectToAction("Index");
        }
        //Giả lập phân loại câu hỏi
        public IActionResult PhanLoaiCauHoi()
        {
            // 1. Gọi dữ liệu từ "RAM" (Biến static DanhSachCauHoi)
            // Lưu ý: Nếu biến này đang rỗng, thì ta phải quay lại trang Nhập để thêm vài câu trước nhé!
            var duLieuThat = _NganHangCauHoi;

            // 2. Gửi sang View bằng Model (Cách chuẩn hơn ViewBag)
            return View(duLieuThat);
        }
        [HttpPost] // Chỉ nhận lệnh khi gửi qua form (POST)
        public IActionResult XoaNhieuCauHoi(List<int> ids)
        {
            if (ids != null && ids.Count > 0)
            {
                // Lệnh LINQ: Xóa tất cả câu hỏi nào có ID nằm trong danh sách 'ids' gửi lên
                _NganHangCauHoi.RemoveAll(x => ids.Contains(x.Id));
            }

            // Xóa xong thì load lại trang Index
            return RedirectToAction("Index");
        }
        //Sửa câu hỏi
        // 1. Mở form Sửa và điền dữ liệu cũ vào (QUAN TRỌNG: Code này giúp Textarea không bị rỗng)
        [HttpGet]
        public IActionResult SuaCauHoi(int id)
        {
            // Bước 1: Tìm câu hỏi trong kho dựa vào ID
            var cauHoiCanSua = _NganHangCauHoi.FirstOrDefault(x => x.Id == id);

            if (cauHoiCanSua == null)
            {
                return NotFound(); // Không thấy thì báo lỗi
            }

            // Bước 2: "Dịch ngược" (Reverse) từ Object -> Chuỗi văn bản thô
            // Lấy tên câu hỏi
            string vanBanHienThi = cauHoiCanSua.NoiDungCauHoi;

            // Duyệt qua từng đáp án để ghép thêm vào dưới
            foreach (var dapAn in cauHoiCanSua.CacDapAn)
            {
                // Nếu đúng thì thêm "1. ", sai thì thêm "0. "
                string tienTo = dapAn.LaDapAnDung ? "1." : "0.";

                // Cộng dồn vào chuỗi: Xuống dòng (\r\n) + Tiền tố + Nội dung
                vanBanHienThi += "\r\n" + tienTo + " " + dapAn.NoiDung;
            }

            // Bước 3: Đóng gói gửi sang View
            ViewBag.DuLieuHienTai = vanBanHienThi; // <--- Đây chính là cái sẽ hiện trong Textarea
            ViewBag.IdCanSua = id; // Gửi kèm ID để lát lưu đè vào đúng chỗ cũ

            // Mở lại file giao diện TaoDeThi (Tái sử dụng giao diện nhập)
            return View("TaoDeThi");
        }

        // 2. Lưu lại sau khi sửa (Code này bạn có thể đã có hoặc tôi gửi ở bước trước, lưu ý tên hàm là CapNhatCauHoi)
        [HttpPost]
        public IActionResult CapNhatCauHoi(int id, string dulieuTho)
        {
            var cauHoiCu = _NganHangCauHoi.FirstOrDefault(x => x.Id == id);
            if (cauHoiCu != null && !string.IsNullOrWhiteSpace(dulieuTho))
            {
                // Tách dòng như lúc tạo mới
                var cacDong = dulieuTho.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                if (cacDong.Length >= 2)
                {
                    cauHoiCu.NoiDungCauHoi = cacDong[0].Trim(); // Sửa tên câu hỏi
                    cauHoiCu.CacDapAn.Clear(); // Xóa đáp án cũ

                    // Nạp đáp án mới
                    for (int i = 1; i < cacDong.Length; i++)
                    {
                        string dong = cacDong[i].Trim();
                        bool laDung = dong.StartsWith("1.");
                        string noiDung = dong.Length > 2 ? dong.Substring(2).Trim() : dong;

                        cauHoiCu.CacDapAn.Add(new DapAn { NoiDung = noiDung, LaDapAnDung = laDung });
                    }
                }
            }
            return RedirectToAction("Index");
        }
        //phân loại Câu hỏi: Dễ / Trung Bình / Khó
        [HttpPost]
        public IActionResult LuuPhanLoai([FromBody] PhanLoaiRequest request)
        {
            //1. reset mức độ của tất cả câu hỏi về null để tránh lỗi cũ còn lưu
            foreach (var q in _NganHangCauHoi) { q.MucDo = string.Empty; }
            //2. cập nhật câu "Dễ"
            foreach (var id in request.IdsDe)
            {
                var q = _NganHangCauHoi.FirstOrDefault(x => x.Id == id);
                if (q != null)
                {
                    q.MucDo = "De";
                }
            }
            //3. cập nhật câu "Trung Bình"
            foreach (var id in request.IdsTB)
            {
                var q = _NganHangCauHoi.FirstOrDefault(x => x.Id == id);
                if (q != null)
                {
                    q.MucDo = "TrungBinh";
                }
            }
            //4. cập nhật câu "Khó"
            foreach (var id in request.IdsKho)
            {
                var q = _NganHangCauHoi.FirstOrDefault(x => x.Id == id);
                if (q != null)
                {
                    q.MucDo = "Kho";
                }
            }
            return Ok(new { message = "Đã lưu phân loại thành công!" });
        }
        //class để nhận dữ liệu JSON gửi lên
        public class PhanLoaiRequest
        {
            public List<int> IdsDe { get; set; } = new List<int>();
            public List<int> IdsTB { get; set; } = new List<int>();
            public List<int> IdsKho { get; set; } = new List<int>();
        }

        //================ Cấu hình đề thi =====================
        //Hiển thị Form cấu hình đề thi
        public IActionResult CauHinhDeThi()
        {
            ViewBag.SoDe = _NganHangCauHoi.Count(x => x.MucDo == "De");
            ViewBag.SoTB = _NganHangCauHoi.Count(x => x.MucDo == "TrungBinh");
            ViewBag.SoKho = _NganHangCauHoi.Count(x => x.MucDo == "Kho");
            return View();
        }
        //Xử lý sinh đề ngẫu nhiên (logic chính nằm ở đây)
        [HttpPost]
        public IActionResult SinhDeThi(int soDe, int soTB, int soKho)
        {
            var deThiCuoiCung = new List<CauHoi>();

            // --- KHAI BÁO HÀM CON: Logic lấy câu hỏi ---
            // (Viết 1 lần, dùng 3 lần -> Dễ sửa chữa)
            void LayCauHoi(string mucDo, int soLuongCanLay)
            {
                var ketQua = _NganHangCauHoi
                    .Where(x => x.MucDo == mucDo)    // 1. Lọc (Dễ / TB /Khó)
                    .OrderBy(x => Guid.NewGuid())    // 2. Trộn ngau nhiên
                    .Take(soLuongCanLay)             // 3. Lấy (kể cả có lấy quá số lượng câu phân loại -> lấy tất cả câu phân loại đó trong kho luôn)
                    .ToList();

                deThiCuoiCung.AddRange(ketQua);      // 4. Gộp vào đề chung
            }

            // --- THỰC THI ---
            LayCauHoi("De", soDe);
            LayCauHoi("TrungBinh", soTB);
            LayCauHoi("Kho", soKho);

            // Kiểm tra xem có lấy được câu nào không, nếu rỗng thì báo lỗi (Optional)
            if (deThiCuoiCung.Count == 0)
            {
                ViewBag.ThongBao = "Không đủ câu hỏi trong kho để tạo đề!";

                // ĐOẠN NÀY ĐỂ TÍNH LẠI SỐ LIỆU TRƯỚC KHI HIỆN LẠI TRANG 
                ViewBag.SoDe = _NganHangCauHoi.Count(x => x.MucDo == "De");
                ViewBag.SoTB = _NganHangCauHoi.Count(x => x.MucDo == "TrungBinh");
                ViewBag.SoKho = _NganHangCauHoi.Count(x => x.MucDo == "Kho");

                // Giữ lại số người dùng vừa nhập để họ đỡ phải nhập lại
                ViewBag.InputSoDe = soDe;
                ViewBag.InputSoTB = soTB;
                ViewBag.InputSoKho = soKho;

                return View("CauHinhDeThi");
            }
            _DeThiVuaTao = deThiCuoiCung; // Lưu lại đề vào RAM để lát xuất file
            // Gửi sang View kết quả
            return View("DeThiDaSinh", deThiCuoiCung);
        }




        // ================= KÍCH HOẠT THUẬT TOÁN DI TRUYỀN (GA) ĐỂ PHÂN LOẠI TỰ ĐỘNG =================

        // Cấu trúc 1 Cá thể (Một phương án phân loại toàn bộ ngân hàng câu hỏi)
        public class CaTheGA
        {
            public int[] BoGen { get; set; } // Mảng chứa các số = 0: Dễ, 1: TB, 2: Khó
            public double DiemFitness { get; set; }
        }

        [HttpPost]
        public IActionResult PhanLoaiBangDiTruyen([FromBody] List<int> idsCanPhanLoai)
        {
            //List<CauHoi> danhSachCanPhanLoai = new List<CauHoi>();
            //foreach (var q in _NganHangCauHoi)
            //{
            //    if (string.IsNullOrEmpty(q.MucDo))
            //    {
            //        danhSachCanPhanLoai.Add(q);
            //    }
            //}

            //int soLuongCauHoi = danhSachCanPhanLoai.Count;

            //if (soLuongCauHoi == 0)
            //{
            //    TempData["ThongBao"] = "Tất cả câu hỏi đã được phân loại!";
            //    return RedirectToAction("PhanLoaiCauHoi");
            //}
            // Lấy ra các đối tượng câu hỏi dựa trên danh sách ID gửi lên
            List<CauHoi> danhSachCanPhanLoai = _NganHangCauHoi
                .Where(x => idsCanPhanLoai.Contains(x.Id))
                .ToList();

            int soLuongCauHoi = danhSachCanPhanLoai.Count;

            if (soLuongCauHoi == 0) return Json(new List<object>());

            // Cấu hình thông số Tiến hóa
            int POPULATION_SIZE = 50;
            int MAX_GENERATIONS = 100; //lặp trong vòng 100 thế hệ (thường đến đây là các kết quả chung của các cá thể đã tốt rồi)
            double MUTATION_RATE = 0.05;
            Random rnd = new Random();

            // Tính toán trước độ phức tạp của từng câu hỏi (để làm mốc cho hàm Fitness)
            double[] doPhucTapThucTe = new double[soLuongCauHoi];
            for (int i = 0; i < soLuongCauHoi; i++)
            {
                // Độ phức tạp chuẩn của từng câu hỏi, được tính là đáp án chuẩn để 'CHẤM ĐIỂM' các kết quả của cá thể khác
                //Điểm chuẩn câu hỏi thứ [i] = (Số lượng từ của câu hỏi thứ [i]) + (Tổng số ký tự các đáp án của câu [i] * 0.2)


                // ví dụ: độ dài ký tự câu hỏi = "11"; độ dài ký tự tất cả đáp án = "25"
                // -> 11 + (25 * 0.2) = 16đ (câu hỏi 'KHÓ')
                // -> sau này dùng để so sánh xem cá thể [i] phân loại độ khó có chuẩn không?

                int tongKyTuDapAn = 0;
                foreach (var dapAn in danhSachCanPhanLoai[i].CacDapAn)
                {
                    tongKyTuDapAn = tongKyTuDapAn + dapAn.NoiDung.Length;
                }

                doPhucTapThucTe[i] = danhSachCanPhanLoai[i].NoiDungCauHoi.Split(' ').Length + (tongKyTuDapAn * 0.2);
            }

            // BƯỚC 1: Khởi tạo quần thể ban đầu (Tạo ra 50 cách phân loại ngẫu nhiên)
            List<CaTheGA> quanThe = new List<CaTheGA>();
            //tối đa POPULATION_SIZE là = 50 cá thể
            for (int i = 0; i < POPULATION_SIZE; i++)
            {
                var caThe = new CaTheGA { BoGen = new int[soLuongCauHoi] };
                for (int j = 0; j < soLuongCauHoi; j++)
                {
                    //mỗi  1 cá thể đoán bừa độ khó của câu 1,2,3,4,5...
                    // VD: cá thể [i] đoán bừa độ khó cho từng câu
                    // câu 1: đoán bừa là Dễ = 0;
                    // câu 2: đoán bừa là Trung bình = 1
                    // câu 3: đoán bừa là Khó = 2
                    caThe.BoGen[j] = rnd.Next(0, 3); // Random 0, 1 hoặc 2
                }
                quanThe.Add(caThe);
            }

            // VÒNG LẶP TIẾN HÓA, lặp đến khi đạt đến thế hệ thứ MAX_GENERATIONS = 100
            for (int theHe = 0; theHe < MAX_GENERATIONS; theHe++)
            {
                // BƯỚC 2: Đánh giá Fitness cho từng cá thể
                foreach (var caThe in quanThe)
                {   // nếu đáp án của cá thể [i] nằm thỏa mãn ĐK phân loại câu hỏi DỄ / Trung bình / Khó
                    // VD:
                    // - câu 1: cá thể [i] phân loại là Dễ = 0 ,
                    // + nếu thỏa mãn ĐK Fitness cho Dễ = 0 - 20đ --> Cộng điểm
                    // + nếu không thỏa mãn --> trừ điểm
                    caThe.DiemFitness = TinhFitness(caThe.BoGen, doPhucTapThucTe);

                }

                // Sắp xếp quần thể từ giỏi đến kém
                for (int m = 0; m < quanThe.Count - 1; m++)
                {
                    for (int n = m + 1; n < quanThe.Count; n++)
                    {
                        if (quanThe[n].DiemFitness > quanThe[m].DiemFitness)
                        {
                            CaTheGA tam = quanThe[m];
                            quanThe[m] = quanThe[n];
                            quanThe[n] = tam;
                        }
                    }
                }

                List<CaTheGA> theHeMoi = new List<CaTheGA>();

                // Giữ lại 2 cá thể xuất sắc nhất (Elitism) để không mất gen tốt
                theHeMoi.Add(quanThe[0]); //cá thể TOP 1
                theHeMoi.Add(quanThe[1]); //cá thể TOP 2

                // BƯỚC 3, 4, 5: Chọn lọc, Lai ghép và Đột biến
                while (theHeMoi.Count < POPULATION_SIZE)
                {
                    // Chọn ngẫu nhiên bố mẹ từ nửa trên quần thể (những cá thể tốt)
                    var bo = quanThe[rnd.Next(0, POPULATION_SIZE / 2)];
                    var me = quanThe[rnd.Next(0, POPULATION_SIZE / 2)];

                    // Lai ghép 1 điểm (Crossover)
                    var con = new CaTheGA { BoGen = new int[soLuongCauHoi] };
                    int diemCat = rnd.Next(0, soLuongCauHoi);
                    for (int i = 0; i < soLuongCauHoi; i++)
                    {
                        if (i < diemCat)
                        {
                            //kế thừa Gen của bố
                            con.BoGen[i] = bo.BoGen[i];
                        }
                        else
                        {
                            //kế thừa Gen của mẹ
                            con.BoGen[i] = me.BoGen[i];
                        }

                        // Đột biến (Mutation)
                        if (rnd.NextDouble() < MUTATION_RATE)
                        {
                            con.BoGen[i] = rnd.Next(0, 3);
                        }
                    }
                    theHeMoi.Add(con);
                }
                quanThe = theHeMoi;
            }

            // BƯỚC 6: Lấy cá thể tối ưu nhất sau 100 thế hệ
            foreach (var caThe in quanThe)
            {
                caThe.DiemFitness = TinhFitness(caThe.BoGen, doPhucTapThucTe);
            }
            // lấy cá thể TOP 1 ở vòng lặp thứ 100 cuối cùng
            CaTheGA theHeCuoi = quanThe[0];
            foreach (var caThe in quanThe)
            {
                if (caThe.DiemFitness > theHeCuoi.DiemFitness)
                {
                    theHeCuoi = caThe;
                }
            }

            // ÁP DỤNG M Mã GEN VÀO NGÂN HÀNG CÂU HỎI
            //áp dụng kết quả phân loại của cá thể cuối đó
            for (int i = 0; i < soLuongCauHoi; i++)
            {
                // Nếu có đáp án 0 = Dễ --> lưu kết quả phân loại vào biến "MucDo"
                // Nếu có đáp án 1 = Trung Bình --> lưu kết quả phân loại vào biến "MucDo"
                // còn lại = Khó --> lưu kết quả phân loại vào biến "MucDo"
                if (theHeCuoi.BoGen[i] == 0) danhSachCanPhanLoai[i].MucDo = "De";
                else if (theHeCuoi.BoGen[i] == 1) danhSachCanPhanLoai[i].MucDo = "TrungBinh";
                else danhSachCanPhanLoai[i].MucDo = "Kho";
            }

            TempData["ThongBao"] = $"Thuật toán Di truyền đã hoàn tất tiến hóa và phân loại {soLuongCauHoi} câu hỏi!";
            //return RedirectToAction("PhanLoaiCauHoi");
            // Sau khi đã gán MucDo cho danh sách:
            var ketQua = danhSachCanPhanLoai.Select(q => new {
                id = "q-" + q.Id, // Khớp với ID "q-123" trong HTML
                mucDo = q.MucDo
            }).ToList();

            return Json(ketQua); // Trả về danh sách để JS xử lý hiệu ứng
        }

        // HÀM TÍNH ĐIỂM FITNESS (Định hướng tìm kiếm)

        private double TinhFitness(int[] boGen, double[] doPhucTap)
        {
            //mỗi ký tự của câu hỏi [i] = +1 điểm
            //mỗi ký tự đáp án của câu hỏi [i] = +1 điểm

            double diem = 0;
            int demDe = 0, demTB = 0, demKho = 0;

            for (int i = 0; i < boGen.Length; i++)
            {
                if (boGen[i] == 0) demDe++;
                else if (boGen[i] == 1) demTB++;
                else demKho++;

                // Thưởng điểm nếu Gen xếp đúng logic
                if (boGen[i] == 0 && doPhucTap[i] <= 20) diem += 10;                                // <= 20 là Dễ
                else if (boGen[i] == 1 && doPhucTap[i] > 20 && doPhucTap[i] <= 32) diem += 10;      // 21 - 32 là Trung Bình
                else if (boGen[i] == 2 && doPhucTap[i] > 32) diem += 10;                            // > 32 là Khó
                else diem -= 10; // Phạt nặng nếu xếp lệch (VD: Câu 9 điểm mà đòi xếp vào Khó)
            }

            // HÀM PHẠT (Penalty): Ép ngân hàng đề phải cân bằng (Tỉ lệ mong muốn: 30% Dễ, 40% TB, 30% Khó)
            int tongCau = boGen.Length;
            double liTuongDe = tongCau * 0.3;
            double liTuongTB = tongCau * 0.4;
            double liTuongKho = tongCau * 0.3;

            diem -= Math.Abs(demDe - liTuongDe) * 2;
            diem -= Math.Abs(demTB - liTuongTB) * 2;
            diem -= Math.Abs(demKho - liTuongKho) * 2;

            return diem;
        }

    }
}
