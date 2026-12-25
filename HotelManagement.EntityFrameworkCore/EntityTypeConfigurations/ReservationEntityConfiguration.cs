using HotelManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.EntityFrameworkCore.EntityTypeConfigurations
{
    public class ReservationEntityConfiguration : IEntityTypeConfiguration<Reservation>
    {
        public void Configure(EntityTypeBuilder<Reservation> builder) 
        {
            builder.ToTable("Reservation");

            builder.HasIndex(x => x.Id);

            builder.Property(x => x.Status).HasConversion<int>();

        }
    }
}
