using SomerenModel;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using SomerenLogic;

namespace SomerenUI
{
    public partial class SomerenUI : Form
    {
        public SomerenUI()
        {
            InitializeComponent();
        }

        private void SomerenUI_Load(object sender, EventArgs e)
        {
            showPanel("Dashboard");
        }

        private void showPanel(string panelName)
        {
            if (panelName == "Dashboard")
            {
                // hide all other panels
                HideAll();

                // show dashboard
                pnl_Dashboard.Show();
                img_Dashboard.Show();
            }
            else if (panelName == "Students")
            {
                // hide all other panels
                HideAll();

                // show students
                pnl_Students.Show();

                // fill the students listview within the students panel with a list of students
                SomerenLogic.Student_Service studService = new SomerenLogic.Student_Service();
                List<Student> studentList = studService.GetStudents();

                // clear the listview before filling it again
                listViewStudents.Clear();

                // adds colums needed for View Type "View.Details" and adds the items to it.
                listViewStudents.Columns.Add("ID", 60, HorizontalAlignment.Left);
                listViewStudents.Columns.Add("Name", 120, HorizontalAlignment.Left);

                foreach (SomerenModel.Student s in studentList)
                {
                    ListViewItem li = new ListViewItem(s.Number.ToString());
                    li.SubItems.Add(s.Name);
                    listViewStudents.Items.Add(li);
                }
            }
            else if (panelName == "Teachers")
            {
                // hide all other panels
                HideAll();

                // show panel teachers 
                pnl_Teachers.Show();

                // fill the listview with the teacher panel 
                SomerenLogic.Teacher_Service teacherService = new SomerenLogic.Teacher_Service();
                List<Teacher> TeacherList = teacherService.GetTeachers();

                // clear listview field before filling
                listViewTeachers.Clear();

                // add coloms to listview and items 
                listViewTeachers.Columns.Add("ID", 60);
                listViewTeachers.Columns.Add("Firstname", 60);
                listViewTeachers.Columns.Add("Lastname", 60);
                listViewTeachers.Columns.Add("Begeleider", 100);

                foreach (SomerenModel.Teacher teacher in TeacherList)
                {
                    ListViewItem li = new ListViewItem(teacher.Number.ToString());
                    li.SubItems.Add(teacher.Firstname);
                    li.SubItems.Add(teacher.Lastname);

                    if (teacher.Begeleider == true)
                    {
                        li.SubItems.Add("Begeleider");
                    }
                    else
                    {
                        li.SubItems.Add("Docent");
                    }
                    listViewTeachers.Items.Add(li);
                }
            }
            else if (panelName == "Rooms")
            {
                // hide all other panels
                HideAll();

                // show panel rooms
                pnl_Rooms.Show();
                // fill the listview with the room panel 
                SomerenLogic.Room_Service roomService = new SomerenLogic.Room_Service();
                List<Room> RoomList = roomService.GetRooms();

                // clear listview field before filling
                listViewRooms.Clear();

                // add coloms to listview and items 
                listViewRooms.Columns.Add("Room number", 100);
                listViewRooms.Columns.Add("Room capacity", 100);
                listViewRooms.Columns.Add("Room type", 100);

                foreach (SomerenModel.Room r in RoomList)
                {
                    ListViewItem li = new ListViewItem(r.Number.ToString());
                    li.SubItems.Add(r.Capacity.ToString());
                    if (r.Type == true)
                    {
                        li.SubItems.Add("Teacher");
                    }
                    else
                    {
                        li.SubItems.Add("Student");
                    }
                    listViewRooms.Items.Add(li);
                }
            }
            else if (panelName == "Kassa")
            {
                // hide all panels
                HideAll();

                // show kassa panel
                pnl_Kassa.Show();

                // fill studentlistview with all students
                SomerenLogic.Student_Service studentService = new SomerenLogic.Student_Service();
                List<Student> studentlist = studentService.GetStudents();

                // clear listview before filling
                listViewStudentsKassa.Clear();

                // add coloms to listview studentskassa
                listViewStudentsKassa.Columns.Add("ID", 60);
                listViewStudentsKassa.Columns.Add("Name", 100);

                foreach (SomerenModel.Student student in studentlist)
                {
                    ListViewItem li = new ListViewItem(student.Number.ToString());
                    li.SubItems.Add(student.Name);
                    listViewStudentsKassa.Items.Add(li);
                }

                // fill drinkslistview with all drinks
                SomerenLogic.Drink_Service drinkService = new SomerenLogic.Drink_Service();
                List<Drink> drinklist = drinkService.GetDrinks();

                // clear listview before filling
                listViewDrinksKassa.Clear();

                // add coloms to listview drinkkassa
                listViewDrinksKassa.Columns.Add("ID", 50);
                listViewDrinksKassa.Columns.Add("Name", 80);
                listViewDrinksKassa.Columns.Add("€ Price", 50);
                listViewDrinksKassa.Columns.Add("Tax %", 50);
                listViewDrinksKassa.Columns.Add("Quantity", 100);

                foreach (SomerenModel.Drink drink in drinklist)
                {
                    ListViewItem li = new ListViewItem(drink.ID.ToString());
                    li.SubItems.Add(drink.Name);
                    li.SubItems.Add(drink.Price.ToString());
                    li.SubItems.Add(drink.Tax.ToString());
                    li.SubItems.Add(drink.Quantity.ToString());
                    listViewDrinksKassa.Items.Add(li);
                }

                // fill combobox with student id's
                cb_Studentselect.Items.Add("642226");
                cb_Studentselect.Items.Add("672542");
                cb_Studentselect.Items.Add("674255");
                cb_Studentselect.Items.Add("581934");
            }
            else if (panelName == "Omzet_Raportage")
            {

                HideAll();

                pnl_OmzetRaportage.Show();

                monthCalendarBeginDatum.MaxSelectionCount = 1;
                monthCalendarEindDatum.MaxSelectionCount = 1;

            }
            else if (panelName == "Begeleiders")
            {
                // hide all panels
                HideAll();

                // show kassa panel
                pnl_Begeleiders.Show();

                // fill the listview with the teacher panel 
                SomerenLogic.Teacher_Service teacherService = new SomerenLogic.Teacher_Service();
                List<Teacher> TeacherList = teacherService.GetTeachers();

                // clear listview field before filling
                listViewBegeleiders.Clear();

                // add coloms to listview and items 
                listViewBegeleiders.Columns.Add("ID", 60);
                listViewBegeleiders.Columns.Add("Firstname", 60);
                listViewBegeleiders.Columns.Add("Lastname", 60);
                listViewBegeleiders.Columns.Add("Begeleider", 100);

                foreach (SomerenModel.Teacher teacher in TeacherList)
                {
                    ListViewItem li = new ListViewItem(teacher.Number.ToString());
                    li.SubItems.Add(teacher.Firstname);
                    li.SubItems.Add(teacher.Lastname);

                    if (teacher.Begeleider == true)
                    {
                        li.SubItems.Add("Begeleider");
                    }
                    else
                    {
                        li.SubItems.Add("Docent");
                    }
                    listViewBegeleiders.Items.Add(li);
                }

                // clears combobox to prevent from duplicate teacher id list
                cb_AddBegeleiderid.Items.Clear();
                cb_DeleteBegeleiderid.Items.Clear();

                // fill ADDcombobox and DELETEcombobox with the teacherid's from the database
                foreach (SomerenModel.Teacher teacher in TeacherList)
                {
                    cb_AddBegeleiderid.Items.Add(teacher.Number);
                    cb_DeleteBegeleiderid.Items.Add(teacher.Number);
                }
            }

            else if (panelName == "Room_Order")
            {
                HideAll();

                pnl_RoomOrder.Show();

                listViewRoomOrder.Clear();
                flowLayoutPanel_RoomOrder.Controls.Clear();

                SomerenLogic.Teacher_Service teacherService = new SomerenLogic.Teacher_Service();
                List<Teacher> TeacherList = teacherService.GetTeachers();

                SomerenLogic.Student_Service studService = new SomerenLogic.Student_Service();
                List<Student> studentList = studService.GetStudents();


                List<string> AllTeacherNames = new List<string>();
                List<string> AllStudentNames = new List<string>();

                foreach (Teacher teacher in TeacherList)
                {

                    AllTeacherNames.Add(teacher.Firstname + " " + teacher.Lastname);


                }

                foreach (SomerenModel.Student s in studentList)
                {

                    AllStudentNames.Add(s.Name);

                }



                Button btnTeacher = new Button();

                btnTeacher.Size = new Size(150, 100);



                btnTeacher.Text = "Room 202\n\n" + string.Join("\n", AllTeacherNames);


                flowLayoutPanel_RoomOrder.Controls.Add(btnTeacher);







                Button btnStudent = new Button();

                btnStudent.Size = new Size(150, 100);



                btnStudent.Text = "Room 203\n\n" + string.Join("\n", AllStudentNames);


                flowLayoutPanel_RoomOrder.Controls.Add(btnStudent);



            }

            else if (panelName == "ActivityList")
            {
                HideAll();
                pnl_ActivityList.Show();
                listViewActivityList.Clear();

                listViewActivityList.FullRowSelect = true;

                listViewActivityList.Columns.Add("ID", 30);
                listViewActivityList.Columns.Add("Name", 90);
                listViewActivityList.Columns.Add("Student Count", 80);
                listViewActivityList.Columns.Add("Mentor Count", 80);
                listViewActivityList.Columns.Add("Description", -2);

                SomerenLogic.ActivityList_Service activityListService = new SomerenLogic.ActivityList_Service();
                List<Activity> activityList = activityListService.GetActivities();

                foreach (SomerenModel.Activity activity in activityList)
                {
                    ListViewItem li = new ListViewItem(activity.ID.ToString());
                    li.SubItems.Add(activity.Name);
                    li.SubItems.Add(activity.StudentCount.ToString());
                    li.SubItems.Add(activity.MentorCount.ToString());
                    li.SubItems.Add(activity.Description);
                    listViewActivityList.Items.Add(li);
                }
            }

            else if (panelName == "Voorraad")
            {
                HideAll();
                pnl_Voorraad.Show();
                listViewVoorraad.Clear();

                listViewVoorraad.Columns.Add("Drink ID", 60);
                listViewVoorraad.Columns.Add("Drink", 90);
                listViewVoorraad.Columns.Add("Price", 60, HorizontalAlignment.Right);
                listViewVoorraad.Columns.Add("Voorraad", 60);

                SomerenLogic.Voorraad_Service voorraadService = new SomerenLogic.Voorraad_Service();
                List<Drink> voorraadList = voorraadService.GetVoorraad();

                foreach (SomerenModel.Drink drink in voorraadList)
                {
                    ListViewItem li = new ListViewItem(drink.ID.ToString());
                    li.SubItems.Add(drink.Name);
                    li.SubItems.Add(drink.Price.ToString());
                    li.SubItems.Add(drink.Quantity.ToString());
                    listViewVoorraad.Items.Add(li);
                }
            }

            else if (panelName == "DocentRooster")
            {
                HideAll();

                pnl_OmzetRaportage.Show();
                pnl_docentRooster.Show();
                btn_Replace.Hide();

                SomerenLogic.Teacher_Service teacherService = new SomerenLogic.Teacher_Service();
                List<Teacher> TeacherList = teacherService.GetTeachers();

                // clear listview field before filling

                listViewShowDocenten.Clear();

                // add coloms to listview and items 
                listViewShowDocenten.Columns.Add("ID", 60);
                listViewShowDocenten.Columns.Add("Firstname", 60);
                listViewShowDocenten.Columns.Add("Lastname", 60);
                listViewShowDocenten.Columns.Add("Begeleider", 100);


                listViewChangeActivity.Columns.Add("Teacher ID", 60);
                listViewChangeActivity.Columns.Add("Firstname", 60);
                listViewChangeActivity.Columns.Add("Lastname", 60);
                listViewChangeActivity.Columns.Add("Activity Name", 80);
                listViewChangeActivity.Columns.Add("Activity Description", 100);
                listViewChangeActivity.Columns.Add("Mentor Count", 60);






                SomerenLogic.DocentenRooster_Service docentenservice = new SomerenLogic.DocentenRooster_Service();
                List<DocentRooster> docentRoosters = docentenservice.GetDocenten();

               foreach (SomerenModel.Teacher teacher in TeacherList)
                {
                    string li = teacher.Number.ToString();

                    cb_ShowTeacherID.Items.Add(li);



                } 

             

                foreach (SomerenModel.Teacher teacher in TeacherList)
                {
                    ListViewItem li = new ListViewItem(teacher.Number.ToString());
                    li.SubItems.Add(teacher.Firstname);
                    li.SubItems.Add(teacher.Lastname);

                    if (teacher.Begeleider == true)
                    {
                        li.SubItems.Add("Begeleider");
                    }
                    else
                    {
                        li.SubItems.Add("Docent");
                    }
                    listViewShowDocenten.Items.Add(li);
                }





            }



        }





