using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HW03_u24657418.Models
{
    public class MaintainViewModel
    {

        public IEnumerable<staffs> staffList { get; set; }
        public IEnumerable<customers> customerList { get; set; }

    }
}