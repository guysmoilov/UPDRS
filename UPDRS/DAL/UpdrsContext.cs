using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using UPDRS.Model;

namespace UPDRS.DAL
{
    public class UpdrsContext : DbContext
    {
        public DbSet<Exam> Exams { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<ExamSet> ExamSets { get; set; }
    }
}
