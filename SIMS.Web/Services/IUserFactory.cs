using Microsoft.AspNetCore.Identity;
using SIMS.Application.DTOs;

namespace SIMS.Web.Services;

public interface IUserFactory
{
    Task<IdentityResult> CreateStudentAsync(CreateStudentDto model);
}

