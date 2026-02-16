using Business.Interfaces;
using Business.Repositories;
using Data.Context;
using Data.Entities;
using Data.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Text;


namespace Business.Services
{
    public enum AccountRegisterationStatus
    {
        Success = 0,
        Error_Account_Already_Exists = 1
    }

    public enum AccountLoginStatus
    {
        Success = 0,
        Error_Wrong_Account_Credentials = 1,
        Error_Account_Not_Exists = 2
    }

    public enum AccountPasswordChangeStatus
    {
        Success = 0,
        Error_Wrong_Account_Old_Password = 1,
        Error_New_Password_Not_Valid = 2
    }

    public enum AccountPasswordValidStatus
    {
        Success = 0,
        Error_Password_Has_No_Capital_Letters= 1,
        Error_Password_Has_No_Small_Letters = 2,
        Error_Password_Has_No_Special_Characters = 4,
        Error_Password_Less_Than_8_Chars = 8
    }
    public class RegisterAccountRequest
    {
        // basic info
        public string FName { get; set; } = null!;
        public string LName { get; set; } = null!;
        public DateTime BirthDate { get; set; }
        // comm info
        public string Phone { get; set; } = null!;
        public string Email { get; set; } = null!;

        // login creds
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;

        // customization
        public bool IsAdmin { get; set; }

    }

