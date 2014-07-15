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
                new User() {Name="Sasi", Age="45"},
                new User() {Name="Hummus", Age="33"},
                new User() {Name="Linda", Age="21"},
                new User() {Name="Hushi", Age="28"}
            };

            context.Users.AddRange(users);
            context.SaveChanges();
        }
    }
}
