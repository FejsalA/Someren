using System;
using System.Collections.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Collections.ObjectModel;
using SomerenModel;

namespace SomerenDAL
{
    public class OmzetRaportage_DAO : Base
    {
        public List<Omzetraportage> Db_Read_Orders(string beginDatum, string Eindatum)
        {
            string query = $"SELECT Drinkorder.student_id, Drinkorder.drink_id FROM dbo.Drinkorder WHERE date_order BETWEEN '{beginDatum}' AND '{Eindatum}';";
            SqlParameter[] sqlParameters = new SqlParameter[0];
            return ReadDrinkOrderTables(ExecuteSelectQuery(query, sqlParameters));
        }
        private List<Omzetraportage> ReadDrinkOrderTables(DataTable dataTable)
        {
            List<Omzetraportage> omzetRaportage = new List<Omzetraportage>();

            foreach (DataRow dataRow in dataTable.Rows)
            {
                Omzetraportage orderInformation = new Omzetraportage();
                {
                    orderInformation.StudentId = (int)dataRow["student_id"];
                    orderInformation.DrinkId = (int)dataRow["drink_id"];
                }
                omzetRaportage.Add(orderInformation);
            }

            return omzetRaportage;
        }
    }
}
