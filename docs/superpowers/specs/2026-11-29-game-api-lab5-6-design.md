# Design: Game API (ASM 1 + Lab 5) và Web Next.js (Lab 6)

## Intent

Dựng Back-End Game API và Front-End web theo 2 PDF hướng dẫn trong thư mục này.
Chạy được trên máy hiện tại: .NET 8, MySQL 8 (`root`/`123456`), Visual Studio 2022, Node 26.
Không có code mẫu trong PDF; tự viết theo từng bước.

## Goals

- BE: 6 API — register, login(JWT), GET/PUT/POST/DELETE characters.
- Bảo mật: hash mật khẩu bằng `PasswordHasher`; Id tài khoản lấy từ claim `NameIdentifier` trong token; không trả `PasswordHash`; sửa/xóa nhân vật người khác → 404.
- DB: 2 bảng `Accounts`, `Characters` do EF Core migration tạo; không viết SQL tay; không migration mới ở Lab 5.
- Swagger có nút Authorize (Bearer JWT).
- CORS: chỉ cho origin `http://localhost:3000`, `UseCors` trước `UseAuthentication`.
- FE: 4 trang `/`, `/dang-nhap`, `/tai-khoan`, `/nguon-anh`; mọi fetch nằm trong `lib/api.js`; bảng nhân vật 4 trạng thái; xóa có hỏi lại; 401 → logout.
- Chạy được: BE cổng 5080 (`dotnet run` / mở bằng VS), FE cổng 3000 (`npm run dev`).

## Non-goals

- Không phân quyền Admin/Player, refresh token, quên mật khẩu, gửi email.
- Không sửa nhân vật trên web (API PUT đã có từ ASM 1).
- Không TypeScript, Tailwind, thư viện UI; dùng JS + CSS thuần.
- Không đổi schema ở Lab 5.

## Constraints

- Pin .NET 8 qua `global.json` (máy có SDK 8 và 11; mặc định 11 sẽ lệch major gói).
- Cùng major 8 cho `Pomelo.EntityFrameworkCore.MySql` 8.0.3, `Microsoft.EntityFrameworkCore.Design` 8.0.31, `Microsoft.AspNetCore.Authentication.JwtBearer` 8.0.31; Swashbuckle 6.9.0.
- Cần cài global tool `dotnet-ef` phiên bản 8.x.
- `npm.ps1` bị chặn bởi ExecutionPolicy → dùng `npm.cmd`.
- Ảnh web: nguồn có giấy phép (Wikimedia/Unsplash/Pexels), có `alt`, ghi nguồn tại `/nguon-anh`. Không dùng ảnh game thương mại.

## Approaches

Chỉ một cách khớp tài liệu: project Web API mẫu + EF Core Code First + Next.js App Router.
- Không viết SQL tạo bảng tay: PDF yêu cầu migration; dùng `Database.Migrate()` lúc khởi động như bản demo.
- Không tách module dọc: PDF yêu cầu chia lớp ngang 5 thư mục.
- Không dùng AllowAnyOrigin: PDF yêu cầu origin cụ thể.

## Quyết định đã chốt

- Tên BE `GameApi`, database `game_asm1_demo`, cổng 5080.
- Chuỗi kết nối `Default`: `server=localhost;port=3306;database=game_asm1_demo;user=root;password=123456`.
- `Jwt:Key` ≥ 32 ký tự trong `appsettings.json`.
- FE tên `fegame`, đặt cạnh BE; `NEXT_PUBLIC_API_URL=http://localhost:5080`.
- Migration `InitialCreate` tạo DB lần đầu chạy BE.
- Kiểm chứng: build 0 lỗi + chạy luồng register → login → create → get → put → delete; lint/build FE.

## Còn lại cho người implement

- Tạo file/project, cài gói, viết code theo 5 lớp, migration, chạy BE/FE, sửa lỗi phát sinh.
- Không tự ý thêm tính năng ngoài PDF.
