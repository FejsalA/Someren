using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using SomerenModel;

namespace SomerenDAL
{
    public class Drink_DAO : Base
    {
        public List<Drink> Db_Get_All_Drinks()
        {
            string query = "SELECT drink_id, drink_name, drink_price, drink_btw, drink_quantity FROM Drinks";
            SqlParameter[] sqlParameters = new SqlParameter[0];
            return ReadDrinkTables(ExecuteSelectQuery(query, sqlParameters));
        }

        public List<Drink> ReadDrinkTables(DataTable dataTable)
        {
            List<Drink> drinklist = new List<Drink>();

            foreach (DataRow dataRow in dataTable.Rows)
            {
                Drink drinks = new Drink();
                {
                    drinks.ID = (int)dataRow["drink_id"];
                    drinks.Name = (String)dataRow["drink_name"].ToString();
                    drinks.Price = (int)dataRow["drink_price"];
                    drinks.Tax = (int)dataRow["drink_btw"];
                    drinks.Quantity = (int)dataRow["drink_quantity"];
                }
                drinklist.Add(drinks);
            }
            return drinklist;
        }
    }
}
