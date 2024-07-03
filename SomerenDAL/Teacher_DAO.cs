using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using SomerenModel;

namespace SomerenDAL
{
    public class Teacher_DAO : Base
    {
        public List<Teacher> Db_Get_All_Teachers()
        {
            string query = "SELECT teacher_id, teacher_Firstname, teacher_Lastname, teacher_begeleider FROM Teachers";
            SqlParameter[] sqlParameters = new SqlParameter[0];
            return ReadTeacherTables(ExecuteSelectQuery(query, sqlParameters));
        }

        private List<Teacher> ReadTeacherTables(DataTable dataTable)
        {
            List<Teacher> teachers = new List<Teacher>();
            
            foreach (DataRow dataRow in dataTable.Rows)
            {
                Teacher teacher = new Teacher();
                {
                    teacher.Number = (int)dataRow["teacher_id"];
                    teacher.Firstname = (String)(dataRow["teacher_Firstname"].ToString());
                    teacher.Lastname = (String)(dataRow["teacher_Lastname"].ToString());
                    teacher.Begeleider = (bool)dataRow["teacher_begeleider"];
                }
                teachers.Add(teacher);
            }
            return teachers;
        }
    }
}
