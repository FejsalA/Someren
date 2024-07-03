using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SomerenModel;

namespace SomerenDAL
{
    public class DrankVoorraad_DAO : Base
    {
        public List<Drink> Db_Get_DrankVoorraad()
        {
            string query = $"SELECT Drinks.drink_id, Drinks.drink_name, Drinks.drink_price, Drinks.drink_quantity FROM Drinks ORDER BY Drinks.drink_quantity DESC, Drinks.drink_price";
            SqlParameter[] sqlParameters = new SqlParameter[0];
            return ReadVoorraad(ExecuteSelectQuery(query, sqlParameters));
        }

        public List<Drink> ReadVoorraad(DataTable dataTable)
        {
            List<Drink> vooraadList = new List<Drink>();

            foreach (DataRow dataRow in dataTable.Rows)
            {
                Drink drinks = new Drink();
                {
                    drinks.ID = (int)dataRow["drink_id"];
                    drinks.Name = (String)dataRow["drink_name"].ToString();
                    drinks.Price = (int)dataRow["drink_price"];
                    drinks.Quantity = (int)dataRow["drink_quantity"];
                }
                vooraadList.Add(drinks);
            }
            return vooraadList;
        }
    }
}
