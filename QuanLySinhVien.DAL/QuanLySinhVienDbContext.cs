using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.DAL;

public class QuanLySinhVienDbContext : DbContext
{
    public DbSet<SinhVien> SinhViens { get; set; } = null!;
    public DbSet<Khoa> Khoas { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Chuỗi kết nối tới SQL Server (instance mặc định ".")
        optionsBuilder.UseSqlServer(
            "Server=.;" +
            "Database=Lab05_QuanLySV;" +
            "Trusted_Connection=True;TrustServerCertificate=True;"
        );
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Khoa>(entity =>
        {
            entity.HasData(
                new Khoa { Id = 1, TenKhoa = "Công nghệ thông tin", NamThanhLap = 1995, TongSoGiangVien = 85 },
                new Khoa { Id = 2, TenKhoa = "Quản trị kinh doanh", NamThanhLap = 1998, TongSoGiangVien = 60 },
                new Khoa { Id = 3, TenKhoa = "Kỹ thuật Công trình", NamThanhLap = 2001, TongSoGiangVien = 45 },
                new Khoa { Id = 4, TenKhoa = "Ngôn ngữ Anh", NamThanhLap = 2005, TongSoGiangVien = 50 },
                new Khoa { Id = 5, TenKhoa = "Dược", NamThanhLap = 2012, TongSoGiangVien = 40 }
            );
        });

        modelBuilder.Entity<SinhVien>(entity =>
        {
            entity.HasOne(sv => sv.Khoa)
                .WithMany()
                .HasForeignKey(sv => sv.KhoaId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasData(
                new SinhVien
                {
                    Id = 1,
                    MaSV = "SV001",
                    HoTen = "Nguyễn Văn An",
                    NgaySinh = new DateTime(2003, 5, 12),
                    GioiTinh = "Nam",
                    KhoaId = 1,
                    DiemTB = 8.2
                },
                new SinhVien
                {
                    Id = 2,
                    MaSV = "SV002",
                    HoTen = "Trần Thị Bích",
                    NgaySinh = new DateTime(2003, 8, 20),
                    GioiTinh = "Nữ",
                    KhoaId = 2,
                    DiemTB = 7.5
                },
                new SinhVien
                {
                    Id = 3,
                    MaSV = "SV003",
                    HoTen = "Lê Văn Cường",
                    NgaySinh = new DateTime(2004, 1, 15),
                    GioiTinh = "Nam",
                    KhoaId = 3,
                    DiemTB = null
                }
            );
        });
    }
}
