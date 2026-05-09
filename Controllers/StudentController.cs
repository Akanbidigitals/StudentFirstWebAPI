using Microsoft.AspNetCore.Mvc;

namespace MyFirstWebAPI.Controllers;


[ApiController]
[Route("[controller]")]
public class StudentController : ControllerBase
{
    private static List<Student> _students = new List<Student>
    {
       new Student
       {
           Id = 1,
           Name = "Muheeb",
           Age = 20,
           Gender = "Male"
       },
       new Student
       {
           Id = 2,
           Name = "Barakah",
           Age = 22,
           Gender = "Female"
       },
       new Student
       {
           Id = 3,
           Name = "Lakan",
           Age = 23,
           Gender = "Male"
       },
       new Student
       {
           Id = 4,
           Name = "Fatimah",
           Age = 22,
           Gender = "Female"
       },
       new Student
       { 
           Id = 5, 
           Name = "Ademola",
           Age = 26,
           Gender = "Male"
       }
       
    };
    
    //Http verbs , Get , Post , Put , Delete, Patch
    
    // Get All students
    [HttpGet("get-all-students")]
    public ActionResult <IEnumerable<Student>> Get()
    {
        return Ok(_students);
    }
    
    // Get student by Id
    [HttpGet("get-student-by-id/{id}")]
    public ActionResult<Student> Get(int id)
    {
        var student = _students.FirstOrDefault(x=>x.Id == id);
        if (student == null)
        {
            return NotFound($"Student with id:{id} not found");
        }
        return Ok(student);
    }
    
    //Create student
    [HttpPost("create-student")]
    public ActionResult<Student> CreateStudent(CreateStudentDto request)
    {
        var newstudent = new Student
        {
            Id = _students.Max(x=>x.Id) + 1 ,
            Name = request.Name,
            Age = request.Age,
            Gender = request.Gender
        };
        _students.Add(newstudent);
        return Ok(newstudent);
    }
    //Update student
    [HttpPut("update-student/{id}")]
    public ActionResult UpdateStudent(int id, CreateStudentDto dto)
    {
        var student = _students.FirstOrDefault(x=>x.Id == id);
        if (student == null)
        {
            return NotFound($"Student with id:{id} not found");
        }
        student.Name = dto.Name ;
        student.Age = dto.Age ;
        student.Gender = dto.Gender;
        return Ok(student);
    }
    
    //Delete student
    [HttpDelete("delete-student/{id}")]
    public ActionResult DeleteStudent(int id)
    {
        var student = _students.FirstOrDefault(x=>x.Id == id);
        if (student == null)
        {
            return NotFound($"Student with id:{id} not found");
        }
        _students.Remove(student);
        return Ok($"Student with Id ={id} has deleted successfully");
    }
    


}