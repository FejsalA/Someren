using SomerenDAL;
using SomerenModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SomerenLogic
{
    public class ActivityList_Service
    {
        ActivityList_DAO ActivityList_DAO = new ActivityList_DAO();

        public List<Activity> GetActivities()
        {
            try
            {
                List<Activity> ActivityList = ActivityList_DAO.Db_Get_AllActivities();
                return ActivityList;
            }
            catch (Exception)
            {
                List<Activity> catchList = new List<Activity>();
                Activity catchActivity1 = new Activity();
                catchActivity1.ID = 1;
                catchActivity1.Name = "Programming";
                catchActivity1.Description = "Fixing connection / database bugs";
                catchActivity1.StudentCount = 1;
                catchActivity1.MentorCount = 0;
                catchList.Add(catchActivity1);

                return catchList;
                //throw new Exception("Someren couldn't retrieve info");
            }
        }

        public void AddActivity(string ID, string Name, string Description, string studentCount, string mentorCount)
        {
            //(int)ID + studentCount + mentorCount
            int activityID = int.Parse(ID);
            int activityStudentCount = int.Parse(studentCount);
            int activityMentorCount = int.Parse(mentorCount);

            if (String.IsNullOrEmpty(Description))
            {
                MessageBox.Show("Description is empty!");
            }
            else
            {
                ActivityList_DAO.AddActivity(activityID, Name, Description, activityStudentCount, activityMentorCount);
            }
        }
    }
}
