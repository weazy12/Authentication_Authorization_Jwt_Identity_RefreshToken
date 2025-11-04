using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Authentification_JWT_Identity_RefreshToken.BLL.DTOs.Auth.Requests;
using Authentification_JWT_Identity_RefreshToken.DAL.Entities;
using AutoMapper;

namespace Authentification_JWT_Identity_RefreshToken.BLL.Mapping.Auth
{
    public class AuthProfile : Profile
    {
        public AuthProfile()
        {
            CreateMap<User, RegisterRequest>(); 
            CreateMap<User, LoginRequest>();
        }
    }
}
