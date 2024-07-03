using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SomerenModel;
using SomerenDAL;


namespace SomerenLogic
{
    public class Omzetraportage_Service
    {
        OmzetRaportage_DAO OmzetRaportage_DAO = new OmzetRaportage_DAO();

        //       public void ReadOrders(string beginDatum, string eindDatum)
        //       {
        //          //Drinkorder_DAO.Db_Write_Drink_Order(studentid, drinkname);
        //         OmzetRaportage_DAO.Db_Read_Orders(beginDatum, eindDatum);
        //    }
        public List<Omzetraportage> getInformation(string beginDatum, string eindDatum)
        {
            try
            {
                List<Omzetraportage> omzetRaportage = OmzetRaportage_DAO.Db_Read_Orders(beginDatum, eindDatum);
                return omzetRaportage;
            }
            catch (Exception)
            {
                // something went wrong connecting to the database, so we will add a fake room to the list to make sure the rest of the application continues working!
                List<Omzetraportage> orderInformation = new List<Omzetraportage>();
                Omzetraportage a = new Omzetraportage();
                a.StudentId = 400;
                a.DrinkId = 1;
                orderInformation.Add(a);

                return orderInformation;
                throw new Exception("Someren couldn't connect to the database");
            }

        }
    }
}
