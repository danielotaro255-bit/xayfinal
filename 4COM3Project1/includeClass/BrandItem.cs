using _4COM3Project1.connect_database;
using _4COM3Project1.connect_database;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace _4COM3Project1.includeClass
{
    public class BrandItem
    {
        Connection_db con = new Connection_db();
        SqlCommand command;
        SqlDataReader reader;

        // Method to get all brand name
        public List<string> GetName()
        {
            List<string> brandName = new List<string>();
            string sql = "SELECT brand_name FROM brand ORDER BY brand_name";

            try
            {
                con.connectdb.Open();
                command = new SqlCommand(sql, con.connectdb);
                reader = command.ExecuteReader();

                while (reader.Read())
                {
                    brandName.Add(reader["brand_name"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.connectdb.Close();
            }

            return brandName;
        }

        // Method to get id by name
        public string GetId(string brandName)
        {
            string brandId = "";
            string sql = "SELECT brand_id FROM brand WHERE brand_name = @name";

            try
            {
                con.connectdb.Open();
                command = new SqlCommand(sql, con.connectdb);
                command.Parameters.AddWithValue("@name", brandName);

                reader = command.ExecuteReader();

                if (reader.Read())
                {
                    brandId = reader["brand_id"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.connectdb.Close();
            }

            return brandId;
        }
    }
}
