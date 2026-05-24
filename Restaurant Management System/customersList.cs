using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;

namespace Restaurant_Management_System
{
    internal class customersList
    {
        string connection = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\zenos\Documents\RestaurantSystem.mdf;Integrated Security=True;Connect Timeout=30";

        public int Id { set; get; }
        public string customerId { set; get; }
        public string productids { set; get; }
        public string quantities { set; get; }
        public string prices { set; get; }
        public string totalPrice { set; get; }
        public string dataOrder { set; get; }

        public List<customersList> customerListData()
        {
            List<customersList> listData = new List<customersList>();

            using (SqlConnection connect = new SqlConnection(connection))
            {
                connect.Open();

                string selectData = "SELECT * FROM orders";

                using (SqlCommand cmd = new SqlCommand(selectData, connect))
                {
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        customersList cData = new customersList();

                        cData.Id = (int)reader["Id"];
                        cData.customerId = reader["customerid"].ToString();
                        cData.productids = reader["productids"].ToString();
                        cData.quantities = reader["quantities"].ToString();
                        cData.prices = reader["prices"].ToString();
                        cData.totalPrice = reader["total"].ToString();
                        cData.dataOrder = ((DateTime)reader["data_order"]).ToString("dd-MM-yyyy");

                        listData.Add(cData);
                    }
                }
            }

            return listData;
        }

        public List<customersList> todaysSalesCustomerListData()
        {
            List<customersList> listData = new List<customersList>();

            using (SqlConnection connect = new SqlConnection(connection))
            {
                connect.Open();

                string selectData = "SELECT * FROM orders WHERE data_order = @date";

                using (SqlCommand cmd = new SqlCommand(selectData, connect))
                {
                    DateTime today = DateTime.Now;
                    string getToday = today.ToString("yyyy-MM-dd");

                    cmd.Parameters.AddWithValue("@date", getToday);

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        customersList cData = new customersList();

                        cData.Id = (int)reader["Id"];
                        cData.customerId = reader["customerid"].ToString();
                        cData.productids = reader["productids"].ToString();
                        cData.quantities = reader["quantities"].ToString();
                        cData.prices = reader["prices"].ToString();
                        cData.totalPrice = reader["total"].ToString();
                        cData.dataOrder = ((DateTime)reader["data_order"]).ToString("dd-MM-yyyy");

                        listData.Add(cData);
                    }
                }
            }

            return listData;
        }

    }
}
