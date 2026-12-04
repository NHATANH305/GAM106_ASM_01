# Game API + Web Next.js (ASM 1 + Lab 5 + Lab 6)

## Chạy Back-End trong Visual Studio 2022

1. Mở `GameApiSolution.sln` (hoặc mở thư mục `GameApi`), chọn profile `http`, nhấn F5.
2. Swagger: http://localhost:5080/swagger.
3. Database `game_asm1_demo` được tạo tự động từ migration `InitialCreate` lúc khởi động.
   Có thể tạo tay: `dotnet ef database update --project GameApi`.

Cấu hình trong `GameApi/appsettings.json`:
- `ConnectionStrings:Default` = `server=localhost;port=3306;database=game_asm1_demo;user=root;password=123456`
- `Jwt:Key` = khóa ký token (≥ 32 ký tự).

Kiểm tra API: với BE đang chạy, `python tests/smoke_api.py` (23 ca; cần Python 3).

## Chạy Front-End

```cmd
cd fegame
npm.cmd install
npm.cmd run dev
```

Web: http://localhost:3000. Địa chỉ BE nằm ở `fegame/.env.local`
(`NEXT_PUBLIC_API_URL=http://localhost:5080`). Sửa xong phải tắt và chạy lại `npm run dev`.

Kiểm tra: `npm.cmd run lint` (0 lỗi) và `npm.cmd run build`.

## Cấu trúc

- `GameApi/Models` — `Account`, `Character`
- `GameApi/Data` — `AppDbContext`
- `GameApi/DTOs` — dữ liệu vào/ra, không trả `PasswordHash`
- `GameApi/Services` — `AuthService`, `CharacterService`
- `GameApi/Controllers` — `AuthController`, `CharactersController`
- `GameApi/Migrations` — do EF Core sinh
- `fegame/app` — 4 trang `/`, `/dang-nhap`, `/tai-khoan`, `/nguon-anh`
- `fegame/lib/api.js` — nơi duy nhất gọi API và lưu token

## Lưu ý khi nộp

Xóa `GameApi/bin`, `GameApi/obj`, `fegame/node_modules`, `fegame/.next` trước khi nén.
Chụp ảnh 12 ca TC01–TC12 (ASM 1), TC-A01–A07 và TC-B01–B13 (Lab 5+6) theo PDF.
Dữ liệu trong DB hiện tại là dữ liệu kiểm thử; có thể xóa để chạy lại từ đầu.
