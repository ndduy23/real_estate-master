using Core.Extention;
using Core.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace Core
{
    public  class AccessControl
    {
        private static IHttpContextAccessor httpContextAccessor;
        public static void SetHttpContextAccessor(IHttpContextAccessor  accessor) {
            httpContextAccessor = accessor;
        }
        public static User CurrentUser
        {
            get
            {
                string jsonUser =  httpContextAccessor?.HttpContext.User.FindFirst(ClaimTypes.UserData)?.Value;
                if(string.IsNullOrEmpty(jsonUser))
                    return null;
                else
                    return jsonUser.ToObject<User>();
            }
        }

        public static bool IsAuthentication 
        { 
            get 
            {
                return CurrentUser != null;
            } 
        }

        public static string UserName 
        { 
            get 
            {
                if(IsAuthentication)
                    return CurrentUser.Name;
                return "";
            } 
        }

        public static string Role 
        { 
            get 
            {
                if(IsAuthentication)
                    return CurrentUser.Role;
                return "";
            } 
        }

        public static int UserId 
        { 
            get 
            {
                if(IsAuthentication)
                    return CurrentUser.UserId;
                return 0;
            } 
        }
    } 
}
