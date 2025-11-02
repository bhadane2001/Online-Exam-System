using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;
using OnlineExamSystem.Models;

namespace OnlineExamSystem.Controllers
{
    public class AccountController : Controller
    {
        string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;

        public ActionResult Register() => View();

        [HttpPost]
        public ActionResult Register(User model)
        {
            if (ModelState.IsValid)
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("INSERT INTO Users (Username, Password, Role) VALUES (@u,@p,'Student')", con);
                    cmd.Parameters.AddWithValue("@u", model.Username);
                    cmd.Parameters.AddWithValue("@p", model.Password);
                    cmd.ExecuteNonQuery();
                }
                return RedirectToAction("Login");
            }
            return View(model);
        }

        public ActionResult Login() => View();

        [HttpPost]
        public ActionResult Login(User model)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT Role, UserId FROM Users WHERE Username=@u AND Password=@p", con);
                cmd.Parameters.AddWithValue("@u", model.Username);
                cmd.Parameters.AddWithValue("@p", model.Password);
                SqlDataReader rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    Session["UserId"] = rdr["UserId"];
                    Session["Username"] = model.Username;
                    Session["Role"] = rdr["Role"];
                    return RedirectToAction(rdr["Role"].ToString() == "Admin" ? "CreateExam" : "Index", rdr["Role"].ToString() == "Admin" ? "Admin" : "Exam");
                }
            }
            ViewBag.Error = "Invalid credentials.";
            return View();
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}