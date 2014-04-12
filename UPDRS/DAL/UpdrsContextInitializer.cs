using System;
using System.Collections.Generic;
using System.Data.Entity;
using UPDRS.Model;

namespace UPDRS.DAL
{
    class UpdrsContextInitializer : CreateDatabaseIfNotExists<UpdrsContext>
    {
        protected override void Seed(UpdrsContext context)
        {
            var users = new List<User>() 
            { 
                new User() {ID=1, Name="Sasi", BirthDate=DateTime.Parse("05/11/1990")},
                new User() {ID=2, Name="Hummus", BirthDate=DateTime.Parse("06/11/1990")},
                new User() {ID=3, Name="Linda", BirthDate=DateTime.Parse("07/11/1990")},
                new User() {ID=4, Name="Hushi", BirthDate=DateTime.Parse("08/11/1990")}
            };

            context.Users.AddRange(users);

            base.Seed(context);
        }
    }
}
