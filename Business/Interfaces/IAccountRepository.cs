using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Interfaces
{
    public interface IAccountRepository<T>
    {
        /// <summary>
        /// get the account with the email
        /// </summary>
        /// <param name="email"></param> the email
        /// <returns></returns> the account with the email or null if not found
        public T? GetWithEmail(string email);
        /// <summary>
        /// get the account with the phone number
        /// </summary>
        /// <param name="phoneNumber"></param> the phone number
        /// <returns></returns> the account with the phone number or null if not found
        public T? GetWithPhoneNumber(string phoneNumber);
        /// <summary>
        /// get the account with the username
        /// </summary>
        /// <param name="username"></param> the username
        /// <returns></returns> the account with the username or null if not found
        public T? GetWithUsername(string username);
    }
}
