using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace stajtakipsistemi.Controllers
{
    public class StajController : Controller
    {
        private string connectionString = "Server=127.0.0.1,1433;Database=StajTakipDB;User Id=sa;Password=Staj123!;TrustServerCertificate=True;Encrypt=False;";

        [HttpPost]
        public IActionResult Ekle(int GunNo, string Baslik, string Aciklama)
        {
            
            string userEmail = HttpContext.Session.GetString("UserEmail") ?? "Bilinmiyor";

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

        public IActionResult Sil(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM StajGunleri WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index", "Home");
        }
        
public IActionResult Guncelle(int id)
{
    dynamic model = null;
    using (SqlConnection conn = new SqlConnection(connectionString))
    {
        string query = "SELECT * FROM StajGunleri WHERE Id = @Id";
        SqlCommand cmd = new SqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@Id", id);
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
    return View(model); 
}


[HttpPost]
public IActionResult Guncelle(int Id, int GunNo, string Baslik, string Aciklama)
{
    using (SqlConnection conn = new SqlConnection(connectionString))
    {
        string query = "UPDATE StajGunleri SET GunNo=@GunNo, Baslik=@Baslik, Aciklama=@Aciklama WHERE Id=@Id";
        SqlCommand cmd = new SqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@Id", Id);
        cmd.Parameters.AddWithValue("@GunNo", GunNo);
        cmd.Parameters.AddWithValue("@Baslik", Baslik);
        cmd.Parameters.AddWithValue("@Aciklama", Aciklama);
        conn.Open();
        cmd.ExecuteNonQuery();
    }
    return RedirectToAction("Index", "Home");
}
    }
}