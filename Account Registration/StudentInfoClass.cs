using System;

namespace Account_Registration
{
    public delegate long DelegateNumber(long number);
    public delegate string DelegateText(string txt);
    public class StudentInfoClass
    {
        public StudentInfoClass()
        {
        }
        public static string firstName = " ";
        public static string lastName = " ";
        public static string middleName = " ";
        public static string address = " ";
        public static string program = " ";

        public static long age = 0;
        public static long contactNo = 0;
        public static long studentNo = 0;

        public static string getFirstName(string firstName) { return firstName; }
        public static string getLastName(string lastName) { return lastName; }
        public static string getMiddleName(string middleName) { return middleName; }
        public static string getAddress(string address) { return address; }
        public static string getProgram(string program) { return program; }

        public static long getAge(long age) { return age; }
        public static long getContactNo(long contactNo) { return contactNo; }
        public static long getStudentNo(long studentNo) { return studentNo; }
    }
}
