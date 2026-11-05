using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;
using SIMS.Application.DTOs;
using SIMS.Application.Interfaces;
using SIMS.Domain.Constants;
using SIMS.Domain.Entities;
using SIMS.Web.Services;

namespace SIMS.Tests;

public class UserFactoryTests
{
    private static Mock<UserManager<AppUser>> MockUserManager()
    {
        var store = new Mock<IUserStore<AppUser>>();
        return new Mock<UserManager<AppUser>>(store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
    }

    [Fact]
    public async Task CreateStudentAsync_GeneratesCorrectEmailAndPassword_AndCreatesStudentProfile()
    {
        var userManagerMock = MockUserManager();
        var studentServiceMock = new Mock<IStudentService>();

        AppUser? capturedUser = null;
        string? capturedPassword = null;

        userManagerMock.Setup(m => m.CreateAsync(It.IsAny<AppUser>(), It.IsAny<string>()))
            .Callback<AppUser, string>((u, p) =>
            {
                capturedUser = u;
                capturedPassword = p;
                u.Id = "new-identity-user-id";
            })
            .ReturnsAsync(IdentityResult.Success);

        userManagerMock.Setup(m => m.AddToRoleAsync(It.IsAny<AppUser>(), "Student"))
            .ReturnsAsync(IdentityResult.Success);

        studentServiceMock.Setup(s => s.CreateStudentAsync(It.IsAny<CreateStudentDto>()))
            .ReturnsAsync(true);

        var factory = new UserFactory(userManagerMock.Object, studentServiceMock.Object);

        var model = new CreateStudentDto
        {
            StudentId = "SE12345",
            FirstName = "Van A",
            LastName = "Nguyen",
            Email = "custom@example.com",
            DepartmentId = Guid.NewGuid()
        };

        var result = await factory.CreateStudentAsync(model);

        result.Succeeded.Should().BeTrue();

        capturedUser.Should().NotBeNull();
        capturedUser!.UserName.Should().Be("se12345" + AppConstants.DefaultEmailDomain);
        capturedUser.Email.Should().Be("se12345" + AppConstants.DefaultEmailDomain);
        capturedUser.EmailConfirmed.Should().BeTrue();
        capturedUser.FirstName.Should().Be("Van A");
        capturedUser.LastName.Should().Be("Nguyen");

        capturedPassword.Should().Be("SE12345" + AppConstants.DefaultPasswordSuffix);

        userManagerMock.Verify(m => m.AddToRoleAsync(capturedUser, "Student"), Times.Once);
        model.UserId.Should().Be("new-identity-user-id");
        studentServiceMock.Verify(s => s.CreateStudentAsync(model), Times.Once);
    }

    [Fact]
    public async Task CreateStudentAsync_WhenIdentityFails_ReturnsFailureAndDoesNotCreateStudent()
    {
        var userManagerMock = MockUserManager();
        var studentServiceMock = new Mock<IStudentService>();

        var identityError = new IdentityError
        {
            Code = "DuplicateUserName",
            Description = "User name is already taken."
        };

        userManagerMock.Setup(m => m.CreateAsync(It.IsAny<AppUser>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Failed(identityError));

        var factory = new UserFactory(userManagerMock.Object, studentServiceMock.Object);

        var model = new CreateStudentDto
        {
            StudentId = "SE99999",
            FirstName = "Test",
            LastName = "User"
        };

        var result = await factory.CreateStudentAsync(model);

        result.Succeeded.Should().BeFalse();
        result.Errors.Should().Contain(e => e.Code == "DuplicateUserName");

        userManagerMock.Verify(m => m.AddToRoleAsync(It.IsAny<AppUser>(), It.IsAny<string>()), Times.Never);
        studentServiceMock.Verify(s => s.CreateStudentAsync(It.IsAny<CreateStudentDto>()), Times.Never);
    }
}

