using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sealed_Class
{ 
        sealed class Student
        {
            int sid;
            string sname;
            string college;
            public Student(int sid, string sname, string college)
            {
                this.sid = sid;
                this.sname = sname;
                this.college = college;
            }
            public void StudentDisplay()
            {
                Console.WriteLine("Student id is " + sid);
                Console.WriteLine("Student  name is " + sname);
                Console.WriteLine("Student College is " + college);
            }
        }
        class College : Student   //It Cannot be Inherited
        {
            int cid;
            string cname;
            string address;
            public College(int cid, string cname, string address) : base(1, "ABC", "XYZ")
            {
                this.cid = cid;
                this.cname = cname;
                this.address = address;
            }
            public void CollegeDisplay()
            {
                Console.WriteLine("College id is" + cid);
                Console.WriteLine("College name is " + cname);
                Console.WriteLine("College address is " + address);
                base.StudentDisplay();
            }
        }
        internal class program
        {
            static void Main(string[] args)
            {
                Student obj = new Student(1, "ABC", "xyz");
                obj.StudentDisplay();

            }
        }
    }

}
