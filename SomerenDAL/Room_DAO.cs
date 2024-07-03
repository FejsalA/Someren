using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Collections.ObjectModel;
using SomerenModel;

namespace SomerenDAL
{
    public class Room_DAO : Base
    {
        public List<Room> Db_Get_All_Rooms()
        {
            string query = "SELECT room_number, room_capacity, room_type FROM Rooms";
            SqlParameter[] sqlParameters = new SqlParameter[0];
            return ReadRoomTables(ExecuteSelectQuery(query, sqlParameters));
        }

        private List<Room> ReadRoomTables(DataTable dataTable)
        {
            List<Room> rooms = new List<Room>();

            foreach (DataRow dataRow in dataTable.Rows)
            {
                Room room = new Room();
                {
                    room.Number = (int)dataRow["room_number"];
                    room.Capacity = (int)(dataRow["room_capacity"]);
                    room.Type = (bool)(dataRow["room_type"]);
                }
                rooms.Add(room);
            }
            return rooms;
        }
    }
}
