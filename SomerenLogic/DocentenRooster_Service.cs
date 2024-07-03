using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SomerenModel;
using SomerenDAL;

namespace SomerenLogic
{
    public class DocentenRooster_Service
    {

        DocentenRooster_DAO docentenRooster_DAO = new DocentenRooster_DAO();


        public List<DocentRooster> GetDocenten()
        {
            try
            {
                List<DocentRooster> getDocent = docentenRooster_DAO.Db_Get_All_Docents();
                return getDocent;
            }
            catch (Exception)
            {
                // something went wrong connecting to the database, so we will add a fake student to the list to make sure the rest of the application continues working!
                List<DocentRooster> docentRooster = new List<DocentRooster>();
                DocentRooster a = new DocentRooster();
                a.Mentor_id = 1;
                a.Activity_id = 69;


                DocentRooster b = new DocentRooster();
                b.Mentor_id = 402;
                a.Activity_id = 69;

                docentRooster.Add(b);
                return docentRooster;
                throw new Exception("Someren couldn't connect to the database");
            }


        }
    }
}
