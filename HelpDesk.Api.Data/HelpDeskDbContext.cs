using HelpDesk.Api.Data.Configuration;
using HelpDesk.Api.Data.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;

namespace HelpDesk.Api.Data
{
	public class HelpDeskDbContext : IdentityDbContext<User>
	{
		public HelpDeskDbContext(DbContextOptions options) : base(options)
		{

		}


		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
			modelBuilder.ApplyConfiguration(new RoleConfiguration());
		}

		public Microsoft.EntityFrameworkCore.DbSet<Applicant> Applicants { get; set; }
	}
}

//dotnet tool install --global dotnet-ef
//dotnet tool update --global dotnet-ef
//dotnet add package Microsoft.EntityFrameworkCore.Design

//dotnet ef database drop --startup-project HelpDesk.Api.UI --project HelpDesk.Api.Data -f -v

//dotnet ef migrations add ApplicantTable2 --startup-project HelpDesk.Api.UI --project HelpDesk.Api.Data --context HelpDesk.Api.Data.HelpDeskDbContext --output-dir /HelpDesk.Api.Data/Migrations
//dotnet ef database update --startup-project HelpDesk.Api.UI --project HelpDesk.Api.Data --context HelpDesk.Api.Data.HelpDeskDbContext

//Add-Migration initial
//update-database