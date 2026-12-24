using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WP_Ext_015.Models
{
    public class Booking
    {
        public int booking_id { get; set; }
        public DateTime booking_date { get; set; }
        public int owner_id { get; set; }
        public int station_id { get; set; }
        public int units_consumed { get; set; }
        public string remarks { get; set; }
        public string owner_name { get; set; }
        public string station_name { get; set; }
        public IEnumerable<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Owners { get; set; } = new List<SelectListItem>();

    }
}