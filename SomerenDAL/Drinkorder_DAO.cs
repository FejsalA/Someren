using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using SomerenModel;

namespace SomerenDAL
{
    public class Drinkorder_DAO : Base
    {
        public void Db_Write_Drink_Order(int studentid, string drinkname, int drinkid)
        {
            string query = $"INSERT INTO dbo.Drinkorder (student_id, drink_id, drink_name, date_order) VALUES (@student_id, @drink_id, @drink_name, @date_order) SELECT SCOPE_IDENTITY()";

            SqlParameter[] Writedata = { 
               new SqlParameter("@student_id", studentid),
               new SqlParameter("@drink_id", drinkid),
               new SqlParameter("@drink_name", drinkname),
               new SqlParameter("@date_order", DateTime.Now),
            };
            ExecuteSelectQuery(query, Writedata);
        }
    }
}
