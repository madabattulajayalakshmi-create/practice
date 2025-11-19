using Microsoft.EntityFrameworkCore;
using MyApp.Core.Entities;

namespace MyApp.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext()
        {

        }

        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<EmployeeEntity> Employees{ get; set; }
        public DbSet<EmployeeLeaveEntity> EmployeeLeaves { get; set; }
        public DbSet<Sample> Samples => Set<Sample>();
        public DbSet<SampleVersion> SampleVersions => Set<SampleVersion>();
        public DbSet<Company> Companies { get; set; }
        public DbSet<Manager> Managers { get; set; }


        public DbSet<EmailTemplate> EmailTemplates { get; set; }
        public DbSet<EmailTemplateVersion> EmailTemplateVersions { get; set; }
        public DbSet<EmailMessage> EmailMessages { get; set; }
        public DbSet<EmailAttribute> EmailAttributes { get; set; }
        public DbSet<EmailReadReceipt> EmailReadReceipts { get; set; }
        public DbSet<Attachment> Attachments { get; set; }
        public DbSet<EmailArchive> EmailArchives { get; set; }
        public object EmailAttachment { get; internal set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Employee-Leave relationship
            modelBuilder.Entity<EmployeeEntity>()
                .HasMany(e => e.Leaves)
                .WithOne(l => l.Employee)
                .HasForeignKey(l => l.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Store enums as strings instead of ints
            modelBuilder.Entity<EmployeeEntity>()
                .Property(e => e.Status)
                .HasConversion<string>();

            modelBuilder.Entity<EmployeeLeaveEntity>()
                .Property(l => l.LeaveType)
                .HasConversion<string>();


            modelBuilder.Entity<EmployeeLeaveEntity>()
                .Property(l => l.Status)
                .HasConversion<string>();
            modelBuilder.Entity<EmailTemplate>()
         .HasMany(t => t.Versions)
         .WithOne(v => v.Template)
         .HasForeignKey(v => v.TemplateId);


            // Email 
            modelBuilder.Entity<EmailMessage>()
                .HasMany(e => e.Attributes)
                .WithOne(a => a.EmailMessage)
                .HasForeignKey(a => a.EmailMessageId);

            modelBuilder.Entity<EmailMessage>()
                .HasMany(e => e.ReadReceipts)
                .WithOne(r => r.EmailMessage)
                .HasForeignKey(r => r.EmailMessageId);

            modelBuilder.Entity<EmailMessage>()
                .HasMany(e => e.Attachments)
                .WithOne(a => a.EmailMessage)
                .HasForeignKey(a => a.EmailMessageId);

            modelBuilder.Entity<EmailArchive>()
                .HasOne(a => a.EmailMessage)
                .WithMany()
                .HasForeignKey(a => a.EmailMessageId);

            modelBuilder.Entity<EmailMessage>()
    .HasOne(e => e.Template)
    .WithMany()
    .HasForeignKey(e => e.TemplateId)
    .OnDelete(DeleteBehavior.SetNull); // Or Restrict/Cascade based on your needs



            modelBuilder.Entity<Sample>()
            .HasMany(s => s.Versions)
            .WithOne(v => v.Sample)
            .HasForeignKey(v => v.SampleId);


            // Company configuration
            modelBuilder.Entity<Company>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Name)
                      .IsRequired()
                      .HasMaxLength(100);
            });

            // Manager configuration
            modelBuilder.Entity<Manager>(entity =>
            {
                entity.HasKey(m => m.Id);
                entity.Property(m => m.FullName)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(m => m.Role)
                      .HasConversion<string>() // Store enum as string
                      .IsRequired();

                entity.HasOne(m => m.Company)
                      .WithMany(c => c.Managers)
                      .HasForeignKey(m => m.CompanyId)
                      .OnDelete(DeleteBehavior.Cascade);
            });


        }


    }
}
