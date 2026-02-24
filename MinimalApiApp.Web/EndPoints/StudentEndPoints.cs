using Microsoft.AspNetCore.Http.HttpResults;
using MinimalApiApp.Core.DTOs;
using MinimalApiApp.Services;

namespace MinimalApiApp.Web.EndPoints
{
    public static class StudentEndPoints
    {
        public static IEndpointRouteBuilder MapStudentEndPoints(this IEndpointRouteBuilder endpoints)
        {
            ArgumentNullException.ThrowIfNull(endpoints);

            endpoints.MapGet("student", GetStudents);
            endpoints.MapGet("{StudentID:int}", GetStudent);

            return endpoints;
        }

        private static Ok<IEnumerable<StudentsDTO>> GetStudents(StudentServices studentServices)
        {
            IEnumerable<StudentsDTO> students = studentServices.GetStudentsList();

            return TypedResults.Ok(students);
        }

        private static IResult GetStudent(StudentServices studentServices, int StudentID)
        {
            StudentsDTO? student = studentServices.GetStudentById(StudentID);

            return student == null ? TypedResults.NotFound() : TypedResults.Ok(student);

        }
    }
}
