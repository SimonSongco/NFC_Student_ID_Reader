using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading;

namespace NFC_Student_ID_Reader
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AttendanceSystem Attendance = new AttendanceSystem();
            AttendanceViewer Viewer = new AttendanceViewer();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Username: ");
                string InputUsername = Console.ReadLine();

                Console.WriteLine("Password: ");
                string InputPassword = Console.ReadLine();

                User CurrentUser = Attendance.Login(InputUsername, InputPassword);

                if (CurrentUser == null)
                {
                    Console.WriteLine("Invalid Username or Password!");
                    Console.ReadKey();
                    continue;
                }

                switch (CurrentUser.Role)
                {
                    case "Professor":
                        ShowProfessorMenu(CurrentUser, Attendance, Viewer);
                        break;
                    case "Guard":
                        break;
                    case "Admin":
                        break;
                }
            }
        }

        static void ShowProfessorMenu(User Prof, AttendanceSystem Attendance, AttendanceViewer Viewer)
        {
            bool ProfMenu = true;

            while (ProfMenu)
            {
                Console.Clear();
                Console.WriteLine("[1] Start Attendance");
                Console.WriteLine("[2] View Class Attendance");
                Console.WriteLine("[3] View Student Attendance History");
                Console.WriteLine("[4] Record Student Violation");
                Console.WriteLine("[5] View Student Violation");
                Console.WriteLine("[6] Logout");
                ConsoleKeyInfo ProfChoice = Console.ReadKey();

                switch (ProfChoice.Key)
                {
                    case ConsoleKey.D1:
                        Attendance.StartAttendance(Prof);
                        break;
                    case ConsoleKey.D2:
                        Viewer.ViewClassAttendance(Prof);
                        break;
                    case ConsoleKey.D3:
                        break;
                    case ConsoleKey.D4:
                        break;
                    case ConsoleKey.D5:
                        break;
                    case ConsoleKey.D6:
                        ProfMenu = false;
                        break;
                }
            }
        }
    }

    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public List<string> Subjects { get; set; } = new List<string>();
    }
    public class Student
    {
        public string UID { get; set; }
        public string StudentNumber { get; set; }
        public string Name { get; set; }
        public List<string> Subjects { get; set; } = new List<string>();
    }
    public class AttendanceSystem
    {
        private string DatabasePath = "StudentDatabase.txt";
        private string AttendancePath = "Attendance.txt";
        private string LoginPath = "LoginInfo.txt";

        public User Login(string InputUsername, string InputPassword)
        {
            foreach (string Line in File.ReadAllLines(LoginPath))
            {
                string[] Parts = Line.Split('\t');

                if (InputUsername == Parts[0] && InputPassword == Parts[1])
                {
                    User LoggedInUser = new User
                    {
                        Username = Parts[0],
                        Password = Parts[1],
                        Role = Parts[2]
                    };

                    if (Parts[2] == "Professor")
                    {
                        LoggedInUser.Subjects = Parts.Skip(3).ToList();
                    }

                    return LoggedInUser;
                }
            }

            return null;
        }

        public void StartAttendance(User Prof)
        {
            string SelectedSubject = SelectSubject(Prof.Subjects);
            if (SelectedSubject == "") return;

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"Subject: {SelectedSubject}");
                Console.Write("Tap ID Card: ");
                string IdCard = Console.ReadLine();

                if (IdCard == "") break;

                ProcessStudentScan(IdCard, SelectedSubject);
            }
        }

        private string SelectSubject(List<string> ProfSubjects)
        {
            if (ProfSubjects.Count == 0)
            {
                Console.Clear();
                Console.WriteLine("No Subjects Assigned");
                Console.ReadKey();
                return "";
            }

            if (ProfSubjects.Count == 1)
            {
                return ProfSubjects[0];
            }

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Select a Subject for Attendance");
                for (int i = 0; i < ProfSubjects.Count; i++)
                {
                    Console.WriteLine($"[{i + 1}] {ProfSubjects[i]}");
                }

                Console.Write("Choice: ");
                ConsoleKeyInfo Choice = Console.ReadKey();
                Console.WriteLine();

                if (Choice.Key == ConsoleKey.Enter)
                {
                    return "";
                }

                try
                {
                    int SubjectChoice = Convert.ToInt32(Choice.KeyChar.ToString());

                    if (SubjectChoice >= 1 && SubjectChoice <= ProfSubjects.Count)
                    {
                        return ProfSubjects[SubjectChoice - 1];
                    }
                    else
                    {
                        Console.WriteLine("Invalid Choice!");
                        Thread.Sleep(1000);
                    }
                }
                catch
                {
                    Console.WriteLine("Invalid Choice!");
                    Thread.Sleep(1000);
                }
            }
        }

        private void ProcessStudentScan(string IdCard, string SelectedSubject)
        {
            Student FoundStudent = FindStudentByUID(IdCard);

            Console.Clear();

            if (FoundStudent == null)
            {
                Console.WriteLine("Student Not Found In Database");
                Console.ReadKey();
                return;
            }

            bool HasSubject = false;
            foreach (string Subject in FoundStudent.Subjects)
            {
                if (Subject == SelectedSubject)
                {
                    HasSubject = true;
                    break;
                }
            }

            if (!HasSubject)
            {
                Console.WriteLine("Denied! Student Not Enrolled in This Subject.");
                Thread.Sleep(1000);
                return;
            }

            DateTime CurrentTime = DateTime.Now;

            if (HasRecentlyScanned(FoundStudent.UID, SelectedSubject, CurrentTime))
            {
                Console.WriteLine("Cannot Scan Again!");
            }
            else
            {
                string NewRecord = $"{FoundStudent.UID}\t{FoundStudent.Name}\t{FoundStudent.StudentNumber}\t{CurrentTime}\t{SelectedSubject}\n";
                File.AppendAllText(AttendancePath, NewRecord);
                Console.WriteLine("Student Recorded!");
            }

            Thread.Sleep(1000);
        }

        private Student FindStudentByUID(string IdCard)
        {
            foreach (string StudentLine in File.ReadAllLines(DatabasePath))
            {
                string[] Parts = StudentLine.Split('\t');

                if (IdCard == Parts[0])
                {
                    return new Student
                    {
                        UID = Parts[0],
                        StudentNumber = Parts[1],
                        Name = Parts[2],
                        Subjects = Parts.Skip(3).ToList()
                    };
                }
            }

            return null;
        }

        private bool HasRecentlyScanned(string StudentUID, string SelectedSubject, DateTime CurrentTime)
        {
            foreach (string RecordLine in File.ReadAllLines(AttendancePath))
            {
                string[] Parts = RecordLine.Split('\t');

                if (Parts[0] == StudentUID && Parts[4] == SelectedSubject)
                {
                    DateTime RecordedTime = DateTime.Parse(Parts[3]);
                    TimeSpan Difference = CurrentTime - RecordedTime;

                    int MinutesPassed = (int)Difference.TotalMinutes;

                    if (MinutesPassed < 15)
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
    public class AttendanceViewer
    {
        private string AttendancePath = "Attendance.txt";

        public void ViewClassAttendance(User Prof)
        {
            Console.Clear();
            int Count = 1;

            foreach (string AttendanceLine in File.ReadAllLines(AttendancePath))
            {
                string[] Parts = AttendanceLine.Split('\t');
                Console.WriteLine($"[{Count}] {Parts[4]} {Parts[2]} {Parts[1]} {Parts[3]}");
                Count++;
            }

            Console.ReadKey();
        }
    }
}