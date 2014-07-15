using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace UPDRS.Model
{
    public class User
    {
        public int ID { get; set; }
        public string Name { get; set; }

        //[DataType(DataType.Date)]
        //[DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        //public DateTime BirthDate { get; set; }
        public string Age { get; set; }

        #region Navigation

        public virtual ICollection<ExamSet> ExamSets { get; set; }

        #endregion
    }
}
