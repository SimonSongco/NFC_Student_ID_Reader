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
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Username: ");
                string InputUsername = Console.ReadLine();

                Console.WriteLine("Password: ");
                string InputPassword = Console.ReadLine();

                User CurrentUser = User.Authenticate(InputUsername, InputPassword);

                if (CurrentUser == null)
                {
                    Console.WriteLine("Invalid Username or Password!");
                    Console.ReadKey();
                    continue;
                }

                switch (CurrentUser.Role)
                {
                    case "Professor":
                        ShowProfessorMenu((Professor)CurrentUser);
                        break;
                    case "Guard":
                        break;
                    case "Admin":
                        break;
                }
            }
        }

        static void ShowProfessorMenu(Professor Prof)
        {
            bool ProfMenu = true;

            while (ProfMenu)
            {
                Console.Clear();
                Console.WriteLine("[1] Start Attendance");
                Console.WriteLine("[2] View Class Attendance");
                Console.WriteLine("[3] Record Student Violation");
                Console.WriteLine("[4] View Student Violation");
                Console.WriteLine("[5] Logout");
                ConsoleKeyInfo ProfChoice = Console.ReadKey();

                switch (ProfChoice.Key)
                {
                    case ConsoleKey.D1:
                        string SelectedSubject = Prof.SelectSubject(Prof.Subjects);
                        if (SelectedSubject != "")
                        {
                            Prof.StartAttendance(SelectedSubject);
                        }
                        break;
                    case ConsoleKey.D2:
                        string ViewSubject = Prof.SelectSubject(Prof.Subjects);
                        if (ViewSubject != "")
                        {
                            Prof.ViewClassAttendance(ViewSubject);
                        }
                        break;
                    case ConsoleKey.D3:
                        Prof.RecordStudentViolation("", "");
                        break;
                    case ConsoleKey.D4:
                        Prof.ViewStudentViolation();
                        break;
                    case ConsoleKey.D5:
                        Prof.Logout();
                        ProfMenu = false;
                        break;
                }
            }
        }
    }

    // ==================== NFC READER ====================

    public class NFCReader
    {
        private string readerID;
        private bool isInitialized = true;

        public string ReadStudentID()
        {
            Console.Write("Tap ID Card: ");
            return Console.ReadLine();
        }
    }

    // ==================== ABSTRACT USER & SUBCLASSES ====================

    public abstract class User
    {
        protected string username;
        protected string password;
        protected string role;

        protected static string LoginPath = "LoginInfo.txt";

        public string Username { get { return username; } }
        public string Password { get { return password; } }
        public string Role { get { return role; } }

        public static User Authenticate(string InputUsername, string InputPassword)
        {
            foreach (string Line in File.ReadAllLines(LoginPath))
            {
                string[] Parts = Line.Split('\t');

                if (InputUsername == Parts[0] && InputPassword == Parts[1])
                {
                    User LoggedInUser = null;

                    if (Parts[2] == "Professor")
                    {
                        Professor Prof = new Professor();
                        Prof.Subjects = Parts.Skip(3).ToList();
                        LoggedInUser = Prof;
                    }
                    else if (Parts[2] == "Guard")
                    {
                        LoggedInUser = new Guard();
                    }
                    else if (Parts[2] == "Admin")
                    {
                        LoggedInUser = new Admin();
                    }

                    if (LoggedInUser != null)
                    {
                        LoggedInUser.username = Parts[0];
                        LoggedInUser.password = Parts[1];
                        LoggedInUser.role = Parts[2];
                    }

                    return LoggedInUser;
                }
            }

            return null;
        }
        public bool Login(string InputUsername, string InputPassword)
        {
            foreach (string Line in File.ReadAllLines(LoginPath))
            {
                string[] Parts = Line.Split('\t');

                if (InputUsername == Parts[0] && InputPassword == Parts[1])
                {
                    username = Parts[0];
                    password = Parts[1];
                    role = Parts[2];
                    return true;
                }
            }

            return false;
        }
        public void Logout()
        {
            username = null;
            password = null;
            role = null;
        }
    } 
    public class Professor : User
    {
        private string professorID;
        private string department;

        public List<string> Subjects { get; set; } = new List<string>();

        public string SelectSubject(List<string> ProfSubjects)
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
        public Attendance StartAttendance(string classID)
        {
            NFCReader Reader = new NFCReader();
            Attendance LastRecord = null;

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"Subject: {classID}");
                string IdCard = Reader.ReadStudentID();

                if (IdCard == "") break;

                LastRecord = ProcessStudentScan(IdCard, classID);
            }

            return LastRecord;
        }
        private Attendance ProcessStudentScan(string IdCard, string SelectedSubject)
        {
            Student FoundStudent = Student.FindStudentByUID(IdCard);

            Console.Clear();

            if (FoundStudent == null)
            {
                Console.WriteLine("Student Not Found In Database");
                Console.ReadKey();
                return null;
            }

            if (!FoundStudent.ValidatedStudent(SelectedSubject))
            {
                Console.WriteLine("Denied! Student Not Enrolled in This Subject.");
                Thread.Sleep(1000);
                return null;
            }

            DateTime CurrentTime = DateTime.Now;
            Attendance Record = null;

            if (Attendance.HasRecentlyScanned(FoundStudent.UID, SelectedSubject, CurrentTime))
            {
                Console.WriteLine("Cannot Scan Again!");
            }
            else
            {
                Record = new Attendance(FoundStudent, SelectedSubject, CurrentTime, "Present");
                Record.LogAttendanceTime();
                Console.WriteLine("Student Recorded!");
            }

            Thread.Sleep(1000);
            return Record;
        }
        public List<Attendance> ViewClassAttendance(string classID)
        {
            Console.Clear();
            Console.WriteLine($"Subject: {classID}\n");
            int Count = 1;

            if (File.Exists(Attendance.AttendancePath))
            {
                foreach (string AttendanceLine in File.ReadAllLines(Attendance.AttendancePath))
                {
                    string[] Parts = AttendanceLine.Split('\t');

                    if (Parts[4] == classID)
                    {
                        Console.WriteLine($"[{Count}] {Parts[4]} {Parts[2]} {Parts[1]} {Parts[3]}");
                        Count++;
                    }
                }
            }

            if (Count == 1)
            {
                Console.WriteLine("No attendance records found for this subject.");
            }

            Console.ReadKey();
            return new List<Attendance>();
        }
        public ViolationRecord RecordStudentViolation(string studentID, string notes)
        {
            NFCReader Reader = new NFCReader();

            Console.Clear();
            Console.WriteLine("=== Record Student Violation ===");

            Student FoundStudent = null;
            if (studentID == "")
            {
                string IdCard = Reader.ReadStudentID();
                if (IdCard == "") return null;

                FoundStudent = Student.FindStudentByUID(IdCard);
            }
            else
            {
                FoundStudent = Student.FindStudentByStudentNumber(studentID);
            }

            if (FoundStudent == null)
            {
                Console.Clear();
                Console.WriteLine("Student Not Found In Database");
                Console.ReadKey();
                return null;
            }

            Violation SelectedViolation = Violation.SelectViolation();
            if (SelectedViolation == null) return null;

            Console.Clear();
            Console.WriteLine($"Student: {FoundStudent.Name} ({FoundStudent.StudentNumber})");
            Console.WriteLine($"Violation: {SelectedViolation.CategoryName} ({(SelectedViolation.IsMajor ? "Major" : "Minor")})");

            if (notes == "")
            {
                Console.Write("Notes: ");
                notes = Console.ReadLine();
            }

            ViolationRecord Record = new ViolationRecord(FoundStudent, SelectedViolation, DateTime.Now, username);
            Record.AddNotes(notes);
            Record.LogViolation();

            Console.WriteLine("\nViolation Recorded!");
            Thread.Sleep(1000);
            return Record;
        }

        public void ViewStudentViolation()
        {
            ViolationRecord.DisplayAllViolations();
        }
    }
    public class Guard : User
    {
        private string guardID;
        private string assignedGate;

        public ViolationRecord RecordStudentViolation(string studentID, string notes)
        {
            NFCReader Reader = new NFCReader();

            Console.Clear();
            Console.WriteLine("=== Record Student Violation ===");

            Student FoundStudent = null;
            if (studentID == "")
            {
                string IdCard = Reader.ReadStudentID();
                if (IdCard == "") return null;

                FoundStudent = Student.FindStudentByUID(IdCard);
            }
            else
            {
                FoundStudent = Student.FindStudentByStudentNumber(studentID);
            }

            if (FoundStudent == null)
            {
                Console.Clear();
                Console.WriteLine("Student Not Found In Database");
                Console.ReadKey();
                return null;
            }

            Violation SelectedViolation = Violation.SelectViolation();
            if (SelectedViolation == null) return null;

            Console.Clear();
            Console.WriteLine($"Student: {FoundStudent.Name} ({FoundStudent.StudentNumber})");
            Console.WriteLine($"Violation: {SelectedViolation.CategoryName} ({(SelectedViolation.IsMajor ? "Major" : "Minor")})");

            if (notes == "")
            {
                Console.Write("Notes: ");
                notes = Console.ReadLine();
            }

            ViolationRecord Record = new ViolationRecord(FoundStudent, SelectedViolation, DateTime.Now, username);
            Record.AddNotes(notes);
            Record.LogViolation();

            Console.WriteLine("\nViolation Recorded!");
            Thread.Sleep(1000);
            return Record;
        }
        public List<ViolationRecord> ViewViolationRecords()
        {
            ViolationRecord.DisplayAllViolations();
            return new List<ViolationRecord>();
        }
    }
    public class Admin : User
    {
        private string adminID;

        public List<ViolationRecord> ViewViolationRecords()
        {
            ViolationRecord.DisplayAllViolations();
            return new List<ViolationRecord>();
        }
        public Student SearchStudentRecords()
        {
            return null;
        }
        public void ManageViolationCategories()
        {
        }
        public void ManageViolationRecords()
        {
        }
        public void GenerateViolationReport()
        {
        }
    }

    // ==================== STUDENT & ATTENDANCE ====================

    public class Student
    {
        private string studentID;
        private int nfcCardUID;
        private string fullName;
        private bool isRegistered;

        private static string DatabasePath = "StudentDatabase.txt";

        public string UID { get; set; }
        public string StudentNumber { get { return studentID; } }
        public string Name { get { return fullName; } }
        public List<string> Subjects { get; set; } = new List<string>();

        public static Student FindStudentByUID(string IdCard)
        {
            foreach (string StudentLine in File.ReadAllLines(DatabasePath))
            {
                string[] Parts = StudentLine.Split('\t');

                if (IdCard == Parts[0])
                {
                    Student Found = new Student
                    {
                        UID = Parts[0],
                        studentID = Parts[1],
                        fullName = Parts[2],
                        isRegistered = true,
                        Subjects = Parts.Skip(3).ToList()
                    };

                    int ParsedUID;
                    if (int.TryParse(Parts[0], out ParsedUID))
                    {
                        Found.nfcCardUID = ParsedUID;
                    }

                    return Found;
                }
            }

            return null;
        }
        public static Student FindStudentByStudentNumber(string StudentNum)
        {
            foreach (string StudentLine in File.ReadAllLines(DatabasePath))
            {
                string[] Parts = StudentLine.Split('\t');

                if (StudentNum == Parts[1])
                {
                    Student Found = new Student
                    {
                        UID = Parts[0],
                        studentID = Parts[1],
                        fullName = Parts[2],
                        isRegistered = true,
                        Subjects = Parts.Skip(3).ToList()
                    };

                    int ParsedUID;
                    if (int.TryParse(Parts[0], out ParsedUID))
                    {
                        Found.nfcCardUID = ParsedUID;
                    }

                    return Found;
                }
            }

            return null;
        }
        public bool ValidatedStudent(string SelectedSubject = "")
        {
            if (!isRegistered) return false;
            if (SelectedSubject == "") return true;

            bool HasSubject = false;
            foreach (string Subject in Subjects)
            {
                if (Subject == SelectedSubject)
                {
                    HasSubject = true;
                    break;
                }
            }

            return HasSubject;
        }
    }
    public class Attendance
    {
        private string attendanceID;
        private DateTime timestamp;
        private string status;

        private Student StudentInfo;
        private string SelectedSubject;

        public static string AttendancePath = "Attendance.txt";

        public Attendance(Student student, string subject, DateTime currentTime, string status)
        {
            this.StudentInfo = student;
            this.SelectedSubject = subject;
            this.timestamp = currentTime;
            this.status = status;
        }
        public void LogAttendanceTime()
        {
            string NewRecord = $"{StudentInfo.UID}\t{StudentInfo.Name}\t{StudentInfo.StudentNumber}\t{timestamp}\t{SelectedSubject}\n";
            File.AppendAllText(AttendancePath, NewRecord);
        }
        public static bool HasRecentlyScanned(string StudentUID, string SelectedSubject, DateTime CurrentTime)
        {
            if (!File.Exists(AttendancePath)) return false;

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

    // ==================== VIOLATION CLASSES ====================

    public class ViolationRecord
    {
        private string recordID;
        private string notes;
        private DateTime dateRecorded;

        private Student StudentInfo;
        private Violation ViolationInfo;
        private string IssuedBy;

        public static string ViolationsPath = "Violations.txt";

        public ViolationRecord(Student student, Violation violation, DateTime dateRecorded, string issuedBy)
        {
            this.recordID = GetNextRecordID();
            this.StudentInfo = student;
            this.ViolationInfo = violation;
            this.dateRecorded = dateRecorded;
            this.IssuedBy = issuedBy;
        }
        public void AddNotes(string notes)
        {
            this.notes = notes;
        }
        public void LogViolation()
        {
            string Severity = ViolationInfo.IsMajor ? "Major" : "Minor";
            string NewRecord = $"{recordID}\t{StudentInfo.StudentNumber}\t{StudentInfo.Name}\t{ViolationInfo.CategoryName}\t{Severity}\t{notes}\t{dateRecorded}\t{IssuedBy}\n";
            File.AppendAllText(ViolationsPath, NewRecord);
        }
        private static string GetNextRecordID()
        {
            if (!File.Exists(ViolationsPath)) return "1";

            string[] Lines = File.ReadAllLines(ViolationsPath);
            return (Lines.Length + 1).ToString();
        }
        public static void DisplayAllViolations()
        {
            Console.Clear();
            Console.WriteLine("=== Student Violations ===\n");

            if (!File.Exists(ViolationsPath))
            {
                Console.WriteLine("No violation records found.");
                Console.ReadKey();
                return;
            }

            string[] Lines = File.ReadAllLines(ViolationsPath);
            if (Lines.Length == 0)
            {
                Console.WriteLine("No violation records found.");
                Console.ReadKey();
                return;
            }

            foreach (string Line in Lines)
            {
                string[] Parts = Line.Split('\t');
                Console.WriteLine($"[{Parts[0]}] {Parts[1]} - {Parts[2]} | {Parts[3]} ({Parts[4]}) | Notes: {Parts[5]} | {Parts[6]} (By: {Parts[7]})");
            }

            Console.ReadKey();
        }
    }
    public class Violation
    {
        private string categoryID;
        private string categoryName;
        private bool isMajor;

        public static string CategoriesPath = "ViolationCategories.txt";

        public string CategoryID { get { return categoryID; } }
        public string CategoryName { get { return categoryName; } }
        public bool IsMajor { get { return isMajor; } }

        public Violation(string id, string name, bool isMajor)
        {
            this.categoryID = id;
            this.categoryName = name;
            this.isMajor = isMajor;
        }
        public void UpdateCategory(string name, bool isMajor)
        {
            this.categoryName = name;
            this.isMajor = isMajor;
        }
        public static List<Violation> LoadCategories()
        {
            if (!File.Exists(CategoriesPath))
            {
                string DefaultCategories =
                    "1\tNo ID\tfalse\n" +
                    "2\tImproper Uniform\tfalse\n" +
                    "3\tCheating\ttrue\n" +
                    "4\tVandalism\ttrue\n";
                File.WriteAllText(CategoriesPath, DefaultCategories);
            }

            List<Violation> Categories = new List<Violation>();

            foreach (string Line in File.ReadAllLines(CategoriesPath))
            {
                string[] Parts = Line.Split('\t');
                bool Major = Parts[2] == "true";
                Categories.Add(new Violation(Parts[0], Parts[1], Major));
            }

            return Categories;
        }
        public static Violation SelectViolation()
        {
            List<Violation> Categories = LoadCategories();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Select a Violation Category:");
                for (int i = 0; i < Categories.Count; i++)
                {
                    string Severity = Categories[i].IsMajor ? "Major" : "Minor";
                    Console.WriteLine($"[{i + 1}] {Categories[i].CategoryName} ({Severity})");
                }

                Console.Write("Choice: ");
                string Input = Console.ReadLine();

                if (Input == "")
                {
                    return null;
                }

                try
                {
                    int ViolationChoice = Convert.ToInt32(Input);

                    if (ViolationChoice >= 1 && ViolationChoice <= Categories.Count)
                    {
                        return Categories[ViolationChoice - 1];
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
    }
}