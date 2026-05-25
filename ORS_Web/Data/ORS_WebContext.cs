using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ORS_Web.Models;

namespace ORS_Web.Data
{
    public class ORS_WebContext : DbContext
    {
        public ORS_WebContext (DbContextOptions<ORS_WebContext> options)
            : base(options)
        {
        }

        public DbSet<ORS_Web.Models.LOAApplication> LOAApplication { get; set; } = default!;
        public DbSet<ORS_Web.Models.CargoLabel> CargoLabel { get; set; } = default!;
        public DbSet<ORS_Web.Models.InvoicePacking> InvoicePacking { get; set; } = default!;
        public DbSet<ORS_Web.Models.AllFileLinks> AllFileLinks { get; set; } = default!;
        public DbSet<ORS_Web.Models.UploadFileCargo> UploadFileCargo { get; set; } = default!;
        public DbSet<ORS_Web.Models.OtherFiles> OtherFiles { get; set; } = default!;
        public DbSet<ORS_Web.Models.ChecklistUploads> ChecklistUploads { get; set; } = default!;
    }
}
