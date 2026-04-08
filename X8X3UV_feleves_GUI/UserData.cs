using System.Collections.Generic;

namespace X8X3UV_feleves_GUI
{
    public class UserData
    {
        public string UserName { get; set; }
        public List<string> Tasks { get; set; }

        public UserData()
        {
            UserName = "";
            Tasks = new List<string>();
        }
    }
}
//április 12.