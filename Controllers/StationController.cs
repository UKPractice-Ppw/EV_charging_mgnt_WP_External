using System.Collections.Generic;
using System.Data;
using System.Web.Mvc;
using WP_Ext_015.Models;

namespace EVStationMgnt.Controllers
{
    public class StationController : Controller
    {
        DbHandler db = new DbHandler();

        private List<SelectListItem> GetCategoryList()
        {
            List<SelectListItem> list = new List<SelectListItem>();
            DataTable dt = db.ddlQuery("SELECT cat_id, cat_type FROM tblChargerCat");
            foreach (DataRow dr in dt.Rows)
            {
                list.Add(new SelectListItem
                {
                    Value = dr["cat_id"].ToString(),
                    Text = dr["cat_type"].ToString()
                });
            }
            return list;
        }

        // GET
        public ActionResult Index(int? cat_id, string station_name)
        {
            ViewBag.CatList = GetCategoryList();
            ViewBag.SelectedCatId = cat_id;
            ViewBag.SearchName = station_name;

            List<Station> stations = db.GetStations(cat_id, station_name);
            ViewBag.TotalRecords = stations.Count;

            return View(stations);
        }

        // GET: Station/Edit/5
        public ActionResult Edit(int id)
        {
            Station st = db.GetStationById(id);
            if (st == null)
                return HttpNotFound();

            st.Categories = GetCategoryList();
            return View(st);
        }

        // POST: Station/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Station st)
        {
            if (ModelState.IsValid)
            {
                st.station_id = id;
                if (db.UpdateStation(st))
                {
                    return RedirectToAction("Index");
                }
            }

            st.Categories = GetCategoryList();
            return View(st);
        }
    }
}

