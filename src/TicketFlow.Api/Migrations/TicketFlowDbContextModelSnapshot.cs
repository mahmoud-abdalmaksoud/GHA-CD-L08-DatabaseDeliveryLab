using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using TicketFlow.Api.Data;

#nullable disable

namespace TicketFlow.Api.Migrations
{
    [DbContext(typeof(TicketFlowDbContext))]
    partial class TicketFlowDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.0")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("TicketFlow.Api.Models.EventCategory", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
                b.Property<string>("Code").IsRequired().HasMaxLength(32).HasColumnType("nvarchar(32)");
                b.Property<string>("Name").IsRequired().HasMaxLength(100).HasColumnType("nvarchar(100)");
                b.HasKey("Id");
                b.HasIndex("Code").IsUnique();
                b.ToTable("EventCategories");
            });

            modelBuilder.Entity("TicketFlow.Api.Models.EventItem", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
                b.Property<int>("CategoryId").HasColumnType("int");
                b.Property<DateTime>("CreatedAtUtc").HasColumnType("datetime2");
                b.Property<decimal>("Price").HasPrecision(18, 2).HasColumnType("decimal(18,2)");
                b.Property<string>("Title").IsRequired().HasMaxLength(200).HasColumnType("nvarchar(200)");
                b.HasKey("Id");
                b.HasIndex("CategoryId");
                b.ToTable("Events");
            });

            modelBuilder.Entity("TicketFlow.Api.Models.Order", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
                b.Property<DateTime>("CreatedAtUtc").HasColumnType("datetime2");
                b.Property<string>("CustomerName").IsRequired().HasMaxLength(150).HasColumnType("nvarchar(150)");
                b.Property<int>("EventItemId").HasColumnType("int");
                b.Property<int>("Quantity").HasColumnType("int");
                b.HasKey("Id");
                b.HasIndex("EventItemId");
                b.ToTable("Orders");
            });

            modelBuilder.Entity("TicketFlow.Api.Models.EventItem", b =>
            {
                b.HasOne("TicketFlow.Api.Models.EventCategory", "Category")
                    .WithMany()
                    .HasForeignKey("CategoryId")
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired();
                b.Navigation("Category");
            });

            modelBuilder.Entity("TicketFlow.Api.Models.Order", b =>
            {
                b.HasOne("TicketFlow.Api.Models.EventItem", "EventItem")
                    .WithMany()
                    .HasForeignKey("EventItemId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
                b.Navigation("EventItem");
            });
        }
    }
}