    public struct EmailLoginCreds
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public struct UsernameLoginCreds
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }


    public class AccountService
    {        
        private readonly CustomerRepository _customerRepository;
        private readonly AdminRepository _adminRepository;
        private readonly AccountRepository _accountRepository;
        private readonly AppDbContext _context;
        private readonly ILogger? _logger = null;

        /// <summary>
        /// Initializes a new instance of the AccountService class with the specified database context and optional
        /// logging support.
        /// </summary>
        /// <param name="context">The database context to be used for data access operations. Cannot be null.</param>
        /// <param name="enableLogging">true to enable logging for the service; otherwise, false. Logging is disabled by default.</param>
        public AccountService(AppDbContext context, bool enableLogging = false)
        {
            _context = context;
            _customerRepository = new CustomerRepository(
                context,
                enableLogging ? AppDbContext.AppContextLoggerFactory.CreateLogger<CustomerRepository>() : null
            );

            _adminRepository = new AdminRepository(
                context,
                enableLogging ? AppDbContext.AppContextLoggerFactory.CreateLogger<AdminRepository>() : null
            );

            _accountRepository = new AccountRepository(
                context,
                enableLogging ? AppDbContext.AppContextLoggerFactory.CreateLogger<AccountRepository>() : null
            );

            if( enableLogging )
                _logger = AppDbContext.AppContextLoggerFactory.CreateLogger<AccountService>();
        }

        /// <summary>
        /// Attempts to register a new account as either an admin or a customer based on the provided request details.
        /// </summary>
        /// <remarks>If the request specifies an admin account, the method checks for existing admin
        /// accounts with the same email or username. For customer accounts, it checks the customer repository. No
        /// account is created if a duplicate is found.</remarks>
        /// <param name="request">An object containing the information required to create the new account, including user credentials, contact
        /// details, and account type. Cannot be null.</param>
        /// <returns>An AccountRegisterationStatus value indicating the result of the registration attempt. Returns Success if
        /// the account is created successfully; otherwise, returns an error status such as Error_Account_Already_Exists
        /// if an account with the same email or username already exists.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the request parameter is null.</exception>
        public AccountRegisterationStatus RegisterNewAccount(RegisterAccountRequest request)
        {        
            if (request == null) throw new ArgumentNullException(nameof(request));

            if (request.IsAdmin)
            {
                if(_adminRepository.Get(a => a.Email == request.Email || a.LoginCreds.Username == request.Username) != null)
                {
                    _logger?.LogCritical($"[SERVICE][ACCOUNT SERVICE] Admin Account already Exists");
                    return AccountRegisterationStatus.Error_Account_Already_Exists;
                }                
                else
                {
                    Admin acc = new Admin()
                    {
                        Email = request.Email,
                        FirstName = request.FName,
                        LastName = request.LName,
                        Phone = request.Phone,
                        LoginCreds = new LoginCreds()
                        {
                            Password = request.Password,
                            Username = request.Username
                        },
                        UserBirthDate = new BirthDate()
                        {
                            Day = request.BirthDate.Day,
                            Month = request.BirthDate.Month,
                            Year = request.BirthDate.Year
                        }
                    };

                    _adminRepository.Add(acc);
                    return AccountRegisterationStatus.Success;
                }
            }
            else
            {
                if (_customerRepository.Get(a => a.Email == request.Email || a.LoginCreds.Username == request.Username) != null)
                {
                    _logger?.LogCritical($"[SERVICE][ACCOUNT SERVICE] Customer Account with Email {request.Email} already Exists");
                    return AccountRegisterationStatus.Error_Account_Already_Exists;
                }
                else
                {
                    Customer acc = new Customer()
                    {
                        Email = request.Email,
                        FirstName = request.FName,
                        LastName = request.LName,
                        Phone = request.Phone,
                        LoginCreds = new LoginCreds()
                        {
                            Password = request.Password,
                            Username = request.Username
                        },
                        UserBirthDate = new BirthDate()
                        {
                            Day = request.BirthDate.Day,
                            Month = request.BirthDate.Month,
                            Year = request.BirthDate.Year
                        }
                    };

                    _customerRepository.Add(acc);
                    return AccountRegisterationStatus.Success;
                }
            }
        }

        /// <summary>
        /// Attempts to authenticate an administrator account using the specified login credentials.
        /// </summary>
        /// <param name="loginCreds">The username and password credentials to use for authentication. Cannot be null.</param>
        /// <returns>An AccountLoginStatus value indicating the result of the authentication attempt. Returns Success if the
        /// credentials are valid; Error_Account_Not_Exists if the account does not exist; or
        /// Error_Wrong_Account_Credentials if the credentials are incorrect.</returns>
        public AccountLoginStatus LoginAdminAccount (UsernameLoginCreds loginCreds)
        {
            _logger?.LogInformation($"[SERVICE][ACCOUNT SERVICE] Attempting admin login with username: {loginCreds.Username}");
            
            Admin? admin = _adminRepository.Get(a => a.LoginCreds.Username == loginCreds.Username && a.LoginCreds.Password == loginCreds.Password);
            if (admin == null)
            {
                if (_adminRepository.GetWithUsername(loginCreds.Username) == null)
                {
                    _logger?.LogWarning($"[SERVICE][ACCOUNT SERVICE] Admin account with username {loginCreds.Username} does not exist");
                    return AccountLoginStatus.Error_Account_Not_Exists;
                }

                _logger?.LogWarning($"[SERVICE][ACCOUNT SERVICE] Wrong credentials for admin username: {loginCreds.Username}");
                return AccountLoginStatus.Error_Wrong_Account_Credentials;
            }

            _logger?.LogInformation($"[SERVICE][ACCOUNT SERVICE] Admin login successful for username: {loginCreds.Username}");
            return AccountLoginStatus.Success;
        }

        /// <summary>
        /// Attempts to authenticate an administrator account using the specified email and password credentials.
        /// </summary>
        /// <param name="loginCreds">The email and password credentials used to authenticate the administrator. Cannot be null.</param>
        /// <returns>An AccountLoginStatus value indicating the result of the authentication attempt: Success if the credentials
        /// are valid; Error_Account_Not_Exists if no account with the specified email exists; or
        /// Error_Wrong_Account_Credentials if the password is incorrect.</returns>
        public AccountLoginStatus LoginAdminAccount (EmailLoginCreds loginCreds)
        {
            _logger?.LogInformation($"[SERVICE][ACCOUNT SERVICE] Attempting admin login with email: {loginCreds.Email}");
            
            Admin? admin = _adminRepository.Get(a => a.Email == loginCreds.Email && a.LoginCreds.Password == loginCreds.Password);
            if (admin == null)
            {
                if (_adminRepository.GetWithEmail(loginCreds.Email) == null)
                {
                    _logger?.LogWarning($"[SERVICE][ACCOUNT SERVICE] Admin account with email {loginCreds.Email} does not exist");
                    return AccountLoginStatus.Error_Account_Not_Exists;
                }

                _logger?.LogWarning($"[SERVICE][ACCOUNT SERVICE] Wrong credentials for admin email: {loginCreds.Email}");
                return AccountLoginStatus.Error_Wrong_Account_Credentials;
            }

            _logger?.LogInformation($"[SERVICE][ACCOUNT SERVICE] Admin login successful for email: {loginCreds.Email}");
            return AccountLoginStatus.Success;
        }

        /// <summary>
        /// Attempts to authenticate a customer account using the specified login credentials.
        /// </summary>
        /// <param name="loginCreds">The username and password credentials used to authenticate the customer. Cannot be null.</param>
        /// <returns>An AccountLoginStatus value indicating the result of the authentication attempt. Returns Success if the
        /// credentials are valid; Error_Account_Not_Exists if the account does not exist; or
        /// Error_Wrong_Account_Credentials if the credentials are incorrect.</returns>
        public AccountLoginStatus LoginCustomerAccount(UsernameLoginCreds loginCreds)
        {
            _logger?.LogInformation($"[SERVICE][ACCOUNT SERVICE] Attempting customer login with username: {loginCreds.Username}");
            
            Customer? customer = _customerRepository.Get(c => c.LoginCreds.Username == loginCreds.Username && c.LoginCreds.Password == loginCreds.Password);
            if(customer == null)
            {
                if (_customerRepository.GetWithUsername(loginCreds.Username) == null)
                {
                    _logger?.LogWarning($"[SERVICE][ACCOUNT SERVICE] Customer account with username {loginCreds.Username} does not exist");
                    return AccountLoginStatus.Error_Account_Not_Exists;
                }

                _logger?.LogWarning($"[SERVICE][ACCOUNT SERVICE] Wrong credentials for customer username: {loginCreds.Username}");
                return AccountLoginStatus.Error_Wrong_Account_Credentials;
            }

            _logger?.LogInformation($"[SERVICE][ACCOUNT SERVICE] Customer login successful for username: {loginCreds.Username}");
            return AccountLoginStatus.Success;
        }

        /// <summary>
        /// Attempts to authenticate a customer account using the specified email and password credentials.
        /// </summary>
        /// <param name="loginCreds">The email and password credentials used to authenticate the customer. Cannot be null.</param>
        /// <returns>An AccountLoginStatus value indicating the result of the authentication attempt: Success if the credentials
        /// are valid; Error_Account_Not_Exists if no account exists with the specified email; or
        /// Error_Wrong_Account_Credentials if the password is incorrect.</returns>
        public AccountLoginStatus LoginCustomerAccount(EmailLoginCreds loginCreds)
        {
            _logger?.LogInformation($"[SERVICE][ACCOUNT SERVICE] Attempting customer login with email: {loginCreds.Email}");
            
            Customer? customer = _customerRepository.Get(c => c.Email == loginCreds.Email && c.LoginCreds.Password == loginCreds.Password);
            if (customer == null)
            {
                if (_customerRepository.GetWithEmail(loginCreds.Email) == null)
                {
                    _logger?.LogWarning($"[SERVICE][ACCOUNT SERVICE] Customer account with email {loginCreds.Email} does not exist");
                    return AccountLoginStatus.Error_Account_Not_Exists;
                }

                _logger?.LogWarning($"[SERVICE][ACCOUNT SERVICE] Wrong credentials for customer email: {loginCreds.Email}");
                return AccountLoginStatus.Error_Wrong_Account_Credentials;
            }

            _logger?.LogInformation($"[SERVICE][ACCOUNT SERVICE] Customer login successful for email: {loginCreds.Email}");
            return AccountLoginStatus.Success;
        }

        /// <summary>
        /// Attempts to change the password for the specified account using the provided old and new passwords.
        /// </summary>
        /// <remarks>The method verifies that the old password matches the current account password and
        /// that the new password meets all validation criteria before updating the password. No changes are made if
        /// validation fails.</remarks>
        /// <param name="currentAccount">The account for which the password will be changed. Must not be null.</param>
        /// <param name="oldPassword">The current password for the account. Used to verify the user's identity.</param>
        /// <param name="newPassword">The new password to set for the account. Must meet password validation requirements.</param>
        /// <returns>A value indicating the result of the password change operation. Returns AccountPasswordChangeStatus.Success
        /// if the password was changed successfully; otherwise, returns an error status indicating the reason for
        /// failure.</returns>
        public AccountPasswordChangeStatus ChangeAccountPassword(Account currentAccount, string oldPassword, string newPassword)
        {
            _logger?.LogInformation($"[SERVICE][ACCOUNT SERVICE] Attempting password change for account ID: {currentAccount.Id}");
            
            // check old passowrd matches
            if(_accountRepository.Get(a => a.Id == currentAccount.Id && a.LoginCreds.Password == oldPassword) == null)
            {
                _logger?.LogWarning($"[SERVICE][ACCOUNT SERVICE] Old password mismatch for account ID: {currentAccount.Id}");
                return AccountPasswordChangeStatus.Error_Wrong_Account_Old_Password;
            }

            // validate the new password
            if (ValidatePassword(newPassword) != AccountPasswordValidStatus.Success)
            {
                _logger?.LogWarning($"[SERVICE][ACCOUNT SERVICE] New password validation failed for account ID: {currentAccount.Id}");
                return AccountPasswordChangeStatus.Error_New_Password_Not_Valid;
            }

            currentAccount.LoginCreds.Password = newPassword;

            // update the account password.
            _accountRepository.Update(currentAccount);

            _logger?.LogInformation($"[SERVICE][ACCOUNT SERVICE] Password changed successfully for account ID: {currentAccount.Id}");
            return AccountPasswordChangeStatus.Success;
        }

        /// <summary>
        /// Validates the specified password against minimum security requirements.
        /// </summary>
        /// <remarks>A valid password must be at least 8 characters long and contain at least one
        /// uppercase letter, one lowercase letter, and one special character. Special characters include common
        /// punctuation and whitespace. The method returns a specific status for each validation failure to help guide
        /// users in creating compliant passwords.</remarks>
        /// <param name="password">The password string to validate. Cannot be null and must meet length and character requirements.</param>
        /// <returns>An AccountPasswordValidStatus value indicating whether the password is valid or specifying the reason for
        /// failure.</returns>
        private static AccountPasswordValidStatus ValidatePassword(string password)
        {
            // check password is long enough
            if (password == null || password.Length < 8)
                return AccountPasswordValidStatus.Error_Password_Less_Than_8_Chars;

            // check has at least 1 capital letter
            bool has1CapLetter = false;            
            // check has at least 1 small letter
            bool has1SmallLetter = false;
            // check has at least 1 special character
            bool has1SpecialChar = false;
            char[] special = new[] { '!', '"', '#', '$', '%', '&', '\'', '(', ')', '*', '+', ',', '-', '.', '/',
                                     ':', ';', '<', '=', '>', '?', '@', '[', '\\', ']', '^', '_', '`',
                                     '{', '|', '}', '~', ' ' };

            foreach (char c in password)
            {
                if (c >= 'A' && c <= 'Z') has1CapLetter = true;
                else if (c >= 'a' && c <= 'z') has1SmallLetter = true;
                else if (special.Contains(c)) has1SpecialChar = true;


                if (has1CapLetter && has1SmallLetter && has1SpecialChar)
                    break;
            }

            if (!has1CapLetter)
                return AccountPasswordValidStatus.Error_Password_Has_No_Capital_Letters;
            else if (!has1SmallLetter)
                return AccountPasswordValidStatus.Error_Password_Has_No_Small_Letters;
            else if (!has1SpecialChar)
                return AccountPasswordValidStatus.Error_Password_Has_No_Special_Characters;


            // password passed validation
            return AccountPasswordValidStatus.Success;
        }
    }
}
