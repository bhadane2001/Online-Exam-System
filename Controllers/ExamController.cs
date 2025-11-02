using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;
using OnlineExamSystem.Models;

namespace OnlineExamSystem.Controllers
{
    public class ExamController : Controller
    {
        string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;

        public ActionResult Index()
        {
            List<Exam> exams = new List<Exam>();
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Exams", con);
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    exams.Add(new Exam
                    {
                        ExamId = (int)rdr["ExamId"],
                        ExamName = rdr["ExamName"].ToString(),
                        ExamDescription = rdr["ExamDescription"].ToString()
                    });
                }
            }
            return View(exams);
        }

        public ActionResult TakeExam(int id)
        {
            List<Question> questions = new List<Question>();
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Questions WHERE ExamId=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    questions.Add(new Question
                    {
                        QuestionId = (int)rdr["QuestionId"],
                        ExamId = (int)rdr["ExamId"],
                        QuestionText = rdr["QuestionText"].ToString(),
                        OptionA = rdr["OptionA"].ToString(),
                        OptionB = rdr["OptionB"].ToString(),
                        OptionC = rdr["OptionC"].ToString(),
                        OptionD = rdr["OptionD"].ToString()
                    });
                }
            }
            return View(questions);
        }
    }
}