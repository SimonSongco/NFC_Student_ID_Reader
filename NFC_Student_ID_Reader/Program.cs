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
            InitializeDatabaseFiles();

            NFCReader Reader = new NFCReader();
            if (!Reader.Initialized())
            {
                Console.WriteLine("NFC Reader Failed to Initialize!");
                Console.ReadKey();
                return;
            }

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== NFC Student ID System ===");
                Console.WriteLine("[1] Login");
                Console.WriteLine("[2] Exit");
                ConsoleKeyInfo StartChoice = Console.ReadKey();

                if (StartChoice.Key == ConsoleKey.D2)
                {
                    break;
                }
                if (StartChoice.Key != ConsoleKey.D1)
                {
                    continue;
                }

                User CurrentUser = null;
                while (CurrentUser == null)
                {
                    Console.Clear();
                    Console.WriteLine("Username: ");
                    string InputUsername = Console.ReadLine();

                    Console.WriteLine("Password: ");
                    string InputPassword = Console.ReadLine();

                    CurrentUser = User.Authenticate(InputUsername, InputPassword);

                    if (CurrentUser == null)
                    {
                        Console.WriteLine("Invalid Username or Password! Press Any Key To Continue.");
                        Console.ReadKey();
                    }
                }

                switch (CurrentUser.Role)
                {
                    case "Professor":
                        ShowProfessorMenu((Professor)CurrentUser);
                        break;
                    case "Guard":
                        ShowGuardMenu((Guard)CurrentUser);
                        break;
                    case "Admin":
                        ShowAdminMenu((Admin)CurrentUser);
                        break;
                }
            }
        }

        static void InitializeDatabaseFiles()
        {
            if (!File.Exists("LoginInfo.txt"))
            {
                string[] DefaultLogins =
                {
                    "Simon\t123\tProfessor\tObject Oriented Programming - BSIT 2A\tObject Oriented Programming - BSIT 2B\tIntro To Database - BSIT 2A\tPE3 - BSIT 2A\tPE3 - BSIT 2B\tReadings in Philippine History - BSIT 2A",
                    "Aldin\t123\tProfessor\tIC3 - BSIT 2A\tIC3 - BSIT 2B\tPE3 - BSIT 2B\tQuantitative Methods - BSIT 2B\tQuantitative Methods - BSIT 2A\tPlatform Technologies - BSIT 2B",
                    "Tracee\t123\tGuard",
                    "Verge\t123\tAdmin"
                };
                File.WriteAllLines("LoginInfo.txt", DefaultLogins);
            }

            if (!File.Exists("StudentDatabase.txt"))
            {
                string[] DefaultStudents =
                {
                    "3958132419\t25-0040c\tSimon Matthew M. Songco\tBSIT 2B\t",
                    "3956404035\t25-0073c\tRezdee David T. Navarro\tBSIT 2B\tNSTP\tPE\tOOP\tDatabase\tRPH",
                    "3960319075\t25-0050c\tAldin Oliver D. Oseña\tBSIT 2B\tOOP\tDatabase\tRPH\tPlatTech",
                    "3957838291\t25-0090c\tKyle Dale E. Luces\tBSIT 2B\tNSTP\tPE\tRPH\tPlatTech",
                    "2572121030\t25-0126c\tShan Andrei V. Quiambao\tBSIT 2B\tRPH\tPE\tNSTP\tPlatTech\tOOP",
                    "2992500983\t25-0121c\tAriane Lorraine L. Abante\tBSIT 2A\tOOP\tDatabase\tPlatTech",
                    "3958109123\t25-0120c\tArtignian Cedric C. Cuaresma\tBSIT 2A\tPE\tNSTP\tWriting",
                    "2571974374\t25-0098c\tKeeyan Izach S. Segismundo\tBSIT 2A\tNSTP\tOOP\tDatabase",
                    "3956497331\t25-0271c\tPaul Quincy P. Espineda\tBSIT 2A"
                };
                File.WriteAllLines("StudentDatabase.txt", DefaultStudents);
            }

            if (!File.Exists("ViolationCategories.txt"))
            {
                string[] DefaultCategories =
                {
                    "1\tImproper School Uniform\tfalse",
                    "2\tUsing Mobile Phones / Gadgets in Class\tfalse",
                    "3\tEating Inside Classroom\tfalse",
                    "4\tEating in Prohibited Areas\tfalse",
                    "5\tLittering\tfalse",
                    "6\tDisturbing Peace and Order\tfalse",
                    "7\tLoitering\tfalse",
                    "8\tAccessing Restricted Areas\tfalse",
                    "9\tViolating Speak English Policy\tfalse",
                    "10\tCheating / Plagiarism / Unpermitted AI\ttrue",
                    "11\tVandalism\ttrue",
                    "12\tSmoking / E-Cigarettes on Campus\ttrue",
                    "13\tLending / Borrowing / Using Another ID\ttrue",
                    "14\tDisrespect of Authority\ttrue",
                    "15\tBullying / Cyber Bullying\ttrue"
                };
                File.WriteAllLines("ViolationCategories.txt", DefaultCategories);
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
                Console.WriteLine("[3] View Student Attendance History");
                Console.WriteLine("[4] Record Student Violation");
                Console.WriteLine("[5] View Student Violation Record");
                Console.WriteLine("[6] Logout");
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
                        Prof.ViewStudentAttendanceHistory();
                        break;
                    case ConsoleKey.D4:
                        Prof.RecordStudentViolation("", "");
                        break;
                    case ConsoleKey.D5:
                        Prof.ViewStudentViolation("");
                        break;
                    case ConsoleKey.D6:
                        Prof.Logout();
                        ProfMenu = false;
                        break;
                }
            }
        }
        static void ShowGuardMenu(Guard guard)
        {
            bool GuardMenu = true;

            while (GuardMenu)
            {
                Console.Clear();
                Console.WriteLine("[1] Record Student Violation");
                Console.WriteLine("[2] View Student Violation Record");
                Console.WriteLine("[3] View Violation List");
                Console.WriteLine("[4] Logout");
                ConsoleKeyInfo GuardChoice = Console.ReadKey();

                switch (GuardChoice.Key)
                {
                    case ConsoleKey.D1:
                        guard.RecordStudentViolation("", "");
                        break;
                    case ConsoleKey.D2:
                        guard.ViewViolationRecords();
                        break;
                    case ConsoleKey.D3:
                        guard.ViewViolationList();
                        break;
                    case ConsoleKey.D4:
                        guard.Logout();
                        GuardMenu = false;
                        break;
                }
            }
        }
        static void ShowAdminMenu(Admin admin)
        {
            bool AdminMenu = true;

            while (AdminMenu)
            {
                Console.Clear();
                Console.WriteLine("[1] View All Violations");
                Console.WriteLine("[2] Search Student Records");
                Console.WriteLine("[3] Manage Violation Categories");
                Console.WriteLine("[4] Manage Violation Records");
                Console.WriteLine("[5] Generate Violation Reports");
                Console.WriteLine("[6] Logout");
                ConsoleKeyInfo AdminChoice = Console.ReadKey();

                switch (AdminChoice.Key)
                {
                    case ConsoleKey.D1:
                        admin.ViewViolationRecords();
                        break;
                    case ConsoleKey.D2:
                        admin.SearchStudentRecords();
                        break;
                    case ConsoleKey.D3:
                        admin.ManageViolationCategories();
                        break;
                    case ConsoleKey.D4:
                        admin.ManageViolationRecords();
                        break;
                    case ConsoleKey.D5:
                        admin.GenerateViolationReport();
                        break;
                    case ConsoleKey.D6:
                        admin.Logout();
                        AdminMenu = false;
                        break;
                }
            }
        }
    }

    // ==================== NFC READER ====================

    public class NFCReader
    {
        private string readerID;
        private bool isInitialized;

        public NFCReader(string readerID = "READER-01")
        {
            this.readerID = readerID;
            this.isInitialized = true;
        }
        public bool Initialized()
        {
            return isInitialized;
        }
        public string ReadStudentID()
        {
            Console.Write("Tap ID Card: ");
            return Console.ReadLine();
        }
    }

    // ==================== ABSTRACT USER & SUBCLASSES ====================

    public abstract class User
    {
        protected static string LoginPath = "LoginInfo.txt";

        public string Username { get; protected set; }
        public string Password { get; protected set; }
        public string Role { get; protected set; }

        public static User Authenticate(string InputUsername, string InputPassword)
        {
            if (!File.Exists(LoginPath)) return null;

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
                        LoggedInUser.Username = Parts[0];
                        LoggedInUser.Password = Parts[1];
                        LoggedInUser.Role = Parts[2];
                    }

                    return LoggedInUser;
                }
            }

            return null;
        }
        public bool Login(string InputUsername, string InputPassword)
        {
            if (!File.Exists(LoginPath)) return false;

            foreach (string Line in File.ReadAllLines(LoginPath))
            {
                string[] Parts = Line.Split('\t');

                if (InputUsername == Parts[0] && InputPassword == Parts[1])
                {
                    Username = Parts[0];
                    Password = Parts[1];
                    Role = Parts[2];
                    return true;
                }
            }

            return false;
        }
        public void Logout()
        {
            Username = null;
            Password = null;
            Role = null;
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
                Console.WriteLine("Select a Subject");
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
            string ActionType = Attendance.GetAttendanceAction(FoundStudent.UID, SelectedSubject, CurrentTime);

            if (ActionType == "Already Timed Out")
            {
                Console.WriteLine("Student Already Timed Out Today!");
            }
            else if (ActionType == "Cooldown")
            {
                Console.WriteLine("Cannot Scan Again!");
            }
            else
            {
                Record = new Attendance(FoundStudent, SelectedSubject, CurrentTime, ActionType, Username);
                Record.LogAttendanceTime();
                Console.WriteLine($"Student {ActionType} Recorded!");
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
                        Console.WriteLine($"[{Count}] {Parts[4]} | {Parts[2]} - {Parts[1]} | {Parts[5]} | {Parts[3]}");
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
        public void ViewStudentAttendanceHistory()
        {
            NFCReader Reader = new NFCReader();

            Console.Clear();
            Console.WriteLine("=== View Student Attendance History ===");
            string IdCard = Reader.ReadStudentID();
            if (IdCard == "") return;

            Student FoundStudent = Student.FindStudentByUID(IdCard);
            if (FoundStudent == null)
            {
                Console.Clear();
                Console.WriteLine("Student Not Found In Database");
                Console.ReadKey();
                return;
            }

            Attendance.DisplayStudentAttendance(FoundStudent);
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

            ViolationRecord Record = new ViolationRecord(FoundStudent, SelectedViolation, DateTime.Now, Username);
            Record.AddNotes(notes);
            Record.LogViolation();

            Console.WriteLine("\nViolation Recorded!");
            Thread.Sleep(1000);
            return Record;
        }
        public void ViewStudentViolation(string studentID)
        {
            NFCReader Reader = new NFCReader();

            Console.Clear();
            Console.WriteLine("=== View Student Violation Record ===");

            Student FoundStudent = null;
            if (studentID == "")
            {
                string IdCard = Reader.ReadStudentID();
                if (IdCard == "") return;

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
                return;
            }

            ViolationRecord.DisplayStudentViolations(FoundStudent.StudentNumber);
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

            ViolationRecord Record = new ViolationRecord(FoundStudent, SelectedViolation, DateTime.Now, Username);
            Record.AddNotes(notes);
            Record.LogViolation();

            Console.WriteLine("\nViolation Recorded!");
            Thread.Sleep(1000);
            return Record;
        }
        public List<ViolationRecord> ViewViolationRecords()
        {
            NFCReader Reader = new NFCReader();

            Console.Clear();
            Console.WriteLine("=== View Student Violation Record ===");
            string IdCard = Reader.ReadStudentID();
            if (IdCard == "") return new List<ViolationRecord>();

            Student FoundStudent = Student.FindStudentByUID(IdCard);
            if (FoundStudent == null)
            {
                Console.Clear();
                Console.WriteLine("Student Not Found In Database");
                Console.ReadKey();
                return new List<ViolationRecord>();
            }

            ViolationRecord.DisplayStudentViolations(FoundStudent.StudentNumber);
            return new List<ViolationRecord>();
        }
        public void ViewViolationList()
        {
            Console.Clear();
            Console.WriteLine("=== Violation Categories ===");
            Console.WriteLine("[1] Minor Violations");
            Console.WriteLine("[2] Major Violations");
            Console.WriteLine("[3] All Violations");
            ConsoleKeyInfo Choice = Console.ReadKey();

            List<Violation> Categories = Violation.LoadCategories();
            Console.Clear();
            Console.WriteLine("=== Violation List ===\n");

            foreach (Violation Cat in Categories)
            {
                if (Choice.Key == ConsoleKey.D1 && !Cat.IsMajor)
                {
                    Console.WriteLine($"[{Cat.CategoryID}] {Cat.CategoryName} (Minor)");
                }
                else if (Choice.Key == ConsoleKey.D2 && Cat.IsMajor)
                {
                    Console.WriteLine($"[{Cat.CategoryID}] {Cat.CategoryName} (Major)");
                }
                else if (Choice.Key == ConsoleKey.D3)
                {
                    string Severity = Cat.IsMajor ? "Major" : "Minor";
                    Console.WriteLine($"[{Cat.CategoryID}] {Cat.CategoryName} ({Severity})");
                }
            }

            Console.ReadKey();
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
            Console.Clear();
            Console.WriteLine("=== Search Student Records ===");
            Console.Write("Enter Student ID: ");
            string StudentID = Console.ReadLine();

            if (StudentID == "") return null;

            Student FoundStudent = Student.FindStudentByStudentNumber(StudentID);
            if (FoundStudent == null)
            {
                Console.WriteLine("Student Not Found In Database");
                Console.ReadKey();
                return null;
            }

            Console.Clear();
            Console.WriteLine($"Student Number: {FoundStudent.StudentNumber}");
            Console.WriteLine($"Full Name: {FoundStudent.Name}");
            Console.WriteLine($"NFC UID: {FoundStudent.UID}");
            Console.WriteLine($"Subjects: {string.Join(", ", FoundStudent.Subjects)}\n");

            Console.WriteLine("--- Attendance History ---");
            if (File.Exists(Attendance.AttendancePath))
            {
                foreach (string Line in File.ReadAllLines(Attendance.AttendancePath))
                {
                    string[] Parts = Line.Split('\t');
                    if (Parts[2] == FoundStudent.StudentNumber)
                    {
                        string StatusText = Parts.Length > 5 ? Parts[5] : "Time In";
                        Console.WriteLine($"{Parts[4]} | {StatusText} | {Parts[3]}");
                    }
                }
            }

            Console.WriteLine("\n--- Violation History ---");
            if (File.Exists(ViolationRecord.ViolationsPath))
            {
                foreach (string Line in File.ReadAllLines(ViolationRecord.ViolationsPath))
                {
                    string[] Parts = Line.Split('\t');
                    if (Parts[1] == FoundStudent.StudentNumber)
                    {
                        Console.WriteLine($"[{Parts[0]}] {Parts[3]} ({Parts[4]}) | Notes: {Parts[5]} | {Parts[6]}");
                    }
                }
            }

            Console.ReadKey();
            return FoundStudent;
        }
        public void ManageViolationCategories()
        {
            Console.Clear();
            Console.WriteLine("=== Manage Violation Categories ===");
            Console.WriteLine("Is it a Major Category?");
            Console.WriteLine("[1] Yes (Major)");
            Console.WriteLine("[2] No (Minor)");
            ConsoleKeyInfo TypeChoice = Console.ReadKey();

            bool IsMajorCategory;
            if (TypeChoice.Key == ConsoleKey.D1)
            {
                IsMajorCategory = true;
            }
            else if (TypeChoice.Key == ConsoleKey.D2)
            {
                IsMajorCategory = false;
            }
            else
            {
                return;
            }

            List<Violation> Categories = Violation.LoadCategories();

            Console.Clear();
            Console.WriteLine(IsMajorCategory ? "=== Manage Major Violation Category ===" : "=== Manage Minor Violation Category ===");
            for (int i = 0; i < Categories.Count; i++)
            {
                if (Categories[i].IsMajor == IsMajorCategory)
                {
                    Console.WriteLine($"[{Categories[i].CategoryID}] {Categories[i].CategoryName}");
                }
            }

            Console.WriteLine("\n[1] Add Category");
            Console.WriteLine("[2] Update Category");
            ConsoleKeyInfo ActionChoice = Console.ReadKey();

            if (ActionChoice.Key == ConsoleKey.D1)
            {
                Console.Write("\nNew Category Name: ");
                string NewName = Console.ReadLine();
                if (NewName != "")
                {
                    string NewID = (Categories.Count + 1).ToString();
                    Categories.Add(new Violation(NewID, NewName, IsMajorCategory));
                    Violation.SaveCategories(Categories);
                    Console.WriteLine("Category Added!");
                    Thread.Sleep(1000);
                }
            }
            else if (ActionChoice.Key == ConsoleKey.D2)
            {
                Console.Write("\nEnter Category ID to Update: ");
                string TargetID = Console.ReadLine();

                for (int i = 0; i < Categories.Count; i++)
                {
                    if (Categories[i].CategoryID == TargetID && Categories[i].IsMajor == IsMajorCategory)
                    {
                        Console.Write("Updated Category Name: ");
                        string UpdatedName = Console.ReadLine();
                        if (UpdatedName != "")
                        {
                            Categories[i].UpdateCategory(UpdatedName, IsMajorCategory);
                            Violation.SaveCategories(Categories);
                            Console.WriteLine("Category Updated!");
                            Thread.Sleep(1000);
                        }
                        break;
                    }
                }
            }
        }
        public void ManageViolationRecords()
        {
            if (!File.Exists(ViolationRecord.ViolationsPath))
            {
                Console.Clear();
                Console.WriteLine("No violation records found.");
                Console.ReadKey();
                return;
            }

            List<string> Lines = File.ReadAllLines(ViolationRecord.ViolationsPath).ToList();
            if (Lines.Count == 0)
            {
                Console.Clear();
                Console.WriteLine("No violation records found.");
                Console.ReadKey();
                return;
            }

            Console.Clear();
            Console.WriteLine("=== Manage Violation Records ===\n");
            foreach (string Line in Lines)
            {
                string[] Parts = Line.Split('\t');
                Console.WriteLine($"[{Parts[0]}] {Parts[1]} - {Parts[2]} | {Parts[3]} ({Parts[4]}) | Notes: {Parts[5]}");
            }

            Console.Write("\nEnter Record ID to Manage (or Enter to cancel): ");
            string TargetID = Console.ReadLine();
            if (TargetID == "") return;

            for (int i = 0; i < Lines.Count; i++)
            {
                string[] Parts = Lines[i].Split('\t');
                if (Parts[0] == TargetID)
                {
                    Console.WriteLine("[1] Edit Notes");
                    Console.WriteLine("[2] Delete Record");
                    ConsoleKeyInfo Choice = Console.ReadKey();

                    if (Choice.Key == ConsoleKey.D1)
                    {
                        Console.Write("\nNew Notes: ");
                        Parts[5] = Console.ReadLine();
                        Lines[i] = string.Join("\t", Parts);
                        File.WriteAllLines(ViolationRecord.ViolationsPath, Lines);
                        Console.WriteLine("Record Updated!");
                        Thread.Sleep(1000);
                    }
                    else if (Choice.Key == ConsoleKey.D2)
                    {
                        Lines.RemoveAt(i);
                        File.WriteAllLines(ViolationRecord.ViolationsPath, Lines);
                        Console.WriteLine("\nRecord Deleted!");
                        Thread.Sleep(1000);
                    }
                    break;
                }
            }
        }
        public Report GenerateViolationReport()
        {
            Report ViolationReport = new Report();
            ViolationReport.Generate();
            return ViolationReport;
        }
    }

    // ==================== STUDENT, ATTENDANCE & REPORT ====================

    public class Student
    {
        private int nfcCardUID;
        private bool isRegistered;

        private static string DatabasePath = "StudentDatabase.txt";

        public string UID { get; private set; }
        public string StudentNumber { get; private set; }
        public string Name { get; private set; }
        public string Section { get; private set; }
        public List<string> Subjects { get; private set; } = new List<string>();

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
                        StudentNumber = Parts[1],
                        Name = Parts[2],
                        Section = Parts[3],
                        isRegistered = true,
                        Subjects = Parts.Skip(4).ToList()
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
            if (!File.Exists(DatabasePath)) return null;

            foreach (string StudentLine in File.ReadAllLines(DatabasePath))
            {
                string[] Parts = StudentLine.Split('\t');

                if (StudentNum == Parts[1])
                {
                    Student Found = new Student
                    {
                        UID = Parts[0],
                        StudentNumber = Parts[1],
                        Name = Parts[2],
                        Section = Parts[3],
                        isRegistered = true,
                        Subjects = Parts.Skip(4).ToList()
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
        public bool ValidatedStudent(string SelectedClass = "")
        {
            if (!isRegistered) return false;

            string[] ClassParts = SelectedClass.Split('-');
            string RequiredSubject = ClassParts[0].Trim();
            string RequiredSection;

            if (ClassParts.Length > 1)
            {
                RequiredSection = ClassParts[1].Trim();
            }
            else
            {
                RequiredSection = "";
            }

            if (RequiredSection != "" && Section != RequiredSection)
            {
                return false;
            }

            bool HasSubject = false;
            foreach (string Subject in Subjects)
            {
                if (Subject == RequiredSubject)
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
        private string ProfessorUsername;

        public static string AttendancePath = "Attendance.txt";

        public Attendance(Student student, string subject, DateTime currentTime, string status, string professorUsername = "")
        {
            this.attendanceID = Guid.NewGuid().ToString();
            this.StudentInfo = student;
            this.SelectedSubject = subject;
            this.timestamp = currentTime;
            this.status = status;
            this.ProfessorUsername = professorUsername;
        }
        public void LogAttendanceTime()
        {
            string NewRecord = $"{StudentInfo.UID}\t{StudentInfo.Name}\t{StudentInfo.StudentNumber}\t{timestamp}\t{SelectedSubject}\t{status}\t{ProfessorUsername}\n";
            File.AppendAllText(AttendancePath, NewRecord);
        }
        public static string GetAttendanceAction(string StudentUID, string SelectedSubject, DateTime CurrentTime)
        {
            if (!File.Exists(AttendancePath)) return "Time In";

            bool HasTimedIn = false;
            bool HasTimedOut = false;
            bool IsOnCooldown = false;

            foreach (string RecordLine in File.ReadAllLines(AttendancePath))
            {
                string[] Parts = RecordLine.Split('\t');

                if (Parts[0] == StudentUID && Parts[4] == SelectedSubject)
                {
                    DateTime RecordedTime = DateTime.Parse(Parts[3]);

                    if (RecordedTime.Date == CurrentTime.Date)
                    {
                        TimeSpan Difference = CurrentTime - RecordedTime;
                        int MinutesPassed = (int)Difference.TotalMinutes;

                        if (MinutesPassed < 15)
                        {
                            IsOnCooldown = true;
                        }

                        if (Parts.Length > 5 && Parts[5] == "Time Out")
                        {
                            HasTimedOut = true;
                        }
                        else
                        {
                            HasTimedIn = true;
                        }
                    }
                }
            }

            if (HasTimedOut) return "Already Timed Out";
            if (IsOnCooldown) return "Cooldown";
            if (HasTimedIn) return "Time Out";
            return "Time In";
        }
        public static void DisplayStudentAttendance(Student FoundStudent)
        {
            Console.Clear();
            Console.WriteLine($"=== Attendance History: {FoundStudent.Name} ({FoundStudent.StudentNumber}) ===\n");
            int Count = 1;

            if (File.Exists(AttendancePath))
            {
                foreach (string Line in File.ReadAllLines(AttendancePath))
                {
                    string[] Parts = Line.Split('\t');
                    if (Parts[0] == FoundStudent.UID)
                    {
                        Console.WriteLine($"[{Count}] {Parts[4]} | {Parts[5]} | {Parts[3]}");
                        Count++;
                    }
                }
            }

            if (Count == 1)
            {
                Console.WriteLine("No attendance records found for this student.");
            }

            Console.ReadKey();
        }
    }
    public class Report
    {
        public static string ReportPath = "ViolationReport.txt";

        public void Generate()
        {
            Console.Clear();
            Console.WriteLine("=== Violation Summary Report ===\n");

            if (!File.Exists(ViolationRecord.ViolationsPath))
            {
                Console.WriteLine("No violation records found.");
                Console.ReadKey();
                return;
            }

            string[] Lines = File.ReadAllLines(ViolationRecord.ViolationsPath);
            int MinorCount = 0;
            int MajorCount = 0;

            foreach (string Line in Lines)
            {
                string[] Parts = Line.Split('\t');
                if (Parts[4] == "Major") MajorCount++;
                else MinorCount++;
            }

            string ReportText =
                $"Generated On: {DateTime.Now}\n" +
                $"Total Violations: {Lines.Length}\n" +
                $"Minor Violations: {MinorCount}\n" +
                $"Major Violations: {MajorCount}\n";

            Console.WriteLine(ReportText);
            File.WriteAllText(ReportPath, ReportText);
            Console.WriteLine($"Saved to {ReportPath}");
            Console.ReadKey();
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
        public static void DisplayStudentViolations(string StudentNum)
        {
            Console.Clear();
            Console.WriteLine($"=== Violations for Student {StudentNum} ===\n");

            if (!File.Exists(ViolationsPath))
            {
                Console.WriteLine("No violation records found.");
                Console.ReadKey();
                return;
            }

            string[] Lines = File.ReadAllLines(ViolationsPath);
            int Count = 0;

            foreach (string Line in Lines)
            {
                string[] Parts = Line.Split('\t');
                if (Parts[1] == StudentNum)
                {
                    Console.WriteLine($"[{Parts[0]}] {Parts[1]} - {Parts[2]} | {Parts[3]} ({Parts[4]}) | Notes: {Parts[5]} | {Parts[6]} (By: {Parts[7]})");
                    Count++;
                }
            }

            if (Count == 0)
            {
                Console.WriteLine("No violation records found for this student.");
            }

            Console.ReadKey();
        }
        public static void DisplayAllViolations()
        {
            Console.Clear();
            Console.WriteLine("=== All Student Violations ===\n");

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
        public static string CategoriesPath = "ViolationCategories.txt";

        public string CategoryID { get; private set; }
        public string CategoryName { get; private set; }
        public bool IsMajor { get; private set; }

        public Violation(string id, string name, bool isMajor)
        {
            this.CategoryID = id;
            this.CategoryName = name;
            this.IsMajor = isMajor;
        }
        public void UpdateCategory(string name, bool isMajor)
        {
            this.CategoryName = name;
            this.IsMajor = isMajor;
        }
        public static List<Violation> LoadCategories()
        {
            List<Violation> Categories = new List<Violation>();

            if (!File.Exists(CategoriesPath)) return Categories;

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

            if (Categories.Count == 0)
            {
                Console.Clear();
                Console.WriteLine("No Violation Categories Found.");
                Console.ReadKey();
                return null;
            }

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Select a Violation Category:");
                for (int i = 0; i < Categories.Count; i++)
                {
                    string Severity;

                    if (Categories[i].IsMajor)
                    {
                        Severity = "Major";
                    }
                    else
                    {
                        Severity = "Minor";
                    }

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
        public static void SaveCategories(List<Violation> Categories)
        {
            List<string> Lines = new List<string>();
            foreach (Violation Cat in Categories)
            {
                string MajorText = Cat.IsMajor ? "true" : "false";
                Lines.Add($"{Cat.CategoryID}\t{Cat.CategoryName}\t{MajorText}");
            }
            File.WriteAllLines(CategoriesPath, Lines);
        }
    }
}