using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Authentification_JWT_Identity_RefreshToken.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Authentification_JWT_Identity_RefreshToken.DAL.Data.EntityTypeConfigurations
{
    public class AuthConfig : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> entity)
        {
            entity.Property(d => d.FirstName)
                   .IsRequired()
                   .HasMaxLength(100);
            
            entity.Property(d => d.LastName)
                   .IsRequired()
                   .HasMaxLength(100);
        }
    }
}
