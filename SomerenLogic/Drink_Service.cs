using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SomerenModel;
using SomerenDAL;

namespace SomerenLogic
{
    public class Drink_Service
    {
        Drink_DAO drink_DAO = new Drink_DAO();

        public List<Drink> GetDrinks()
        {
            try
            {
                List<Drink> drinks = drink_DAO.Db_Get_All_Drinks();
                return drinks;
            }
            catch (Exception)
            {
                List<Drink> drinkstest = new List<Drink>();
                Drink a = new Drink();
                a.ID = 1;
                a.Name = "Een heerlijk watertje";
                a.Price = 65;
                a.Tax = 21;
                a.Quantity = 1000;
                drinkstest.Add(a);

                Drink b = new Drink();
                a.ID = 2;
                a.Name = "Slootwater";
                a.Price = 5;
                a.Tax = 9;
                a.Quantity = 25;
                drinkstest.Add(b);
                return drinkstest;
                throw new Exception("Someren couldn't connect to the database");
            }
        }
    }
}
