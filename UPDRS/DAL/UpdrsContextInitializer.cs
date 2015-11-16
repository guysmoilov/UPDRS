using System;
using System.Collections.Generic;
using System.Data.Entity;
using UPDRS.Model;

namespace UPDRS.DAL
{
    class UpdrsContextInitializer : IDatabaseInitializer<UpdrsContext>
    {
        void IDatabaseInitializer<UpdrsContext>.InitializeDatabase(UpdrsContext context)
        {
            if (context.Database.CreateIfNotExists())
            {
                Seed(context);
            }

            // Re-create the DB if it doesn't match the model
            try
            {
                if (!context.Database.CompatibleWithModel(true))
                {
                    context.Database.Delete();
                    context.Database.Create();
                    Seed(context);
                }
            }
            catch (Exception)
            {
                context.Database.Delete();
                context.Database.Create();
                Seed(context);
            }
        }

        protected void Seed(UpdrsContext context)
        {
            var users = new List<User>() 
            { 
                new User() {Name="Sasi", BirthDate=DateTime.Parse("05/11/1990")},
                new User() {Name="Hummus", BirthDate=DateTime.Parse("06/11/1990")},
                new User() {Name="Linda", BirthDate=DateTime.Parse("07/11/1990")},
                new User() {Name="Hushi", BirthDate=DateTime.Parse("08/11/1990")}
            };

            context.Users.AddRange(users);

            var sasi = users[0];
            var examSets = new List<ExamSet>()
            {
                new ExamSet() {User=sasi, ExamTime=new DateTime(2014, 6, 6)},
                new ExamSet() {User=sasi, ExamTime=new DateTime(2014, 7, 6)},
                new ExamSet() {User=sasi, ExamTime=new DateTime(2014, 8, 6)}
            };
            context.ExamSets.AddRange(examSets);

            var exams = new List<Exam>()
            {
                new Exam() {Grade=60, ExamSet=examSets[0], ExamType=ExamType.KinectSitStand, ExamDataFileName="N/A" },
                new Exam() {Grade=75, ExamSet=examSets[1], ExamType=ExamType.KinectSitStand, ExamDataFileName="N/A" },
                new Exam() {Grade=85, ExamSet=examSets[2], ExamType=ExamType.KinectSitStand, ExamDataFileName="N/A" },

                new Exam() {Grade=30, ExamSet=examSets[0], ExamType=ExamType.LeapTremorAtActivity, ExamDataFileName="N/A" },
                new Exam() {Grade=20, ExamSet=examSets[2], ExamType=ExamType.LeapTremorAtActivity, ExamDataFileName="N/A" },
            };
            context.Exams.AddRange(exams);

            context.SaveChanges();
        }
    }
}
