using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SomerenModel;
using SomerenDAL;

namespace SomerenLogic
{
    public class Begeleider_Service
    {
        Begeleider_DAO Begeleider_DAO = new Begeleider_DAO();

        public void UpdateBegeleider(int Begeleider, int teacherid)
        {
            Begeleider_DAO.AddBegeleider(Begeleider, teacherid);
        }

        public void DeleteBegeleider(int Begeleider, int teacherid)
        {
            Begeleider_DAO.DeleteBegeleider(Begeleider, teacherid);
        }
    }
}
