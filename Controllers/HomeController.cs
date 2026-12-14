using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using stajtakipsistemi.Models;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Http; 

namespace stajtakipsistemi.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    
    // Bağlantı cümlesi yapılandırmadan okunur (bkz. README > Kurulum)
    private readonly string connectionString;

    public HomeController(ILogger<HomeController> logger, IConfiguration configuration)
    {
        _logger = logger;
        connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection ayarlanmamış.");
    }

  
    public IActionResult Index()
    {
        //  
        string currentUserEmail = HttpContext.Session.GetString("UserEmail");

        // 
        if (string.IsNullOrEmpty(currentUserEmail))
        {
            return RedirectToAction("Login", "Account");
        }

        List<dynamic> stajGunleri = new List<dynamic>();

        try 
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //  
                string query = "SELECT * FROM StajGunleri WHERE UserEmail = @UserEmail ORDER BY GunNo DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserEmail", currentUserEmail);
                
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                
                while (dr.Read())
                {
                    stajGunleri.Add(new { 
                        Id = dr["Id"], 
                        GunNo = dr["GunNo"], 
                        Baslik = dr["Baslik"]?.ToString() ?? "", 
                        Aciklama = dr["Aciklama"]?.ToString() ?? "" 
                    });
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Veri çekme hatası oluştu.");
            ViewBag.Error = "Veriler yüklenirken bir sorun oluştu.";
        }

        // 
        ViewBag.UserEmail = currentUserEmail;

        return View(stajGunleri); 
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}