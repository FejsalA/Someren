using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using SomerenModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace SomerenDAL
{
    public class ActivityList_DAO : Base
    {
        public List<Activity> Db_Get_AllActivities()
        {
            string query = "SELECT activity_id, activity_name, activity_description, activity_studentCount, activity_mentorCount FROM dbo.Activity";
            SqlParameter[] sqlParameters = new SqlParameter[0];
            return ReadActivityTable(ExecuteSelectQuery(query, sqlParameters));
        }

        private List<Activity> ReadActivityTable(DataTable dataTable)
        {
            List<Activity> ActivityList = new List<Activity>();

            foreach (DataRow dataRow in dataTable.Rows)
            {
                Activity activity = new Activity();
                {
                    activity.ID = (int)dataRow["activity_id"];
                    activity.Name = (String)dataRow["activity_name"].ToString();
                    activity.Description = (String)dataRow["activity_description"].ToString();
                    activity.StudentCount = (int)dataRow["activity_studentCount"];
                    activity.MentorCount = (int)dataRow["activity_mentorCount"];
                }
                ActivityList.Add(activity);
            }
            return ActivityList;
        }

        public void AddActivity(int activity_id, string activity_name, string activity_description, int activity_studentCount, int activity_mentorCount)
        {
            string query = $"INSERT INTO dbo.Activity (id, 'name', description, studentCount, mentorCount) VALUES (@act_id, @act_name, @act_desc, @stu_Count, @men_Count)";
            SqlParameter[] Add =
            {
                new SqlParameter("@act_id", activity_id),
                new SqlParameter("@act_name", activity_name),
                new SqlParameter("@act_desc", activity_description),
                new SqlParameter("@stu_Count", activity_studentCount),
                new SqlParameter("@men_Count", activity_mentorCount)
            };
            ExecuteEditQuery(query, Add);
        }

        public void DeleteActivity()
        {
            string query = "DELETE FROM Activity WHERE Activity.activity_id='' ";
            SqlParameter[] Delete =
            {

            };
            ExecuteEditQuery(query, Delete);
        }
    }
}
