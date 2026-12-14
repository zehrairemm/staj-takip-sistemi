using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Http; 

namespace stajtakipsistemi.Controllers
{
    public class AccountController : Controller
    {
        // Bağlantı cümlesi yapılandırmadan okunur (bkz. README > Kurulum)
        private readonly string connectionString;

        public AccountController(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection ayarlanmamış.");
        }

        // KAYIT OLMA SAYFASI 
        public IActionResult Register()
        {
            return View();
        }

        // KAYIT OLMA (Veritabanı)
        [HttpPost]
        public IActionResult Register(string Ad, string Soyad, string Email, string Sifre)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Users (Ad, Soyad, Email, Sifre) VALUES (@Ad, @Soyad, @Email, @Sifre)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Ad", Ad);
                cmd.Parameters.AddWithValue("@Soyad", Soyad);
                cmd.Parameters.AddWithValue("@Email", Email);
                cmd.Parameters.AddWithValue("@Sifre", Sifre);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Login");
        }

        
        public IActionResult Login()
        {
            return View();
        }

        // GİRİŞ YAPMA 
        [HttpPost]
        public IActionResult Login(string Email, string Sifre)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Users WHERE Email = @Email AND Sifre = @Sifre";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", Email);
                cmd.Parameters.AddWithValue("@Sifre", Sifre);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    // Kullanıcı mailini oturuma kaydetmek için
                    
                    HttpContext.Session.SetString("UserEmail", Email);
                    
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ViewBag.Error = "E-posta veya şifre hatalı!";
                    return View();
                }
            }
        }

        // ÇIKIŞ YAPMA
        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // Tüm oturum bilgilerini siler
            return RedirectToAction("Login");
        }
    }
}