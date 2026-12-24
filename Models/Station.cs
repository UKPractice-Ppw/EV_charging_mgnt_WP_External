using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WP_Ext_015.Models;

namespace WP_Ext_015.Models
{
    public class Station
    {
        public int station_id { get; set; }

        [Required(ErrorMessage = "Station name is required.")]
        [Display(Name = "Station Name")]
        public string station_name { get; set; }

        [Required(ErrorMessage = "Please select a category.")]
        [Display(Name = "Category")]
        public int cat_id { get; set; }

        [Required(ErrorMessage = "Rate per unit is required.")]
        [Range(1, 500, ErrorMessage = "Rate must be between 1 and 500.")]
        [Display(Name = "Rate Per Unit")]
        public int rate_per_unit { get; set; }

        // Display property from INNER JOIN
        [Display(Name = "Category Type")]
        public string cat_type { get; set; }

        // Dropdown helper
        public IEnumerable<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
    }
}