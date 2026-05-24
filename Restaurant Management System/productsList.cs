using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace Restaurant_Management_System
{
    internal class productsList
    {
        string connection = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\zenos\Documents\RestaurantSystem.mdf;Integrated Security=True;Connect Timeout=30";

        public int ID { get; set; }
        public string ProductId { set; get; }
        public string ProductName { set; get; }
        public string Category { set; get; }
        public string stock { set; get; }
        public string price { set; get; }
        public string status { set; get; }
        public string image { set; get; }
        public string DateInsert { set; get; }
        public string DateUpdate { set; get; }

        public List<productsList> productsListsData()
        {
            List<productsList> listData = new List<productsList>();
            using (SqlConnection connect = new SqlConnection(connection))
            {
                connect.Open();

                string selectData = "SELECT * FROM products";

                using (SqlCommand cmd = new SqlCommand(selectData, connect))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    
                    while (reader.Read())
                    {
                        productsList plist = new productsList();
                        plist.ID = (int)reader["id"];
                        plist.ProductId = reader["productid"].ToString();
                        plist.ProductName = reader["productname"].ToString();
                        plist.Category = reader["category"].ToString();
                        plist.stock = reader["stock"].ToString();
                        plist.price = reader["price"].ToString();
                        plist.status = reader["status"].ToString();
                        plist.image = reader["image"].ToString();
                        plist.DateInsert = ((DateTime)reader["date_insert"]).ToString("dd-MM-yyyy");
                        plist.DateUpdate = reader["date_update"] == DBNull.Value ? null : ((DateTime)reader["date_update"]).ToString("dd-MM-yyyy");

                        listData.Add(plist);
                    }
                }
            }
            return listData;
        }
    }
}