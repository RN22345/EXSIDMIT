using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXSIDMIT
{
    public static class Key
    {
        public static string KeyID { get; set; }
    }
    public static class CurrentUser
    {

        public static string UserId { get; set; }
        public static string Username { get; set; }
        public static string Password { get; set; }
        public static string Course { get; set; }
        public static string YearLevel { get; set; }
        public static string Age { get; set; }
        public static string sex { get; set; }
    }

    public static class CurrentAdmin
    {
        public static string AdminId { get; set; }
        public static string Username { get; set; }
        public static string Password { get; set; }
    }
}
