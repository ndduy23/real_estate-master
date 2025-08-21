using Core.Models;
using Services.FilterModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Interfaces
{
    public interface IUserServices
    {
        User VerifyUser(string password,string UserName); 
        User Registration(User model); 
        bool IsAdmin(string UserName);
        bool UserExsit(string UserName);
        User GetById(int Id);
        User CreateAdmin(User model);
        bool Update(User model);
        bool Delete(User model);
        IEnumerable<User>  GetList(FilterUser filterPost,out int TotalRows);
    }
}
