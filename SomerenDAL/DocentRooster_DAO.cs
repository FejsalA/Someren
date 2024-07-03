using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using SomerenModel;

namespace SomerenDAL
{
    public class DocentenRooster_DAO : Base
    {
        public List<DocentRooster> Db_Get_All_Docents()
        {
            string query = "SELECT activity_id, mentor_id, activity_date, start_time, end_time FROM Schedule";
            SqlParameter[] sqlParameters = new SqlParameter[0];
            return ReadDocentRooster(ExecuteSelectQuery(query, sqlParameters));
        }



        private List<DocentRooster> ReadDocentRooster(DataTable dataTable)
        {
            List<DocentRooster> readDocent = new List<DocentRooster>();

            foreach (DataRow dataRow in dataTable.Rows)
            {
                DocentRooster docentenID = new DocentRooster();
                {
                    docentenID.Activity_id = (int)dataRow["activity_id"];
                    docentenID.Mentor_id = (int)dataRow["mentor_id"];
                }
                readDocent.Add(docentenID);
            }
            return readDocent;
        }
    }
}


