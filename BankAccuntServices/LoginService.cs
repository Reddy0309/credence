using BankAccountData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BankAccuntServices;

namespace BankAccuntServices
{
        public class LoginService
        {
            private readonly BankAccFDBEntities _context;
            public LoginService()
            {
                _context = new BankAccFDBEntities();
            }
            // Validate user credentials 
            public LoginData ValidateUser(string username, string password)
            {
                return _context.LoginDatas
                    .FirstOrDefault(u => u.UserName == username && u.UserPassword == password);
            }
        }
    }