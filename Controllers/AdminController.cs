using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;
using OnlineExamSystem.Models;

namespace OnlineExamSystem.Controllers
{
    public class AdminController : Controller
    {
        string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;

        [HttpGet]
        public ActionResult CreateExam() => View();

        [HttpPost]
        public ActionResult CreateExam(Exam model)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Exams (ExamName, ExamDescription, CreatedBy) VALUES (@n,@d,@c)", con);
                cmd.Parameters.AddWithValue("@n", model.ExamName);
                cmd.Parameters.AddWithValue("@d", model.ExamDescription);
                cmd.Parameters.AddWithValue("@c", Session["UserId"]);
                cmd.ExecuteNonQuery();
            }
            ViewBag.Message = "Exam created successfully.";
            return View();
        }

        [HttpGet]
        public ActionResult AddQuestion() => View();

        [HttpPost]
        public ActionResult AddQuestion(Question model)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Questions (ExamId, QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectOption) VALUES (@eid,@q,@a,@b,@c,@d,@co)", con);
                cmd.Parameters.AddWithValue("@eid", model.ExamId);
                cmd.Parameters.AddWithValue("@q", model.QuestionText);
                cmd.Parameters.AddWithValue("@a", model.OptionA);
                cmd.Parameters.AddWithValue("@b", model.OptionB);
                cmd.Parameters.AddWithValue("@c", model.OptionC);
                cmd.Parameters.AddWithValue("@d", model.OptionD);
                cmd.Parameters.AddWithValue("@co", model.CorrectOption);
                cmd.ExecuteNonQuery();
            }
            ViewBag.Message = "Question added successfully.";
            return View();
        }
    }
}