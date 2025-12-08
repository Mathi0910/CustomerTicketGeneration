using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CustomerTicketGeneration.Models;
using CustomerTicketGeneration.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using TicketGenerationSystem.Controllers;
using CustomerTicketGeneration.DTOs.AuthDtos.cs;
using IdentitySignInResult = Microsoft.AspNetCore.Identity.SignInResult;


namespace TicketNunit.Controllers
{
    [TestFixture]
    public class AuthControllerTests
    {
        private Mock<UserManager<ApplicationUser>> _userManager;
        private Mock<SignInManager<ApplicationUser>> _signInManager;
        private Mock<RoleManager<IdentityRole>> _roleManager;
        private Mock<ITokenService> _tokenService;

        private AuthController _controller;

        [SetUp]
        public void Setup()
        {
            // Mock user store
            var store = new Mock<IUserStore<ApplicationUser>>();

            _userManager = new Mock<UserManager<ApplicationUser>>(
                store.Object, null, null, null, null, null, null, null, null
            );

            // Mock SignInManager args
            var contextAccessor = new Mock<Microsoft.AspNetCore.Http.IHttpContextAccessor>();
            var claimsFactory = new Mock<IUserClaimsPrincipalFactory<ApplicationUser>>();

            _signInManager = new Mock<SignInManager<ApplicationUser>>(
                _userManager.Object,
                contextAccessor.Object,
                claimsFactory.Object,
                null, null, null, null
            );

            _roleManager = new Mock<RoleManager<IdentityRole>>(
                new Mock<IRoleStore<IdentityRole>>().Object,
                null, null, null, null
            );

            _tokenService = new Mock<ITokenService>();

            _controller = new AuthController(
                _userManager.Object,
                _signInManager.Object,
                _tokenService.Object,
                _roleManager.Object
            );
        }

        // =====================================================================
        //                          REGISTER TESTS
        // =====================================================================

        [Test]
        public async Task Register_ReturnsBadRequest_WhenDtoIsNull()
        {
            // Act
            var result = await _controller.Register(null);

            // Assert
            Assert.IsInstanceOf<BadRequestObjectResult>(result);
        }

        [Test]
        public async Task Register_ReturnsOk_WhenUserCreatedSuccessfully()
        {
            // Arrange
            var dto = new RegisterDto
            {
                Email = "test@example.com",
                Password = "Pass123!",
                Name = "Test"
            };

            _userManager
                .Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), dto.Password))
                .ReturnsAsync(IdentityResult.Success);

            _roleManager.Setup(x => x.RoleExistsAsync("Customer")).ReturnsAsync(true);
            _userManager.Setup(x => x.AddToRoleAsync(It.IsAny<ApplicationUser>(), "Customer"))
                        .ReturnsAsync(IdentityResult.Success);

            // Act
            var result = await _controller.Register(dto);

            // Assert
            Assert.IsInstanceOf<OkObjectResult>(result);
        }

        [Test]
        public async Task Register_ReturnsBadRequest_WhenIdentityFails()
        {
            // Arrange
            var dto = new RegisterDto { Email = "bad@example.com", Password = "123", Name = "bad" };

            _userManager
                .Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), dto.Password))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Error" }));

            // Act
            var result = await _controller.Register(dto);

            // Assert
            Assert.IsInstanceOf<BadRequestObjectResult>(result);
        }

        // =====================================================================
        //                          LOGIN TESTS
        // =====================================================================

        [Test]
        public async Task Login_ReturnsUnauthorized_WhenUserNotFound()
        {
            // Arrange
            var dto = new LoginDto { Email = "none@example.com", Password = "pw" };

            _userManager.Setup(x => x.FindByEmailAsync(dto.Email))
                        .ReturnsAsync((ApplicationUser)null);

            // Act
            var result = await _controller.Login(dto);

            // Assert
            Assert.IsInstanceOf<UnauthorizedObjectResult>(result);
        }
        [Test]
        public async Task Login_ReturnsUnauthorized_WhenPasswordInvalid()
        {
            // Arrange
            var dto = new LoginDto { Email = "user@example.com", Password = "pw" };

            var user = new ApplicationUser { Email = dto.Email, IsActive = true };

            _userManager.Setup(x => x.FindByEmailAsync(dto.Email)).ReturnsAsync(user);

            // ensure we return Identity SignInResult.Failed
            _signInManager.Setup(x =>
                x.CheckPasswordSignInAsync(user, dto.Password, false))
                .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Failed);

            // Act
            var actionResult = await _controller.Login(dto);

            // Assert: robustly check for 401 Unauthorized
            Assert.IsInstanceOf<ObjectResult>(actionResult, "controller should return an ObjectResult-like response for unauthorized");
            var obj = actionResult as ObjectResult;
            Assert.IsNotNull(obj, "result cast to ObjectResult should succeed");
            Assert.AreEqual(401, obj.StatusCode, "expected HTTP 401 Unauthorized");
        }


        [Test]
        public async Task Login_ReturnsOk_WithValidCredentials()
        {
            var dto = new LoginDto { Email = "valid@example.com", Password = "pw" };
            var user = new ApplicationUser { Email = dto.Email, Id = "U1", Name = "Mathiii", IsActive = true };

            _userManager.Setup(x => x.FindByEmailAsync(dto.Email)).ReturnsAsync(user);
            _signInManager
  .Setup(x => x.CheckPasswordSignInAsync(user, dto.Password, false))
  .ReturnsAsync(IdentitySignInResult.Success);


            _userManager.Setup(x => x.GetRolesAsync(user))
                        .ReturnsAsync(new List<string> { "Customer" });

            _tokenService.Setup(x => x.CreateToken(user, It.IsAny<IList<string>>(), out It.Ref<DateTime>.IsAny))
                         .Returns("jwt_token_123");

            // Act
            var result = await _controller.Login(dto);

            // Assert
            Assert.IsInstanceOf<OkObjectResult>(result);
        }
    }
}
