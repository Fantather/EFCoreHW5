using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using HW5.Models;

namespace HW5
{
    public class AcademyContext : DbContext
    {
        public DbSet<Curator> Curators { get; set; }
        public DbSet<Faculty> Faculties { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<GroupCurator> GroupsCurators { get; set; }
        public DbSet<GroupLecture> GroupsLectures { get; set; }
        public DbSet<GroupStudent> GroupsStudents { get; set; }
        public DbSet<Lecture> Lectures { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Teacher> Teachers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=AcademyExamDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Curator>(entity =>
            {
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Surname).IsRequired();
            });

            modelBuilder.Entity<Faculty>(entity =>
            {
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.HasIndex(e => e.Name).IsUnique();
                entity.ToTable("Faculties", t => t.HasCheckConstraint("CK_Faculty_Name", "LEN(Name) > 0"));
            });

            modelBuilder.Entity<Department>(entity =>
            {
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Financing).HasColumnType("money");
                entity.ToTable("Departments", t => t.HasCheckConstraint("CK_Department_Name", "LEN(Name) > 0"));
            });

            modelBuilder.Entity<Group>(entity =>
            {
                entity.Property(e => e.Name).IsRequired().HasMaxLength(10);
                entity.HasIndex(e => e.Name).IsUnique();
                entity.ToTable("Groups", t =>
                {
                    t.HasCheckConstraint("CK_Group_Name", "LEN(Name) > 0");
                    t.HasCheckConstraint("CK_Group_Year", "Year >= 1 AND Year <= 5");
                });
            });

            modelBuilder.Entity<Lecture>(entity =>
            {
                entity.Property(e => e.Date).HasColumnType("date");
                entity.ToTable("Lectures", t => t.HasCheckConstraint("CK_Lecture_Date", "[Date] <= GETDATE()"));
            });

            modelBuilder.Entity<Student>(entity =>
            {
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Surname).IsRequired();
                entity.ToTable("Students", t =>
                {
                    t.HasCheckConstraint("CK_Student_Name", "LEN(Name) > 0");
                    t.HasCheckConstraint("CK_Student_Surname", "LEN(Surname) > 0");
                    t.HasCheckConstraint("CK_Student_Rating", "Rating >= 0 AND Rating <= 5");
                });
            });

            modelBuilder.Entity<Subject>(entity =>
            {
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.HasIndex(e => e.Name).IsUnique();
                entity.ToTable("Subjects", t => t.HasCheckConstraint("CK_Subject_Name", "LEN(Name) > 0"));
            });

            modelBuilder.Entity<Teacher>(entity =>
            {
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Surname).IsRequired();
                entity.Property(e => e.Salary).HasColumnType("money");
                entity.Property(e => e.IsProfessor).HasDefaultValue(false);
                entity.ToTable("Teachers", t =>
                {
                    t.HasCheckConstraint("CK_Teacher_Name", "LEN(Name) > 0");
                    t.HasCheckConstraint("CK_Teacher_Surname", "LEN(Surname) > 0");
                    t.HasCheckConstraint("CK_Teacher_Salary", "Salary > 0");
                });
            });
        }
    }
}
