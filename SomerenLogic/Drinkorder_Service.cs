using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SomerenModel;
using SomerenDAL;


namespace SomerenLogic
{
    public class Drinkorder_Service
    {
        Drinkorder_DAO Drinkorder_DAO = new Drinkorder_DAO();

        public void WriteOrder(int studentid, string drinkname, int drinkid)
        {
            Drinkorder_DAO.Db_Write_Drink_Order(studentid, drinkname, drinkid);
        }
    }
}
