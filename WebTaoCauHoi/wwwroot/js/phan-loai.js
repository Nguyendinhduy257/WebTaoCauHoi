document.addEventListener("DOMContentLoaded", function () {
    // ============================================
    // PHẦN 1: XỬ LÝ KÉO THẢ (DRAG & DROP)
    // ============================================

    // 1. Lấy tất cả các thẻ có thể kéo và vùng thả
    const draggables = document.querySelectorAll('.question-card');
    const dropZones = document.querySelectorAll('.drop-zone, .source-zone');

    // 2. GẮN SỰ KIỆN CHO CÁC CÂU HỎI (VẬT THỂ KÉO)
    draggables.forEach(card => {
        // Khi bắt đầu kéo
        card.addEventListener('dragstart', () => {
            card.classList.add('dragging'); // Thêm class để làm mờ
        });

        // Khi thả tay ra (kết thúc hành động kéo dù thả ở đâu)
        card.addEventListener('dragend', () => {
            card.classList.remove('dragging'); // Xóa class làm mờ
        });
    });

    // 3. GẮN SỰ KIỆN CHO CÁC VÙNG THẢ (HỘP ĐỰNG)
    dropZones.forEach(zone => {
        // Khi có vật thể kéo đi ngang qua vùng này
        zone.addEventListener('dragover', (e) => {
            e.preventDefault(); // BẮT BUỘC: Cho phép thả
            zone.classList.add('drag-over'); // Highlight vùng thả
        });

        // Khi vật thể rời khỏi vùng này mà chưa thả
        zone.addEventListener('dragleave', () => {
            zone.classList.remove('drag-over'); // Tắt highlight
        });

        // KHI THẢ THẺ XUỐNG VÙNG NÀY
        zone.addEventListener('drop', (e) => {
            e.preventDefault();
            zone.classList.remove('drag-over'); // Tắt highlight

            // Tìm thẻ đang được kéo
            const draggable = document.querySelector('.dragging');

            // Chuyển vị trí thẻ
            if (draggable) {
                zone.appendChild(draggable);
            }
        });
    });
});

// ============================================
// PHẦN 2: HÀM LƯU KẾT QUẢ (GỌI TỪ NÚT BẤM HTML)
// ============================================
function LuuKetQua() {

    // Hàm con lấy ID (Đã sửa lỗi Z hoa z thường)
    function getIdsFromZone(selector) {
        const cards = document.querySelectorAll(selector + ' .question-card');
        const ids = [];
        cards.forEach(card => {
            // ID dạng "q-123" -> Lấy số 123
            ids.push(parseInt(card.id.replace('q-', '')));
        });
        return ids;
    }

    // Thu thập dữ liệu
    const dataToSend = {
        IdsDe: getIdsFromZone('.zone-easy'),
        IdsTB: getIdsFromZone('.zone-medium'),
        IdsKho: getIdsFromZone('.zone-hard')
    };

    // Lấy URL API (Đảm bảo file HTML đã có thẻ input id="link-api-luu")
    const urlApiElement = document.getElementById('link-api-luu');

    // Kiểm tra an toàn: Nếu quên chưa gắn thẻ input vào HTML thì báo lỗi
    if (!urlApiElement) {
        alert("Lỗi: Không tìm thấy đường dẫn API (Thẻ #link-api-luu)");
        return;
    }

    const urlApi = urlApiElement.value;

    // Gửi về Server (Đã sửa để dùng biến urlApi)
    fetch(urlApi, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(dataToSend)
    })
        .then(response => {
            if (response.ok) {
                alert("✅ Đã lưu phân loại thành công!");
                //chuyển sang mục tạo đề thi
                window.location.href = '/GiangVien/CauHinhDeThi';
            }
            else alert("❌ Lỗi khi lưu dữ liệu!");
        })
        .catch(error => console.error('Lỗi:', error));
}