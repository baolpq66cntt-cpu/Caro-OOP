# GAME CỜ CARO 2 NGƯỜI CHƠI – C# WINDOWS FORMS

## 1. Giới thiệu đề tài

Đề tài: **Xây dựng chương trình chơi cờ Caro cho hai người chơi theo phương pháp lập trình hướng đối tượng.**

Đây là dự án xây dựng trò chơi cờ Caro dành cho hai người chơi trên cùng một máy tính. Chương trình được phát triển bằng ngôn ngữ C# và sử dụng Windows Forms để thiết kế giao diện đồ họa.

Người chơi lần lượt đánh các ký hiệu X và O trên bàn cờ. Khi có 5 quân cờ liên tiếp theo hàng ngang, hàng dọc hoặc đường chéo, người chơi tương ứng sẽ giành chiến thắng.

## 2. Mục tiêu dự án

- Vận dụng kiến thức lập trình hướng đối tượng trong C#.
- Xây dựng trò chơi Caro dành cho hai người chơi.
- Thiết kế giao diện trực quan bằng Windows Forms.
- Xử lý lượt chơi và kiểm tra điều kiện thắng, hòa.
- Rèn luyện kỹ năng phân tích, thiết kế và xây dựng ứng dụng.

## 3. Công nghệ sử dụng

- **Ngôn ngữ lập trình:** C#
- **Môi trường phát triển:** Visual Studio 2022
- **Giao diện:** Windows Forms
- **Mô hình lập trình:** Lập trình hướng đối tượng (OOP)
- **Kích thước bàn cờ:** 15 × 15

## 4. Cấu trúc chương trình

Dự án được tổ chức thành 5 lớp chính:

| Lớp | Chức năng |
|---|---|
| Player | Quản lý thông tin người chơi và ký hiệu quân cờ |
| Board | Quản lý bàn cờ, vị trí và trạng thái các ô |
| Game | Xử lý lượt chơi, kiểm tra thắng và hòa |
| Form1 | Thiết kế giao diện và tiếp nhận thao tác của người chơi |
| Program | Khởi chạy ứng dụng Windows Forms |

## 5. Chức năng chính

- Hiển thị bàn cờ Caro kích thước 15 × 15.
- Hai người chơi lần lượt sử dụng ký hiệu X và O.
- Không cho phép đánh vào ô đã có quân cờ.
- Kiểm tra chiến thắng khi có 5 quân liên tiếp theo hàng ngang, hàng dọc hoặc đường chéo.
- Thông báo kết quả khi có người chiến thắng.
- Thông báo hòa khi bàn cờ đã đầy.
- Hỗ trợ bắt đầu ván chơi mới bằng nút Chơi mới.

## 6. Hướng dẫn cài đặt và chạy chương trình

**Bước 1:** Cài đặt Visual Studio 2022 và thành phần phát triển Desktop development with .NET.

**Bước 2:** Tải mã nguồn từ GitHub bằng cách chọn Code → Download ZIP hoặc sử dụng Git để Clone repository.

**Bước 3:** Giải nén dự án (nếu tải ZIP).

**Bước 4:** Mở file `CaroOOP.csproj` bằng Visual Studio 2022.

**Bước 5:** Nhấn `F5` hoặc chọn Start để chạy chương trình.

## 7. Kiến thức lập trình hướng đối tượng được áp dụng

- **Tính đóng gói:** Dữ liệu bàn cờ được quản lý bên trong lớp Board thông qua mảng hai chiều và các phương thức xử lý.
- **Tính trừu tượng:** Mỗi lớp đảm nhiệm một nhóm chức năng riêng, giúp chương trình dễ quản lý.
- **Tổ chức lớp và đối tượng:** Sử dụng các lớp Player, Board và Game để mô hình hóa các thành phần của trò chơi.
- **Phân chia trách nhiệm:** Lớp Form1 phụ trách giao diện, lớp Game xử lý luật chơi, lớp Board quản lý trạng thái bàn cờ.

## 8. Hướng phát triển

- Bổ sung chức năng nhập tên người chơi.
- Thiết kế giao diện đẹp và thân thiện hơn.
- Bổ sung chức năng lưu lịch sử trận đấu.
- Phát triển chế độ chơi với máy tính.
- Bổ sung âm thanh và hiệu ứng khi đánh cờ.

## 9. Tác giả

- **Họ và tên:** Lê Phùng Quốc Bảo
- **Lớp:** 66-CNPM
- **Đề tài:** Xây dựng chương trình chơi cờ Caro cho hai người chơi theo phương pháp lập trình hướng đối tượng.

---

**Dự án phục vụ mục đích học tập môn học lập trình hướng đối tượng.**
