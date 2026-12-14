using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace stajtakipsistemi.Controllers
{
    public class StajController : Controller
    {
        // Bağlantı cümlesi koda yazılmaz; yapılandırmadan (user-secrets / ortam değişkeni) okunur.
        private readonly string connectionString;

        public StajController(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection ayarlanmamış.");
        }

        // Oturumdaki kullanıcının e-postası; giriş yapılmamışsa null.
        private string? AktifKullanici() => HttpContext.Session.GetString("UserEmail");

        [HttpPost]
        public IActionResult Ekle(int GunNo, string Baslik, string Aciklama)
        {
            string? userEmail = AktifKullanici();
            if (userEmail == null) return RedirectToAction("Login", "Account");

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO StajGunleri (GunNo, Baslik, Aciklama, UserEmail) VALUES (@GunNo, @Baslik, @Aciklama, @UserEmail)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@GunNo", GunNo);
                cmd.Parameters.AddWithValue("@Baslik", Baslik);
                cmd.Parameters.AddWithValue("@Aciklama", Aciklama);
                cmd.Parameters.AddWithValue("@UserEmail", userEmail);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index", "Home");
        }

        // Silme yalnızca POST ile yapılır (bir linke tıklamak ya da sayfa önizlemesi kayıt silemez)
        // ve kullanıcı yalnızca kendi kaydını silebilir.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Sil(int id)
        {
            string? userEmail = AktifKullanici();
            if (userEmail == null) return RedirectToAction("Login", "Account");

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM StajGunleri WHERE Id = @Id AND UserEmail = @UserEmail";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@UserEmail", userEmail);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Guncelle(int id)
        {
            string? userEmail = AktifKullanici();
            if (userEmail == null) return RedirectToAction("Login", "Account");

            dynamic? model = null;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM StajGunleri WHERE Id = @Id AND UserEmail = @UserEmail";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@UserEmail", userEmail);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    model = new {
                        Id = dr["Id"],
                        GunNo = dr["GunNo"],
                        Baslik = dr["Baslik"].ToString(),
                        Aciklama = dr["Aciklama"].ToString()
                    };
                }
            }

            // Kayıt yoksa ya da başka kullanıcıya aitse
            if (model == null) return NotFound();
            return View(model);
        }

        [HttpPost]
        public IActionResult Guncelle(int Id, int GunNo, string Baslik, string Aciklama)
        {
            string? userEmail = AktifKullanici();
            if (userEmail == null) return RedirectToAction("Login", "Account");

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE StajGunleri SET GunNo=@GunNo, Baslik=@Baslik, Aciklama=@Aciklama WHERE Id=@Id AND UserEmail=@UserEmail";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", Id);
                cmd.Parameters.AddWithValue("@GunNo", GunNo);
                cmd.Parameters.AddWithValue("@Baslik", Baslik);
                cmd.Parameters.AddWithValue("@Aciklama", Aciklama);
                cmd.Parameters.AddWithValue("@UserEmail", userEmail);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index", "Home");
        }
    }
}