        private void HideAll()
        {
            pnl_Dashboard.Hide();
            img_Dashboard.Hide();
            pnl_Students.Hide();
            pnl_Teachers.Hide();
            pnl_Kassa.Hide();
            pnl_Begeleiders.Hide();
            pnl_Rooms.Hide();
            pnl_RoomOrder.Hide();
            pnl_Voorraad.Hide();
            pnl_OmzetRaportage.Hide();
            pnl_ActivityList.Hide();
            pnl_docentRooster.Hide();
        }

        private void dashboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dashboardToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            showPanel("Dashboard");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void img_Dashboard_Click(object sender, EventArgs e)
        {
            MessageBox.Show("What happens in Someren, stays in Someren!");
        }

        private void studentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            showPanel("Students");
        }

        private void lecturersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            showPanel("Teachers");
        }

        private void listViewTeachers_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void kassaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            showPanel("Kassa");
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            //
        }

        private void btn_Addstudent_Click(object sender, EventArgs e)
        {
            string selectstudent = cb_Studentselect.SelectedItem.ToString();

            // shows user messagebox 
            MessageBox.Show($"{selectstudent} can now order a drink...");
            lbl_Currentstudent.Text = selectstudent;
        }

        private void btn_Sendorder_Click(object sender, EventArgs e)
        {
            SomerenLogic.Drinkorder_Service drinkorder = new SomerenLogic.Drinkorder_Service();
            
            // add the student id to the int variable
            int studentid = int.Parse(cb_Studentselect.SelectedItem.ToString());

            // give the given variables to the logic layer
            drinkorder.WriteOrder(studentid, orderdrink, drinkid);

            // clear all fields after button send has been clicked
            lbl_Currentstudent.Text = "";
            cb_Studentselect.Text = "";
            lbl_Totalprice.Text = "";
            listViewOrderList.Clear();
            orderdrink = "";
            // shows user messagebox 
            MessageBox.Show($"Order has been send...");
        }

        public string orderdrink = "";
        public int drinkid = 0;

        public void btn_Addorder_Click(object sender, EventArgs e)
        {
            listViewOrderList.Clear();
            if (rb_Hertogjan.Checked)
            {
                listViewOrderList.Items.Add(rb_Hertogjan.Text);
                // show totalprice of the selected drink under the orderlist
                orderdrink += rb_Hertogjan.Text;
                drinkid = 1;
                lbl_Totalprice.Text = "€3";
            }
            else if (rb_Baco.Checked)
            {
                listViewOrderList.Items.Add(rb_Baco.Text);
                orderdrink = rb_Baco.Text;
                drinkid = 2;
                lbl_Totalprice.Text = "€5";
            }
            else if (rb_Vodkacola.Checked)
            {
                listViewOrderList.Items.Add(rb_Vodkacola.Text);
                orderdrink = rb_Vodkacola.Text;
                drinkid = 3;
                lbl_Totalprice.Text = "€5";
            }
            else if (rb_Cola.Checked)
            {
                listViewOrderList.Items.Add(rb_Cola.Text);
                orderdrink = rb_Cola.Text;
                drinkid = 4;
                lbl_Totalprice.Text = "€3";
            }
            else if (rb_Fanta.Checked)
            {
                listViewOrderList.Items.Add(rb_Fanta.Text);
                orderdrink = rb_Fanta.Text;
                drinkid = 5;
                lbl_Totalprice.Text = "€3";
            }
            else if (rb_Sprite.Checked)
            {
                listViewOrderList.Items.Add(rb_Sprite.Text);
                orderdrink = rb_Sprite.Text;
                drinkid = 6;
                lbl_Totalprice.Text = "€3";
            }
        }

        private void begeleidersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            showPanel("Begeleiders");
        }

        private void btn_Addbegeleider_Click(object sender, EventArgs e)
        {
            //
        }

        private void btn_Deletebegeleider_Click(object sender, EventArgs e) 
        {

            // Message box before deleting begeleider status
            DialogResult result = MessageBox.Show("Are you sure you want to delete this 'begeleider' ?", "Confirm", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                // clears listview and updates new changes
                int begeleider = 0;
                int teacherid = int.Parse(cb_DeleteBegeleiderid.SelectedItem.ToString());

                SomerenLogic.Begeleider_Service begeleiderService = new SomerenLogic.Begeleider_Service();

                // Sets the chosen teacher id to the value 0 that means that begeleider = false
                begeleiderService.DeleteBegeleider(begeleider, teacherid);

                // refresh listview with the new changes, and clears fields
                cb_DeleteBegeleiderid.Text = "";
                cb_AddBegeleiderid.Text = "";

                // clears listview, then adds with the updated teacher status
                listViewBegeleiders.Refresh();
                listViewBegeleiders.Update();
                listViewBegeleiders.Items.Clear();

                // fill the listview with teachers and status 
                SomerenLogic.Teacher_Service teacherService = new SomerenLogic.Teacher_Service();
                List<Teacher> TeacherList = teacherService.GetTeachers();

                foreach (SomerenModel.Teacher teacher in TeacherList)
                {
                    ListViewItem li = new ListViewItem(teacher.Number.ToString());
                    li.SubItems.Add(teacher.Firstname);
                    li.SubItems.Add(teacher.Lastname);

                    if (teacher.Begeleider == true)
                    {
                        li.SubItems.Add("Begeleider");
                    }
                    else
                    {
                        li.SubItems.Add("Docent");
                    }
                    listViewBegeleiders.Items.Add(li);
                }
            }
            else if (result == DialogResult.No)
            {
                // refresh listview with the new changes, and clears fields
                cb_DeleteBegeleiderid.Text = "";

                // clears listview, then adds with the updated teacher status
                listViewBegeleiders.Update();
                listViewBegeleiders.Refresh();
            }
        }

        private void btn_Addbegeleider_Click_1(object sender, EventArgs e)
        {
            // Message box before deleting begeleider status
            DialogResult result = MessageBox.Show("Are you sure you want to add 'begeleider or docent' status?", "Confirm", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                SomerenLogic.Begeleider_Service begeleiderService = new SomerenLogic.Begeleider_Service();

                // sets the item to true or false (int = 1, int = 0) when the radiobutton is checked 
                int begeleider = 1;
                int teacherid = int.Parse(cb_AddBegeleiderid.SelectedItem.ToString());

                // Sends the teacher id and true or false (in numbers) to logic layer
                begeleiderService.UpdateBegeleider(begeleider, teacherid);

                // clears listview, then adds with the updated teacher status
                cb_AddBegeleiderid.Text = "";
                cb_DeleteBegeleiderid.Text = "";
                listViewBegeleiders.Update();
                listViewBegeleiders.Refresh();
                listViewBegeleiders.Items.Clear();

                // fill the listview with teachers and status 
                SomerenLogic.Teacher_Service teacherService = new SomerenLogic.Teacher_Service();
                List<Teacher> TeacherList = teacherService.GetTeachers();

                foreach (SomerenModel.Teacher teacher in TeacherList)
                {
                    ListViewItem li = new ListViewItem(teacher.Number.ToString());
                    li.SubItems.Add(teacher.Firstname);
                    li.SubItems.Add(teacher.Lastname);

                    if (teacher.Begeleider == true)
                    {
                        li.SubItems.Add("Begeleider");
                    }
                    else
                    {
                        li.SubItems.Add("Docent");
                    }
                    listViewBegeleiders.Items.Add(li);
                }
            }
            else if (result == DialogResult.No)
            {
                // refresh listview with the new changes, and clears fields
                cb_AddBegeleiderid.Text = "";

                // clears listview, then adds with the updated teacher status
                listViewBegeleiders.Update();
                listViewBegeleiders.Refresh();
            }
        }

        private void voorraadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            showPanel("Voorraad");
        }

        private void roomsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void roomListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            showPanel("Rooms");
        }

        private void roomOrderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            showPanel("Room_Order");
        }

        private void berekenBTWToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BerekenBTW berekenBTW = new BerekenBTW();
            berekenBTW.ShowDialog();
        }

        private void omzetRapportageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            showPanel("Omzet_Raportage");
        }

        private void btn_OmzetRaportage_Click(object sender, EventArgs e)
        {
            int soldDrinks = 0;
            int omzet = 0;
            int klanten = 0;
            string[] students = new string[1];
            DateTime startDate = monthCalendarBeginDatum.SelectionRange.Start;
            DateTime endDate = monthCalendarEindDatum.SelectionRange.End;

            SomerenLogic.Omzetraportage_Service omzetRaportageService = new SomerenLogic.Omzetraportage_Service();
            List<Omzetraportage> omzetRaportageList = omzetRaportageService.getInformation(startDate.ToString("yyyy-MM-dd"), endDate.ToString("yyyy-MM-dd"));

            listViewOmzetRaportage.Clear();
            listViewOmzetRaportage.Columns.Add("Klanten", 100);
            listViewOmzetRaportage.Columns.Add("Sold Drinks", 100);
            listViewOmzetRaportage.Columns.Add("Omzet", 100);

            foreach (SomerenModel.Omzetraportage o in omzetRaportageList)
            {
                if (!students.Contains(o.StudentId.ToString()))
                {
                    klanten += 1;
                }
                soldDrinks += 1;
                if (o.DrinkId == 1)
                {
                    omzet += 3;
                }
                else if (o.DrinkId == 2)
                {
                    omzet += 5;
                }
                else if (o.DrinkId == 3)
                {
                    omzet += 5;
                }
                else if (o.DrinkId == 4)
                {
                    omzet += 3;
                }
                if (o.DrinkId == 5)
                {
                    omzet += 3;
                }
                if (o.DrinkId == 6)
                {
                    omzet += 3;
                }
            }
            ListViewItem li = new ListViewItem(klanten.ToString());
            li.SubItems.Add(soldDrinks.ToString());
            li.SubItems.Add("€" + omzet.ToString());
            listViewOmzetRaportage.Items.Add(li);

        }

        private void activityListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            showPanel("ActivityList");
        }

        private void btn_ActivityAdd_Click(object sender, EventArgs e)
        {
            ActivityList_Service activityList_Service = new ActivityList_Service();
            btn_ActivityAdd.Enabled = false;

            if (listViewActivityList.Items.ContainsKey(txt_AddID.Text))
                MessageBox.Show("Duplicate ID!");
            else
            {
                try
                {
                    activityList_Service.AddActivity(txt_AddID.Text, txt_AddName.Text, txt_AddDescription.Text, txt_AddStudentCount.Text, txt_AddMentorCount.Text);
                }
                catch (Exception f)
                {
                    lbl_Activiteiten.Text = $"Error: {f.Message}";
                }
                finally
                {
                    btn_ActivityAdd.Enabled = true;
                }
            }
        }

        private void btn_ActivityEdit_Click(object sender, EventArgs e)
        {

        }

        private void btn_ActivityDelete_Click(object sender, EventArgs e)
        {

        }

        private void listViewActivityList_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Makes sure only one item is selected to write to the textbox.

            if (listViewActivityList.SelectedItems.Count > 1)
            {
                listViewActivityList.SelectedItems[0].Checked = false;
            }

            else if (listViewActivityList.SelectedItems.Count == 1)
            {
                txt_EditID.Enabled = true;
                txt_EditName.Enabled = true;
                txt_EditStudentCount.Enabled = true;
                txt_EditMentorCount.Enabled = true;
                txt_EditDescription.Enabled = true;

                //btn_ActivityEdit.Enabled = true;
                //btn_ActivityDelete.Enabled = true;

                txt_EditID.Text = listViewActivityList.SelectedItems[0].SubItems[0].Text;
                txt_EditName.Text = listViewActivityList.SelectedItems[0].SubItems[1].Text;
                txt_EditStudentCount.Text = listViewActivityList.SelectedItems[0].SubItems[2].Text;
                txt_EditMentorCount.Text = listViewActivityList.SelectedItems[0].SubItems[3].Text;
                txt_EditDescription.Text = listViewActivityList.SelectedItems[0].SubItems[4].Text;
            }
            else
            {
                txt_EditID.Enabled = false;
                txt_EditName.Enabled = false;
                txt_EditStudentCount.Enabled = false;
                txt_EditMentorCount.Enabled = false;
                txt_EditDescription.Enabled = false;

                txt_EditID.Text = "";
                txt_EditName.Text = "";
                txt_EditStudentCount.Text = "";
                txt_EditMentorCount.Text = "";
                txt_EditDescription.Text = "";
            }
        }

        private void docentRoosterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            showPanel("DocentRooster");
        }

        private void btn_ShowTeacher_Click(object sender, EventArgs e)
        {
            
            int teacherId = int.Parse(cb_ShowTeacherID.SelectedItem.ToString());
            int activiteitenID = 0;

            SomerenLogic.DocentenRooster_Service docentenservice = new SomerenLogic.DocentenRooster_Service();
            List<DocentRooster> docentRoosters = docentenservice.GetDocenten();

            foreach (SomerenModel.DocentRooster docent in docentRoosters)
            {
                if (teacherId == docent.Mentor_id)
                {

                    activiteitenID = docent.Activity_id;
                }


                
            }

            SomerenLogic.Teacher_Service teacherService = new SomerenLogic.Teacher_Service();
            List<Teacher> TeacherList = teacherService.GetTeachers();

            SomerenLogic.ActivityList_Service activityListService = new SomerenLogic.ActivityList_Service();
            List<Activity> DocentActivities = activityListService.GetActivities();


            foreach (SomerenModel.Teacher teacher in TeacherList)
            {
                ListViewItem li = new ListViewItem(teacher.Number.ToString());
                li.SubItems.Add(teacher.Firstname);
                li.SubItems.Add(teacher.Lastname);

                if (teacherId == teacher.Number)
                {

                    listViewChangeActivity.Items.Add(li);
                }
            }

            foreach (SomerenModel.Activity activity in DocentActivities)
            {
                ListViewItem li = new ListViewItem(activity.ID.ToString());

                if (activiteitenID == activity.ID)
                {

                    li.SubItems.Add(activity.Name);
                    li.SubItems.Add(activity.Description);
                    li.SubItems.Add(activity.MentorCount.ToString());
                    listViewChangeActivity.Items.Add(li);

                }
                        
                
            }

            

       





        }

        private void btn_ReplaceTeacher_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Welke docent moet als vervanger optreden? Maak uw keuze weer voor en klik op vervang om het uit te voeren.");
            btn_Replace.Show();
        }

        private void btn_Replace_Click(object sender, EventArgs e)
        {

        }
    }
}
