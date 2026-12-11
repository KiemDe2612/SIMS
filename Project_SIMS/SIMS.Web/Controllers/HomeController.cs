using Microsoft.AspNetCore.Mvc;
using SIMS.Domain.Constants;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;
using SIMS.Web.Models;

namespace SIMS.Web.Controllers;

public class HomeController : Controller
{
    private readonly IUnitOfWork _unitOfWork;

    public HomeController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IActionResult> Index()
    {
        var students = await _unitOfWork.Repository<Student>().GetAllAsync();
        var courses = await _unitOfWork.Repository<Course>().GetAllAsync();
        var faculties = await _unitOfWork.Repository<Faculty>().GetAllAsync();
        
        ViewBag.TotalStudents = students.Count();
        ViewBag.TotalCourses = courses.Count();
        ViewBag.TotalFaculties = faculties.Count();

        var departments = await _unitOfWork.Repository<Department>().GetAllAsync();
        var studentsPerDepartment = students.GroupBy(s => s.DepartmentId).ToDictionary(g => g.Key, g => g.Count());
        var chart = departments
            .Where(d => studentsPerDepartment.ContainsKey(d.Id))
            .Select(d => (d.Name, Count: studentsPerDepartment[d.Id]))
            .OrderByDescending(d => d.Count).ThenBy(d => d.Name)
            .ToList();
        ViewBag.DepartmentNames = chart.Select(d => d.Name).ToArray();
        ViewBag.DepartmentCounts = chart.Select(d => d.Count).ToArray();

        // The dashboard is also open to anonymous visitors: names are loaded for administrators only.
        if (User.IsInRole(AppRoles.Administrator))
        {
            ViewBag.RecentEnrollments = await RecentEnrollmentsAsync(students, courses);
        }

        return View();
    }

    private async Task<List<RecentEnrollment>> RecentEnrollmentsAsync(IEnumerable<Student> students, IEnumerable<Course> courses)
    {
        var latest = (await _unitOfWork.Repository<Enrollment>().GetAllAsync())
            .OrderByDescending(e => e.EnrollmentDate).Take(5).ToList();
        var studentIds = students.ToDictionary(s => s.Id, s => s.StudentId);
        var courseCodes = courses.ToDictionary(c => c.Id, c => c.Code);

        return latest
            .Where(e => studentIds.ContainsKey(e.StudentId) && courseCodes.ContainsKey(e.CourseId))
            .Select(e => new RecentEnrollment(studentIds[e.StudentId], courseCodes[e.CourseId], e.EnrollmentDate, e.Grade != null))
            .ToList();
    }
}
