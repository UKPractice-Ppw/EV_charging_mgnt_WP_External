using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Policy;
using System.Web;

namespace WP_Ext_015.Models
{
    public class Owner
    {
        public int owner_id { get; set; }
        public string owner_name { get; set; }
        public string email { get; set; }
        public string user_password { get; set; }
    }
}