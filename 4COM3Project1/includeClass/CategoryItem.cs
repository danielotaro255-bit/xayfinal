using _4COM3Project1.connect_database;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace _4COM3Project1.includeClass
{
    class CategoryItem
    {
        Connection_db con = new Connection_db();
        SqlCommand command;
        SqlDataReader reader;

        // Method to get all category name
        public List<string> GetName()
        {
            List<string> categoryName = new List<string>();
            string sql = "SELECT category_name FROM category ORDER BY category_name";

            try
            {
                con.connectdb.Open();
                command = new SqlCommand(sql, con.connectdb);
                reader = command.ExecuteReader();

                while (reader.Read())
                {
                    categoryName.Add(reader["category_name"].ToString());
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

            return categoryName;
        }

        // Method to get id by name
        public string GetId(string categoryName)
        {
            string categoryId = "";
            string sql = "SELECT category_id FROM category WHERE category_name = @name";

            try
            {
                con.connectdb.Open();
                command = new SqlCommand(sql, con.connectdb);
                command.Parameters.AddWithValue("@name", categoryName);

                reader = command.ExecuteReader();

                if (reader.Read())
                {
                    categoryId = reader["category_id"].ToString();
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

            return categoryId;
        }
    }
}
