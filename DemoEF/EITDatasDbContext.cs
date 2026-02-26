using DemoEF.Entity;
using DemoEF.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoEF
{
    public class EITDatasDbContext : DbContext
    {
        public EITDatasDbContext() : base("name=EITDatas")
        {
        }

        public DbSet<PatientInfo> PatientInfos { get; set; }
        public DbSet<PatientDiagnosis> PatientDiagnosis { get; set; }
        public DbSet<PatientEventMarker> PatientEventMarkers { get; set; }
        public DbSet<PatientPeepReport> PatientPeepReports { get; set; }
        public DbSet<PatientTestParam> PatientTestParams { get; set; }
        public DbSet<PatientTrendReport> PatientTrendReports { get; set; }
        public DbSet<User> Users { get; set; }


        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // 移除复数化表名约定（使用我们在类上指定的表名）
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
            base.OnModelCreating(modelBuilder);
        }
    }
}
