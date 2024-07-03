using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using SomerenModel;

namespace SomerenDAL
{
    public class Begeleider_DAO : Base
    {
        public void AddBegeleider(int begeleider, int teacherid)
        {
            string query = "UPDATE Teachers SET teacher_begeleider = (@updatebegeleider) WHERE teacher_id = (@updateteacherid)";
            SqlParameter[] Update =
            {
                new SqlParameter("@updatebegeleider", begeleider),
                new SqlParameter("@updateteacherid", teacherid)
            };
            ExecuteEditQuery(query, Update);
        }

        public void DeleteBegeleider(int begeleider, int teacherid)
        {
            string query = "UPDATE Teachers SET teacher_begeleider = (@deletebegeleider) WHERE teacher_id = (@deleteteacherid)";
            SqlParameter[] Delete =
            {
                new SqlParameter("@deletebegeleider", begeleider),
                new SqlParameter("@deleteteacherid", teacherid)
            };
            ExecuteEditQuery(query, Delete);
        }
    }
}
