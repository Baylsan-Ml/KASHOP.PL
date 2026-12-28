using Azure.Core;
using KASHOP.BLL.Common;
using KASHOP.BLL.Services.Interfaces;
using KASHOP.DAL.DTO;
using KASHOP.DAL.Models;
using KASHOP.DAL.Repository;
using Mapster;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace KASHOP.BLL.Services.Classes
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _emailSender;
        private readonly IConfiguration _config;
        private readonly IDataProtector _protection;
        private readonly ITokenService _tokenService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<AuthenticationService> _logger;

        public AuthenticationService(UserManager<ApplicationUser> userManager, IEmailSender emailSender,
            IConfiguration config, IDataProtectionProvider protectionProvider, ITokenService tokenService,
            IUnitOfWork unitOfWork, SignInManager<ApplicationUser> signInManager, ILogger<AuthenticationService> logger)
        {
            _userManager = userManager;
            _emailSender = emailSender;
            _config = config;
            _protection = protectionProvider.CreateProtector("KAShop.Security");
            _tokenService = tokenService;
            _unitOfWork = unitOfWork;
            _signInManager = signInManager;
            _logger = logger;
        }

        //=======================Register===========================
        public async Task<Result<bool>> RegisterAsync(RegisterRequest request)
        { 
                var user = request.Adapt<ApplicationUser>();
                var result = await _userManager.CreateAsync(user, request.Password);
                foreach (var item in result.Errors)
                {
                    Console.WriteLine(item.Description);
                }
                if (!result.Succeeded)
                {
                    return new Result<bool>
                    {
                        Success = false,
                        Message = "Failed to Register User",
                        Data = false,
                        Errors = result.Errors.Select(e => e.Description).ToList()
                    };
                }
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                token = Uri.EscapeDataString(token);
                var emailURL = $"https://localhost:7259/api/account/ConfirmEmail?token={token}&userId={user.Id}";
                await _emailSender.SendEmailAsync(user.Email, "Confirm Email", $"<h1>Thank you for registering with KASHOP!</h1>" +
                    "<p>Please click the link below to confirm your email:</p>" +
                    $"<a href='{emailURL}'>Confirm Email</a>");

                _logger.LogInformation("User {UserId} registered successfully. Confirmation email sent to {Email}.",
                    user.Id, user.Email);
            return new Result<bool>
                {
                    Success = true,
                    Message = "Register Successded",
                    Data = true,
                };
        }
        //=======================Confirm Email===========================
        public async Task<Result<bool>> ConfirnmEmail(ConfirmEmailRequest request)
        {
                var user = await _userManager.FindByIdAsync(request.UserId);
                if (user == null)
                {
                    return new Result<bool>
                    {
                        Success = false,
                        Message = "Failed to Register User",
                        Data = false,
                    };
                }
                request.Token= Uri.UnescapeDataString(request.Token);
                var result = await _userManager.ConfirmEmailAsync(user, request.Token);
                
                _logger.LogInformation("Email confirmation for user {UserId} was {Result}.", 
                    user.Id, result.Succeeded ? "successful" : "unsuccessful");
            return new Result<bool>
                {
                    Success = result.Succeeded,
                    Message = result.Succeeded? "Success" : "Failed To Confirm Email",
                    Data = result.Succeeded
                }; 
        }
        //=======================Login===========================
        public async Task<Result<AuthTokens>> LoginAsync(LoginRequest request)
        {
                var user = await _userManager.FindByEmailAsync(request.Email);
                if (user is null)
                {
                    return new Result<AuthTokens>
                    {
                        Success = false,
                        Message = "Invalid Email",
                    };
                }
                if (!await _userManager.IsEmailConfirmedAsync(user))
                {
                    return new Result<AuthTokens>
                    {
                        Success = false,
                        Message = "Email not confirmed",
                    };
                }
                
                //var result = await _userManager.CheckPasswordAsync(user, request.Password);
                //if (!result)
                //{
                //    return new Result<AuthTokens>
                //    {
                //        Success = false,
                //        Message = "Invalid Password",
                //        Data = null
                //    };
                //}

            //Check if the user is locked out
            var signInResult = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
            if (signInResult.IsLockedOut) return new Result<AuthTokens>
                {
                    Success = false,
                    Message = "User is locked out",
                    Data = null
                };
            if (!signInResult.Succeeded)
            {
                return Result<AuthTokens>.Fail("Invalid Password");
            }

            ////////////////////////
            if (user.BlockUntil.HasValue && user.BlockUntil > DateTimeOffset.UtcNow)
                {
                    return new Result<AuthTokens>
                    {
                        Success = false,
                        Message = "User is locked out",
                        Data = null
                    };
                }
                //////////////////////
                
            var AccessToken = await _tokenService.GenerateJWT(user);
            var RefreshToken = _tokenService.GenerateRefreshToken();
            var expiresAt = DateTime.UtcNow.AddDays(int.Parse(_config["ApiSettings: RefreshTokenDays"]));

            await _unitOfWork.RefreshTokenRepository.CreateAsync(new RefreshToken
            {
                TokenHash = _tokenService.HashToken(RefreshToken),
                ExpiresAt = expiresAt,
                UserId = user.Id,
            });

            await _unitOfWork.CompleteAsync();
            return Result<AuthTokens>.Ok( new AuthTokens
            {
                AccessToken = AccessToken,
                RefreshToken = RefreshToken,
                RefreshTokenExpiresAt = expiresAt
            }
                );  
        }
        //=======================Refresh Token===========================
        public async Task<Result<string>> RefreshAsync (string refreshToken)
        {
            var tokenHash = _tokenService.HashToken(refreshToken);

            var storedToken = await _unitOfWork.RefreshTokenRepository.GetOne(
                filter: t => t.TokenHash == tokenHash,
                includes: ["User"]
                );

            if( storedToken == null || !storedToken.IsActive )
            {
                return new Result<string>
                {
                    Success = false,
                    Message = "Invalid or expired refresh token",
                };
            }
            // Check if the user is locked out
            if (await _userManager.IsLockedOutAsync(storedToken.User))
            {
                return Result<string>.Fail("User is locked out");
            }
            var AccessToken = await _tokenService.GenerateJWT(storedToken.User);
            return  Result<string>.Ok(AccessToken);
        }
        //=======================Logout===========================
        public async Task<Result<bool>> LogoutAsync(string refreshToken)
        {
            var tokenHash = _tokenService.HashToken(refreshToken);
            var storedToken = await _unitOfWork.RefreshTokenRepository.GetOne(
                filter: t => t.TokenHash == tokenHash,
                includes: ["User"]
                );
            if (storedToken == null || !storedToken.IsActive)
            {
                return Result<bool>.Ok(true);
            }

            storedToken.RevokedAt = DateTime.UtcNow;
            await _unitOfWork.CompleteAsync();
            return Result<bool>.Ok(true);
        }

       
    }
}
