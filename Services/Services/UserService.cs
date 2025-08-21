﻿using Core.Extention;
using Core.Helper;
using Core.Models;
using Microsoft.Extensions.Logging;
using Services.FilterModel;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Services.Services
{
    public class UserService : IUserServices
    {
      
        
        private readonly  ILogger<UserService> logger;
        private readonly  BatdongsanContext context;
        public UserService(ILogger<UserService> _logger,BatdongsanContext _context)
        {
            logger = _logger;
            context = _context;
        }

        public User CreateAdmin(User model)
        {
            try
            {
                model.IsAdmin =true;
                model.Created = DateTime.Now;
                model.Salt = Ults.CreateSalt(Ults.SIZE_SALTS);
                var password  = HashPassword(model.Salt,model.Password);
                model.Password = password;
                var result = context.Users.Add(model);
                context.SaveChanges();
                return result.Entity;
            }
            catch (Exception ex)
            {
                logger.LogError("CreateAdmin error",ex);
                return null;
            }
        }

        public bool Delete(User model)
        {
            try
            {
                context.Users.Attach(model);
                context.Entry(model).Property(x=>x.Delete).IsModified = true;
                context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError("Delete User",ex);
                return false;
            }
        }

        public User GetById(int Id)
        {
            return context.Users.FirstOrDefault(x=>x.UserId == Id);
        }

        public IEnumerable<User> GetList(FilterUser filterUser, out int TotalRows)
        {
            TotalRows = 0;
            try
            {
                var query = context.Users.AsEnumerable();
                if(!string.IsNullOrEmpty(filterUser.Roles))
                    query = query.Where(x=>x.Role == filterUser.Roles).AsEnumerable();
                if(!string.IsNullOrEmpty(filterUser.UserName))
                    query = query.Where(x=>x.Name == filterUser.UserName).AsEnumerable();
                if(!string.IsNullOrEmpty(filterUser.NumberPhone))
                    query = query.Where(x=>x.Phone == filterUser.NumberPhone).AsEnumerable();
                if(!string.IsNullOrEmpty(filterUser.Email))
                    query = query.Where(x=>x.Email == filterUser.Email).AsEnumerable();
                TotalRows  = query.Count();
                query = Extention.Paging<User>(query,filterUser.PageSize,filterUser.PageIndex);
                return query;

            }
            catch (Exception ex)
            {
                logger.LogError("GetList error",ex);
                return null;
            }
        }

        public bool IsAdmin(string UserName)
        {
            return GetUserName(UserName).IsAdmin;
        }
        public User GetUserName(string UserName)
        {
            return context.Users.FirstOrDefault(x=>x.Username == UserName);
        }
        public User Registration(User model)
        {
            try
            {
                model.IsAdmin =false;
                model.Created = DateTime.Now;
                model.Salt = Ults.CreateSalt(Ults.SIZE_SALTS);
                var password  = HashPassword(model.Salt,model.Password);
                model.Password = password;
                var result = context.Users.Add(model);
                context.SaveChanges();
                return result.Entity;
            }
            catch (Exception ex)
            {
                logger.LogError("Registration error",ex);
                return null;
            }
        }

        public bool Update(User model)
        {
            try
            {
                context.Users.Attach(model);
                context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError("Registration error",ex);
                return false;
            }
        }

        public bool UserExsit(string UserName)
        {
            var user = GetUserName(UserName);
            return user != null ? true:false;
        }

        public User VerifyUser(string UserName,string password)
        {
            var user = GetUserName(UserName);
            if(user != null)
            {
                string passwordEnc = HashPassword(user.Salt,password);
                if (user.Password.Equals(passwordEnc))
                {
                    return user;
                }
                
            }
            return null;
        }
        private  string HashPassword(string salt,string passwrod)
        {
            string fomatHash = string.Format("{0}|{1}",salt,passwrod);
            return SecurityHelper.MD5(fomatHash);
        }
    }
}