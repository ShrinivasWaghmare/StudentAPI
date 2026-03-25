using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using StudentAPI;
using System.Reflection.Metadata.Ecma335;


[ApiController]
[Route("api/[controller]")]

public class StudentController : ControllerBase
{

    string ConnectionString = "Data Source=localhost\\SQLEXPRESS02;Initial Catalog=StudentDB;Integrated Security=True;TrustServerCertificate=True";

    [HttpGet]
    public List<Student> GetStudents()
    {
        List<Student> students = new List<Student>();
        using (SqlConnection con = new SqlConnection(ConnectionString))
        {
            string query = "SELECT * FROM Students";

            SqlCommand cmd = new SqlCommand(query, con);

            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Student s = new Student();

                s.ID = Convert.ToInt32(reader["Id"]);
                s.Name = reader["Name"].ToString();
                s.Age = Convert.ToInt32(reader["Age"]);

                students.Add(s);
            }

        }
        return students;
    }

    [HttpGet("{Id}")]
    public Student GetStudentById(int Id)
    {
        Student student = null;
        using (SqlConnection con = new SqlConnection(ConnectionString))
        {
            String query = " SELECT * FROM Students where Id = @Id";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", Id);

            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                student = new Student();

                student.ID = Convert.ToInt32(reader["Id"]);
                student.Name = reader["Name"].ToString();
                student.Age = Convert.ToInt32(reader["Age"]);

            }

        }
        return student;
    }


    [HttpPost]

    public String AddStudent(Student s)
    {
        using(SqlConnection con = new SqlConnection(ConnectionString))
        {
            String query = "INSERT INTO Students (Id,Name,Age) VALUES(@Id,@Name,@Age)";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", s.ID);
            cmd.Parameters.AddWithValue("@Name",s.Name);
            cmd.Parameters.AddWithValue("Age", s.Age);
            con.Open();
            int rows = cmd.ExecuteNonQuery();
            if (rows > 0)
            {
                return "Student Added successfully";
            }
            else
            {
                return "Student failed to Add";
            }

        }
    }
    [HttpPut("Id")]
    public String UpdateStudent(int Id,Student s)
    {
        using (SqlConnection con = new SqlConnection(ConnectionString))
        {
            String query = "UPDATE Students SET Name=@Name , Age=@Age WHERE Id=@Id";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Name", s.Name);
            cmd.Parameters.AddWithValue("@Age", s.Age);
            cmd.Parameters.AddWithValue("@Id", s.ID);
            con.Open();
            int rows = cmd.ExecuteNonQuery();
            if (rows > 0)
            {
                return "Student Updated successfully";
            }
            else
            {
                return "Student failed to update";
            }

        }
    }
    [HttpDelete("Id")]
    public String DeleteStudent(int Id)
    {
        using (SqlConnection con=new SqlConnection(ConnectionString))
        {
            string query = "DELETE FROM Students WHERE Id=@Id";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Id", Id);

            con.Open();
            int rows = cmd.ExecuteNonQuery();
            if (rows > 0)
            {
                return "Student deleted successfully";
            }
            else
            {
                return "Student not found";
            }

        }
    }

}

