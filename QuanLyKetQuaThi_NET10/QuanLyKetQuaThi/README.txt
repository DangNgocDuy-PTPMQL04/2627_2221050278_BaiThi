QUAN LY KET QUA THI - ASP.NET CORE MVC (.NET 10)

1. Mo PowerShell tai thu muc giai nen:
   cd duong-dan\QuanLyKetQuaThi

2. Cai EF tool neu may chua co:
   dotnet tool install --global dotnet-ef
   Neu da cai: dotnet tool update --global dotnet-ef

3. Tai package va build:
   dotnet restore
   dotnet build

4. Tao database:
   dotnet ef migrations add InitialCreate
   dotnet ef database update

5. Chay:
   dotnet run

6. Mo dia chi HTTPS hien trong terminal.

CAU HINH:
- appsettings.json > ConnectionStrings:DefaultConnection: sua chuoi ket noi SQL Server neu khong dung LocalDB.
- appsettings.json > Grading:
  TheoryWeight = trong so ly thuyet
  PracticeWeight = trong so thuc hanh
  PassScore = diem tong toi thieu de dat
  Mac dinh hien tai la 50/50 va 5.0, chi la gia tri tam de chay thu.

IMPORT EXCEL:
- Vao Import Excel > Tai file mau.
- Cot: Ma sinh vien, Ho va ten, Lop, Ngay thi, Diem ly thuyet, Diem thuc hanh.
- Ngay thi nen nhap theo dinh dang ngay Excel dd/MM/yyyy.
- Diem nam trong khoang 0 den 10.

CHUC NANG:
- Tong quan, danh sach, tim kiem, loc dat/chua dat.
- Them/sua/xoa/xem chi tiet ket qua.
- Tu dong tinh diem tong va ket qua.
- Import Excel va xuat Excel.
