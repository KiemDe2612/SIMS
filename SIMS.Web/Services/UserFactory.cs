using Microsoft.AspNetCore.Identity;
using SIMS.Application.DTOs;
using SIMS.Application.Interfaces;
using SIMS.Domain.Constants;
using SIMS.Domain.Entities;

namespace SIMS.Web.Services;

// UserFactory được đặt tại SIMS.Web/Services vì phụ thuộc vào UserManager<AppUser> (Identity Framework),
// giúp đảm bảo nguyên tắc Clean Architecture: không thêm tham chiếu Identity UI / Web vào Domain hay Application.
public class UserFactory : IUserFactory
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IStudentService _studentService;

    public UserFactory(UserManager<AppUser> userManager, IStudentService studentService)
    {
        _userManager = userManager;
        _studentService = studentService;
    }

    public async Task<IdentityResult> CreateStudentAsync(CreateStudentDto model)
    {
        var email = $"{model.StudentId.ToLower()}{AppConstants.DefaultEmailDomain}";
        var newUser = new AppUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FirstName = model.FirstName,
            LastName = model.LastName
        };

        var password = $"{model.StudentId}{AppConstants.DefaultPasswordSuffix}";
        var result = await _userManager.CreateAsync(newUser, password);
        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(newUser, "Student");

            model.UserId = newUser.Id;
            await _studentService.CreateStudentAsync(model);
        }

        return result;
    }
}

