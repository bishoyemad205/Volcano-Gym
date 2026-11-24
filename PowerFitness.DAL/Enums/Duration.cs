using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Enums
{
    public enum Duration
    {
        [Display(Name = "60 Minutes")]
        Minutes60 = 0,

        [Display(Name = "90 Minutes")]
        Minutes90 = 1,

        [Display(Name = "120 Minutes")]
        Minutes120 = 2


    }
}
