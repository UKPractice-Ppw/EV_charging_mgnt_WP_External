using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace WP_Ext_015.Models
{
    public class DbHandler
    {
        private SqlConnection con;

        private void Connection()
        {
            string constr = ConfigurationManager.ConnectionStrings["dbcon"].ToString();
            con = new SqlConnection(constr);
        }

        public DataTable ddlQuery(string str)
        {
            Connection();
            SqlDataAdapter sda = new SqlDataAdapter(str, con);
            DataTable dt = new DataTable();
            con.Open();
            sda.Fill(dt);
            con.Close();
            return dt;
        }

        public List<Station> GetStations(int? cat_id, string station_name)
        {
            Connection();
            List<Station> list = new List<Station>();

            string qry = @"SELECT s.station_id, s.station_name, s.cat_id, c.cat_type, s.rate_per_unit
                           FROM tblStation s
                           INNER JOIN tblChargerCat c ON s.cat_id = c.cat_id
                           WHERE 1=1";

            SqlCommand cmd = new SqlCommand();

            if (cat_id.HasValue && cat_id.Value > 0)
            {
                qry += " AND s.cat_id = @cat_id";
                cmd.Parameters.AddWithValue("@cat_id", cat_id.Value);
            }

            if (!string.IsNullOrWhiteSpace(station_name))
            {
                qry += " AND s.station_name LIKE @station_name";
                cmd.Parameters.AddWithValue("@station_name", "%" + station_name.Trim() + "%");
            }

            cmd.CommandText = qry;
            cmd.Connection = con;

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            int no_of_records = 0;
            while (dr.Read())
            {
                no_of_records++;
                list.Add(new Station
                {
                    station_id = Convert.ToInt32(dr["station_id"]),
                    station_name = dr["station_name"].ToString(),
                    cat_id = Convert.ToInt32(dr["cat_id"]),
                    cat_type = dr["cat_type"].ToString(),
                    rate_per_unit = Convert.ToInt32(dr["rate_per_unit"])
                });
            }
            //Session['no_of_records'] = no_of_records;
            con.Close();
            return list;
        }

        public Station GetStationById(int id)
        {
            Connection();
            Station st = null;
            SqlCommand cmd = new SqlCommand("SELECT * FROM tblStation WHERE station_id = @id", con);
            cmd.Parameters.AddWithValue("@id", id);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                st = new Station
                {
                    station_id = Convert.ToInt32(dr["station_id"]),
                    station_name = dr["station_name"].ToString(),
                    cat_id = Convert.ToInt32(dr["cat_id"]),
                    rate_per_unit = Convert.ToInt32(dr["rate_per_unit"])
                };
            }
            con.Close();
            return st;
        }

        public bool UpdateStation(Station st)
        {
            Connection();
            string qry = @"UPDATE tblStation 
                           SET station_name = @stname, cat_id = @catid, rate_per_unit = @rpu
                           WHERE station_id = @station_id";

            SqlCommand cmd = new SqlCommand(qry, con);
            cmd.Parameters.AddWithValue("@stname", st.station_name);
            cmd.Parameters.AddWithValue("@catid", st.cat_id);
            cmd.Parameters.AddWithValue("@rpu", st.rate_per_unit);
            cmd.Parameters.AddWithValue("@station_id", st.station_id);

            con.Open();
            int i = cmd.ExecuteNonQuery();
            con.Close();
            return i >= 1;
        }
    }
}
