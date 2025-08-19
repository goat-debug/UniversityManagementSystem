# 🎓 سامانه مدیریت دانشگاه - UniversityManagementSystem

این پروژه یک سیستم جامع برای مدیریت اطلاعات دانشگاهی است که با استفاده از تکنولوژی‌های مدرن .NET طراحی و پیاده‌سازی شده است. در این پروژه تلاش شده معماری چندلایه به‌صورت اصولی رعایت شود تا به‌عنوان یک نمونه‌کار حرفه‌ای برای آموزش و توسعه واقعی مورد استفاده قرار گیرد.

---

## 🧱 تکنولوژی‌ها و ابزارهای استفاده شده

- ✅ زبان برنامه‌نویسی C#
- ✅ فریم‌ورک ASP.NET Core MVC(.NET 9)
- ✅ ORM: Entity Framework Core
- ✅ پایگاه‌داده: SQL Server
- ✅ معماری: Onion Architecture
- ✅ الگوها: Repository Pattern و Dependency Injection
- ✅ ابزار رابط کاربری: **Razor Pages**
- ✅ محیط توسعه: **Visual Studio 2022+**

---

## 🎯 ویژگی‌های پروژه

- مدیریت دانشجویان، اساتید، دروس و ثبت‌نام‌ها
- رعایت اصل جداسازی مسئولیت‌ها (Separation of Concerns)
- استفاده از DTO و ViewModel برای انتقال داده
- استفاده از AutoMapper برای تبدیل مدل‌ها
- پیاده‌سازی دقیق لایه‌های:
  - Domain (Entities, Business Logic, Interfaces)
  - Application (Services, DTOs, Interfaces)
  - Infrastructure (EF Core, DbContext, Repositories)
  - Web (Controllers, Views, Program.cs)

---

## 📁 ساختار پوشه‌ها

UniversityManagementSystem/
│
├── UMS.Domain/ ← موجودیت‌ها، منطق دامنه، اینترفیس‌های ریپازیتوری
├── UMS.Application/ ← DTO، سرویس‌های کاربردی، اینترفیس‌های سرویس
├── UMS.Infrastructure/ ← EF Core، DbContext، پیاده‌سازی ریپازیتوری
├── UMS.Web/ ← UI، Razor View، Controller، DI، Program.cs
└── UniversityManagementSystem.sln

---

## 💡 توسعه‌دهنده

[محمدحسین امینی]
[@goat-debug]

---