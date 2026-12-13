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
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("  [X] NFC Reader Failed to Initialize!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.ReadKey(true);
                return;
            }

            while (true)
            {
                ShowStartScreen(Reader.Initialized());
                ConsoleKeyInfo StartChoice = Console.ReadKey(true);

                if (StartChoice.Key == ConsoleKey.D0 || StartChoice.Key == ConsoleKey.NumPad0)
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Clear();
                    break;
                }
                if (StartChoice.Key != ConsoleKey.D1 && StartChoice.Key != ConsoleKey.NumPad1)
                {
                    continue;
                }

                User CurrentUser = ShowLoginScreen();
                if (CurrentUser == null) continue;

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
                    "3958132419\t25-0040c\tSimon Matthew M. Songco\tBSIT 2B\tObject Oriented Programming\tPE3\tIC3\tQuantitative Methods\tPlatform Technologies",
                    "3956404035\t25-0073c\tRezdee David T. Navarro\tBSIT 2B\tObject Oriented Programming\tPE3\tIC3\tQuantitative Methods",
                    "3960319075\t25-0050c\tAldin Oliver D. Oseña\tBSIT 2B\tObject Oriented Programming\tPlatform Technologies\tIC3\tPE3",
                    "3957838291\t25-0090c\tKyle Dale E. Luces\tBSIT 2B\tPE3\tPlatform Technologies\tQuantitative Methods",
                    "2572121030\t25-0126c\tShan Andrei V. Quiambao\tBSIT 2B\tObject Oriented Programming\tPE3\tPlatform Technologies\tIC3",
                    "2992500983\t25-0121c\tAriane Lorraine L. Abante\tBSIT 2A\tObject Oriented Programming\tIntro To Database\tIC3\tQuantitative Methods",
                    "3958109123\t25-0120c\tArtignian Cedric C. Cuaresma\tBSIT 2A\tPE3\tReadings in Philippine History\tIC3",
                    "2571974374\t25-0098c\tKeeyan Izach S. Segismundo\tBSIT 2A\tObject Oriented Programming\tIntro To Database\tReadings in Philippine History\tPE3",
                    "3956497331\t25-0271c\tPaul Quincy P. Espineda\tBSIT 2A\tObject Oriented Programming\tIntro To Database\tPE3\tReadings in Philippine History\tIC3\tQuantitative Methods"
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

        static void ShowStartScreen(bool readerOnline)
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("              CAMPUS TAP - NFC ID SYSTEM              ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write("         Attendance & Student Violation Portal        ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.WriteLine("╠══════════════════════════════════════════════════════╣");
            Console.WriteLine("║                                                      ║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("   [1] Login to Account                               ");
            Console.WriteLine("║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write("   [0] Exit System                                    ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.WriteLine("║                                                      ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════╣");

            Console.Write("║");
            if (readerOnline)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("  Reader Status: ONLINE (READER-01)                   ");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("  Reader Status: OFFLINE                              ");
            }
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.WriteLine("╚══════════════════════════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("  Select Option: ");
        }
        static User ShowLoginScreen()
        {
            while (true)
            {
                Console.Clear();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("╔══════════════════════════════════════════════════════╗");
                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("               CAMPUS TAP - STAFF LOGIN               ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("    Leave Username blank and press Enter to go back   ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.WriteLine("╠══════════════════════════════════════════════════════╣");
                Console.WriteLine("║                                                      ║");

                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("   Username :                                         ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("   Password :                                         ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.WriteLine("║                                                      ║");
                Console.WriteLine("╚══════════════════════════════════════════════════════╝");
                Console.ForegroundColor = ConsoleColor.White;

                Console.SetCursorPosition(15, 5);
                Console.ForegroundColor = ConsoleColor.Cyan;
                string InputUsername = Console.ReadLine();
                Console.ForegroundColor = ConsoleColor.White;

                if (InputUsername == "")
                {
                    return null;
                }

                Console.SetCursorPosition(15, 6);
                Console.ForegroundColor = ConsoleColor.Cyan;
                string InputPassword = ReadMaskedPassword();
                Console.ForegroundColor = ConsoleColor.White;

                Console.SetCursorPosition(0, 9);
                User CurrentUser = User.Authenticate(InputUsername, InputPassword);

                if (CurrentUser != null)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"  [OK] Welcome, {CurrentUser.Username}! Role: {CurrentUser.Role}");
                    Console.ForegroundColor = ConsoleColor.White;
                    Thread.Sleep(1000);
                    return CurrentUser;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("  [X] Invalid Username or Password. Press any key to retry...");
                Console.ForegroundColor = ConsoleColor.White;
                Console.ReadKey(true);
            }
        }
        static string ReadMaskedPassword()
        {
            string password = "";
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter)
                {
                    break;
                }
                else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password = password.Substring(0, password.Length - 1);
                    Console.Write("\b \b");
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
            }
            return password;
        }

        static void ShowProfessorMenu(Professor Prof)
        {
            bool ProfMenu = true;

            while (ProfMenu)
            {
                Console.Clear();

                string Subtitle = $"  Logged in as: {Prof.Username} | Role: Professor";
                if (Subtitle.Length > 54)
                {
                    Subtitle = Subtitle.Substring(0, 54);
                }
                while (Subtitle.Length < 54)
                {
                    Subtitle = Subtitle + " ";
                }

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("╔══════════════════════════════════════════════════════╗");
                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("                 PROFESSOR DASHBOARD                  ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(Subtitle);
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.WriteLine("╠══════════════════════════════════════════════════════╣");
                Console.WriteLine("║                                                      ║");

                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("   [1] Start Attendance                               ");
                Console.WriteLine("║");

                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("   [2] View Class Attendance                          ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("   [3] View Student Attendance History                ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("   [4] Record Student Violation                       ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("   [5] View Student Violation Record                  ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("   [0] Logout                                         ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.WriteLine("║                                                      ║");
                Console.WriteLine("╚══════════════════════════════════════════════════════╝");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("  Select Option: ");

                ConsoleKeyInfo ProfChoice = Console.ReadKey(true);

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
                    case ConsoleKey.D0:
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

                string Subtitle = $"  Logged in as: {guard.Username} | Role: Guard";
                if (Subtitle.Length > 54)
                {
                    Subtitle = Subtitle.Substring(0, 54);
                }
                while (Subtitle.Length < 54)
                {
                    Subtitle = Subtitle + " ";
                }

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("╔══════════════════════════════════════════════════════╗");
                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("                CAMPUS GUARD DASHBOARD                ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(Subtitle);
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.WriteLine("╠══════════════════════════════════════════════════════╣");
                Console.WriteLine("║                                                      ║");

                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("   [1] Record Student Violation                       ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("   [2] View Student Violation Record                  ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("   [3] View Violation List                            ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("   [0] Logout                                         ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.WriteLine("║                                                      ║");
                Console.WriteLine("╚══════════════════════════════════════════════════════╝");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("  Select Option: ");

                ConsoleKeyInfo GuardChoice = Console.ReadKey(true);

                switch (GuardChoice.Key)
                {
                    case ConsoleKey.D1:
                    case ConsoleKey.NumPad1:
                        guard.RecordStudentViolation("", "");
                        break;
                    case ConsoleKey.D2:
                    case ConsoleKey.NumPad2:
                        guard.ViewViolationRecords();
                        break;
                    case ConsoleKey.D3:
                    case ConsoleKey.NumPad3:
                        guard.ViewViolationList();
                        break;
                    case ConsoleKey.D0:
                    case ConsoleKey.NumPad4:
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

                string Subtitle = $"  Logged in as: {admin.Username} | Role: Admin";
                if (Subtitle.Length > 54)
                {
                    Subtitle = Subtitle.Substring(0, 54);
                }
                while (Subtitle.Length < 54)
                {
                    Subtitle = Subtitle + " ";
                }

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("╔══════════════════════════════════════════════════════╗");
                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("               ADMINISTRATOR DASHBOARD                ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(Subtitle);
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.WriteLine("╠══════════════════════════════════════════════════════╣");
                Console.WriteLine("║                                                      ║");

                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("   [1] View All Violations                            ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("   [2] Search Student Records                         ");
                Console.WriteLine("║");

                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("   [3] Manage Violation Categories                    ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("   [4] Manage Violation Records                       ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("   [5] Generate Violation Reports                     ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("   [0] Logout                                         ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.WriteLine("║                                                      ║");
                Console.WriteLine("╚══════════════════════════════════════════════════════╝");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("  Select Option: ");

                ConsoleKeyInfo AdminChoice = Console.ReadKey(true);

                switch (AdminChoice.Key)
                {
                    case ConsoleKey.D1:
                    case ConsoleKey.NumPad1:
                        admin.ViewViolationRecords();
                        break;
                    case ConsoleKey.D2:
                    case ConsoleKey.NumPad2:
                        admin.SearchStudentRecords();
                        break;
                    case ConsoleKey.D3:
                    case ConsoleKey.NumPad3:
                        admin.ManageViolationCategories();
                        break;
                    case ConsoleKey.D4:
                    case ConsoleKey.NumPad4:
                        admin.ManageViolationRecords();
                        break;
                    case ConsoleKey.D5:
                    case ConsoleKey.NumPad5:
                        admin.GenerateViolationReport();
                        break;
                    case ConsoleKey.D0:
                    case ConsoleKey.NumPad6:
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
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("  Tap ID Card (or Enter to cancel): ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            string input = Console.ReadLine();
            Console.ForegroundColor = ConsoleColor.White;
            return input;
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
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  [!] No Subjects Assigned.");
                Console.ForegroundColor = ConsoleColor.White;
                Console.ReadKey(true);
                return "";
            }

            if (ProfSubjects.Count == 1)
            {
                return ProfSubjects[0];
            }

            while (true)
            {
                Console.Clear();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("╔══════════════════════════════════════════════════════╗");
                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("                SELECT ASSIGNED CLASS                 ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write("                Press Enter to go back                ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.WriteLine("╠══════════════════════════════════════════════════════╣");
                Console.WriteLine("║                                                      ║");

                for (int i = 0; i < ProfSubjects.Count; i++)
                {
                    string LineText = $"   [{i + 1}] {ProfSubjects[i]}";
                    if (LineText.Length > 54)
                    {
                        LineText = LineText.Substring(0, 54);
                    }
                    while (LineText.Length < 54)
                    {
                        LineText = LineText + " ";
                    }

                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write("║");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write(LineText);
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("║");
                }

                Console.WriteLine("║                                                      ║");
                Console.WriteLine("╚══════════════════════════════════════════════════════╝");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("  Choice: ");
                Console.ForegroundColor = ConsoleColor.Cyan;

                ConsoleKeyInfo Choice = Console.ReadKey();
                Console.ForegroundColor = ConsoleColor.White;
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
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("  [X] Invalid Choice!");
                        Console.ForegroundColor = ConsoleColor.White;
                        Thread.Sleep(1000);
                    }
                }
                catch
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("  [X] Invalid Choice!");
                    Console.ForegroundColor = ConsoleColor.White;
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

                string ClassHeader = classID;
                if (ClassHeader.Length > 50)
                {
                    ClassHeader = ClassHeader.Substring(0, 50);
                }

                int LeftSpaces = (54 - ClassHeader.Length) / 2;
                string CenteredClass = "";
                for (int i = 0; i < LeftSpaces; i++)
                {
                    CenteredClass = CenteredClass + " ";
                }
                CenteredClass = CenteredClass + ClassHeader;
                while (CenteredClass.Length < 54)
                {
                    CenteredClass = CenteredClass + " ";
                }

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("╔══════════════════════════════════════════════════════╗");
                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("               LIVE ATTENDANCE SCANNER                ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(CenteredClass);
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.WriteLine("╠══════════════════════════════════════════════════════╣");
                Console.WriteLine("║                                                      ║");

                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("   Status : Ready for NFC Card Tap                    ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write("   Action : Leave blank & press Enter to stop         ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.WriteLine("║                                                      ║");
                Console.WriteLine("╚══════════════════════════════════════════════════════╝");
                Console.ForegroundColor = ConsoleColor.White;

                string IdCard = Reader.ReadStudentID();

                if (IdCard == "") break;

                LastRecord = ProcessStudentScan(IdCard, classID);
            }

            return LastRecord;
        }
        private Attendance ProcessStudentScan(string IdCard, string SelectedSubject)
        {
            Student FoundStudent = Student.FindStudentByUID(IdCard);

            Console.WriteLine();

            if (FoundStudent == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("  [X] Student Not Found In Database!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.ReadKey(true);
                return null;
            }

            if (!FoundStudent.ValidatedStudent(SelectedSubject))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  [X] Denied! {FoundStudent.Name} is not enrolled in {SelectedSubject}.");
                Console.ForegroundColor = ConsoleColor.White;
                Thread.Sleep(1200);
                return null;
            }

            DateTime CurrentTime = DateTime.Now;
            Attendance Record = null;
            string ActionType = Attendance.GetAttendanceAction(FoundStudent.UID, SelectedSubject, CurrentTime);

            if (ActionType == "Already Timed Out")
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"  [!] {FoundStudent.Name} ({FoundStudent.StudentNumber}) Already Timed Out Today!");
                Console.ForegroundColor = ConsoleColor.White;
            }
            else if (ActionType == "Cooldown")
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"  [!] Cooldown Active! Cannot Scan {FoundStudent.Name} Again Yet.");
                Console.ForegroundColor = ConsoleColor.White;
            }
            else
            {
                Record = new Attendance(FoundStudent, SelectedSubject, CurrentTime, ActionType, Username);
                Record.LogAttendanceTime();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"  [OK] {FoundStudent.Name} ({FoundStudent.StudentNumber}) - {ActionType} Recorded!");
                Console.ForegroundColor = ConsoleColor.White;
            }

            Thread.Sleep(1200);
            return Record;
        }
        public List<Attendance> ViewClassAttendance(string classID)
        {
            Console.Clear();

            string ClassHeader = classID;
            if (ClassHeader.Length > 50)
            {
                ClassHeader = ClassHeader.Substring(0, 50);
            }

            int LeftSpaces = (54 - ClassHeader.Length) / 2;
            string CenteredClass = "";
            for (int i = 0; i < LeftSpaces; i++)
            {
                CenteredClass = CenteredClass + " ";
            }
            CenteredClass = CenteredClass + ClassHeader;
            while (CenteredClass.Length < 54)
            {
                CenteredClass = CenteredClass + " ";
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("                 CLASS ATTENDANCE LOG                 ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write(CenteredClass);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.WriteLine("╚══════════════════════════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();

            int Count = 1;

            if (File.Exists(Attendance.AttendancePath))
            {
                foreach (string AttendanceLine in File.ReadAllLines(Attendance.AttendancePath))
                {
                    string[] Parts = AttendanceLine.Split('\t');

                    if (Parts[4] == classID)
                    {
                        if (Parts[5] == "Time In")
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Cyan;
                        }
                        Console.WriteLine($"  [{Count}] {Parts[2]} - {Parts[1]} | {Parts[5]} | {Parts[3]}");
                        Console.ForegroundColor = ConsoleColor.White;
                        Count++;
                    }
                }
            }

            if (Count == 1)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  [!] No attendance records found for this subject.");
                Console.ForegroundColor = ConsoleColor.White;
            }

            Console.WriteLine("\n  Press any key to return...");
            Console.ReadKey(true);
            return new List<Attendance>();
        }
        public void ViewStudentAttendanceHistory()
        {
            NFCReader Reader = new NFCReader();

            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("              STUDENT ATTENDANCE HISTORY              ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write("           Tap student NFC ID card to search          ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.WriteLine("╚══════════════════════════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.White;

            string IdCard = Reader.ReadStudentID();
            if (IdCard == "") return;

            Student FoundStudent = Student.FindStudentByUID(IdCard);
            if (FoundStudent == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("  [X] Student Not Found In Database!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.ReadKey(true);
                return;
            }

            Attendance.DisplayStudentAttendance(FoundStudent);
        }
        public ViolationRecord RecordStudentViolation(string studentID, string notes)
        {
            NFCReader Reader = new NFCReader();

            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("               RECORD STUDENT VIOLATION               ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write("             Identify student via NFC card            ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.WriteLine("╚══════════════════════════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.White;

            string IdCard = Reader.ReadStudentID();
            if (IdCard == "") return null;

            Student FoundStudent = Student.FindStudentByUID(IdCard);

            if (FoundStudent == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("  [X] Student Not Found In Database!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.ReadKey(true);
                return null;
            }

            Violation SelectedViolation = Violation.SelectViolation();
            if (SelectedViolation == null) return null;

            Console.Clear();

            string StudentLine = $"   Student   : {FoundStudent.Name} ({FoundStudent.StudentNumber})";
            if (StudentLine.Length > 54)
            {
                StudentLine = StudentLine.Substring(0, 54);
            }
            while (StudentLine.Length < 54)
            {
                StudentLine = StudentLine + " ";
            }

            string ViolLine = $"   Violation : {SelectedViolation.CategoryName}";
            if (ViolLine.Length > 54)
            {
                ViolLine = ViolLine.Substring(0, 54);
            }
            while (ViolLine.Length < 54)
            {
                ViolLine = ViolLine + " ";
            }

            string SeverityText;
            if (SelectedViolation.IsMajor)
            {
                SeverityText = "MAJOR";
            }
            else
            {
                SeverityText = "Minor";
            }
            string SevLine = $"   Severity  : {SeverityText}";
            while (SevLine.Length < 54)
            {
                SevLine = SevLine + " ";
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("              CONFIRM VIOLATION DETAILS               ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.WriteLine("╠══════════════════════════════════════════════════════╣");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(StudentLine);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(ViolLine);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.Write("║");
            if (SelectedViolation.IsMajor)
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Gray;
            }
            Console.Write(SevLine);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.WriteLine("╚══════════════════════════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.White;

            if (notes == "")
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("  Incident Notes: ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                notes = Console.ReadLine();
                Console.ForegroundColor = ConsoleColor.White;
            }

            ViolationRecord Record = new ViolationRecord(FoundStudent, SelectedViolation, DateTime.Now, Username);
            Record.AddNotes(notes);
            Record.LogViolation();

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("  [OK] Violation Recorded!");
            Console.ForegroundColor = ConsoleColor.White;
            Thread.Sleep(1200);
            return Record;
        }
        public void ViewStudentViolation(string studentID)
        {
            NFCReader Reader = new NFCReader();

            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("               VIEW STUDENT VIOLATIONS                ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write("           Tap student NFC ID card to search          ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.WriteLine("╚══════════════════════════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.White;

            string IdCard = Reader.ReadStudentID();
            if (IdCard == "") return;

            Student FoundStudent = Student.FindStudentByUID(IdCard);

            if (FoundStudent == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("  [X] Student Not Found In Database!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.ReadKey(true);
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

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("               RECORD STUDENT VIOLATION               ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write("             Identify student via NFC card            ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.WriteLine("╚══════════════════════════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.White;

            string IdCard = Reader.ReadStudentID();
            if (IdCard == "") return null;

            Student FoundStudent = Student.FindStudentByUID(IdCard);

            if (FoundStudent == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("  [X] Student Not Found In Database!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.ReadKey(true);
                return null;
            }

            Violation SelectedViolation = Violation.SelectViolation();
            if (SelectedViolation == null) return null;

            Console.Clear();

            string StudentLine = $"   Student   : {FoundStudent.Name} ({FoundStudent.StudentNumber})";
            if (StudentLine.Length > 54)
            {
                StudentLine = StudentLine.Substring(0, 54);
            }
            while (StudentLine.Length < 54)
            {
                StudentLine = StudentLine + " ";
            }

            string ViolLine = $"   Violation : {SelectedViolation.CategoryName}";
            if (ViolLine.Length > 54)
            {
                ViolLine = ViolLine.Substring(0, 54);
            }
            while (ViolLine.Length < 54)
            {
                ViolLine = ViolLine + " ";
            }

            string SeverityText;
            if (SelectedViolation.IsMajor)
            {
                SeverityText = "MAJOR";
            }
            else
            {
                SeverityText = "Minor";
            }
            string SevLine = $"   Severity  : {SeverityText}";
            while (SevLine.Length < 54)
            {
                SevLine = SevLine + " ";
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("              CONFIRM VIOLATION DETAILS               ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.WriteLine("╠══════════════════════════════════════════════════════╣");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(StudentLine);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(ViolLine);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.Write("║");
            if (SelectedViolation.IsMajor)
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Gray;
            }
            Console.Write(SevLine);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.WriteLine("╚══════════════════════════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.White;

            if (notes == "")
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("  Incident Notes: ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                notes = Console.ReadLine();
                Console.ForegroundColor = ConsoleColor.White;
            }

            ViolationRecord Record = new ViolationRecord(FoundStudent, SelectedViolation, DateTime.Now, Username);
            Record.AddNotes(notes);
            Record.LogViolation();

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("  [OK] Violation Recorded!");
            Console.ForegroundColor = ConsoleColor.White;
            Thread.Sleep(1200);
            return Record;
        }
        public List<ViolationRecord> ViewViolationRecords()
        {
            NFCReader Reader = new NFCReader();

            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("               VIEW STUDENT VIOLATIONS                ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write("           Tap student NFC ID card to search          ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.WriteLine("╚══════════════════════════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.White;

            string IdCard = Reader.ReadStudentID();
            if (IdCard == "") return new List<ViolationRecord>();

            Student FoundStudent = Student.FindStudentByUID(IdCard);
            if (FoundStudent == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("  [X] Student Not Found In Database!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.ReadKey(true);
                return new List<ViolationRecord>();
            }

            ViolationRecord.DisplayStudentViolations(FoundStudent.StudentNumber);
            return new List<ViolationRecord>();
        }
        public void ViewViolationList()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("                 VIOLATION CATEGORIES                 ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write("              Filter offenses by severity             ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.WriteLine("╠══════════════════════════════════════════════════════╣");
            Console.WriteLine("║                                                      ║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("   [1] Minor Violations                               ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("   [2] Major Violations                               ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("   [3] All Violations                                 ");
            Console.WriteLine("║");

            Console.WriteLine("║                                                      ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("  Select Option: ");

            ConsoleKeyInfo Choice = Console.ReadKey(true);

            List<Violation> Categories = Violation.LoadCategories();
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("               VIOLATION CATEGORY LIST                ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");
            Console.WriteLine("╚══════════════════════════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();

            foreach (Violation Cat in Categories)
            {
                if ((Choice.Key == ConsoleKey.D1 || Choice.Key == ConsoleKey.NumPad1) && !Cat.IsMajor)
                {
                    Console.WriteLine($"  [{Cat.CategoryID}] {Cat.CategoryName} (Minor)");
                }
                else if ((Choice.Key == ConsoleKey.D2 || Choice.Key == ConsoleKey.NumPad2) && Cat.IsMajor)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"  [{Cat.CategoryID}] {Cat.CategoryName} (Major)");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                else if (Choice.Key == ConsoleKey.D3 || Choice.Key == ConsoleKey.NumPad3)
                {
                    string Severity;
                    if (Cat.IsMajor)
                    {
                        Severity = "Major";
                        Console.ForegroundColor = ConsoleColor.Red;
                    }
                    else
                    {
                        Severity = "Minor";
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    Console.WriteLine($"  [{Cat.CategoryID}] {Cat.CategoryName} ({Severity})");
                    Console.ForegroundColor = ConsoleColor.White;
                }
            }

            Console.WriteLine("\n  Press any key to return...");
            Console.ReadKey(true);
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

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("                SEARCH STUDENT RECORDS                ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write("        Lookup profile, attendance & violations       ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.WriteLine("╚══════════════════════════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("  Enter Student ID (e.g., 25-0120c): ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            string StudentID = Console.ReadLine();
            Console.ForegroundColor = ConsoleColor.White;

            if (StudentID == "") return null;

            Student FoundStudent = Student.FindStudentByStudentNumber(StudentID);
            if (FoundStudent == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("  [X] Student Not Found In Database!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.ReadKey(true);
                return null;
            }

            Console.Clear();

            int LeftSpaces = (54 - FoundStudent.StudentNumber.Length) / 2;
            string CenteredID = "";
            for (int i = 0; i < LeftSpaces; i++)
            {
                CenteredID = CenteredID + " ";
            }
            CenteredID = CenteredID + FoundStudent.StudentNumber;
            while (CenteredID.Length < 54)
            {
                CenteredID = CenteredID + " ";
            }

            string NameLine = $"   Full Name : {FoundStudent.Name}";
            if (NameLine.Length > 54)
            {
                NameLine = NameLine.Substring(0, 54);
            }
            while (NameLine.Length < 54)
            {
                NameLine = NameLine + " ";
            }

            string SecLine = $"   Section   : {FoundStudent.Section}";
            if (SecLine.Length > 54)
            {
                SecLine = SecLine.Substring(0, 54);
            }
            while (SecLine.Length < 54)
            {
                SecLine = SecLine + " ";
            }

            string SubjRaw = $"   Subjects  : {string.Join(", ", FoundStudent.Subjects)}";
            if (SubjRaw.Length > 54)
            {
                SubjRaw = SubjRaw.Substring(0, 54);
            }
            while (SubjRaw.Length < 54)
            {
                SubjRaw = SubjRaw + " ";
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("                   STUDENT PROFILE                    ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write(CenteredID);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.WriteLine("╠══════════════════════════════════════════════════════╣");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(NameLine);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write(SecLine);
            Console.WriteLine("║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(SubjRaw);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.WriteLine("╚══════════════════════════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.White;

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n  --- Attendance History ---");
            Console.ForegroundColor = ConsoleColor.White;
            if (File.Exists(Attendance.AttendancePath))
            {
                foreach (string Line in File.ReadAllLines(Attendance.AttendancePath))
                {
                    string[] Parts = Line.Split('\t');
                    if (Parts[2] == FoundStudent.StudentNumber)
                    {
                        string StatusText;
                        if (Parts.Length > 5)
                        {
                            StatusText = Parts[5];
                        }
                        else
                        {
                            StatusText = "Time In";
                        }
                        Console.WriteLine($"  {Parts[4]} | {StatusText} | {Parts[3]}");
                    }
                }
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n  --- Violation History ---");
            Console.ForegroundColor = ConsoleColor.White;
            if (File.Exists(ViolationRecord.ViolationsPath))
            {
                foreach (string Line in File.ReadAllLines(ViolationRecord.ViolationsPath))
                {
                    string[] Parts = Line.Split('\t');
                    if (Parts[1] == FoundStudent.StudentNumber)
                    {
                        Console.WriteLine($"  [{Parts[0]}] {Parts[3]} ({Parts[4]}) | Notes: {Parts[5]} | {Parts[6]}");
                    }
                }
            }

            Console.WriteLine("\n  Press any key to return...");
            Console.ReadKey(true);
            return FoundStudent;
        }
        public void ManageViolationCategories()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("             MANAGE VIOLATION CATEGORIES              ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write("           Select severity level to configure         ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.WriteLine("╠══════════════════════════════════════════════════════╣");
            Console.WriteLine("║                                                      ║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("   [1] Major Categories                               ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("   [2] Minor Categories                               ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.WriteLine("║                                                      ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("  Select Option: ");

            ConsoleKeyInfo TypeChoice = Console.ReadKey(true);

            bool IsMajorCategory;
            if (TypeChoice.Key == ConsoleKey.D1 || TypeChoice.Key == ConsoleKey.NumPad1)
            {
                IsMajorCategory = true;
            }
            else if (TypeChoice.Key == ConsoleKey.D2 || TypeChoice.Key == ConsoleKey.NumPad2)
            {
                IsMajorCategory = false;
            }
            else
            {
                return;
            }

            List<Violation> Categories = Violation.LoadCategories();

            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.White;
            if (IsMajorCategory)
            {
                Console.Write("              MAJOR VIOLATION CATEGORIES              ");
            }
            else
            {
                Console.Write("              MINOR VIOLATION CATEGORIES              ");
            }
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");
            Console.WriteLine("╚══════════════════════════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();

            for (int i = 0; i < Categories.Count; i++)
            {
                if (Categories[i].IsMajor == IsMajorCategory)
                {
                    Console.WriteLine($"  [{Categories[i].CategoryID}] {Categories[i].CategoryName}");
                }
            }

            Console.WriteLine("\n  [1] Add Category");
            Console.WriteLine("  [2] Update Category");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("  Choice: ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            ConsoleKeyInfo ActionChoice = Console.ReadKey();
            Console.ForegroundColor = ConsoleColor.White;

            if (ActionChoice.Key == ConsoleKey.D1 || ActionChoice.Key == ConsoleKey.NumPad1)
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("  New Category Name: ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                string NewName = Console.ReadLine();
                Console.ForegroundColor = ConsoleColor.White;
                if (NewName != "")
                {
                    string NewID = (Categories.Count + 1).ToString();
                    Categories.Add(new Violation(NewID, NewName, IsMajorCategory));
                    Violation.SaveCategories(Categories);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("  [OK] Category Added!");
                    Console.ForegroundColor = ConsoleColor.White;
                    Thread.Sleep(1000);
                }
            }
            else if (ActionChoice.Key == ConsoleKey.D2 || ActionChoice.Key == ConsoleKey.NumPad2)
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("  Enter Category ID to Update: ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                string TargetID = Console.ReadLine();
                Console.ForegroundColor = ConsoleColor.White;

                for (int i = 0; i < Categories.Count; i++)
                {
                    if (Categories[i].CategoryID == TargetID && Categories[i].IsMajor == IsMajorCategory)
                    {
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write("  Updated Category Name: ");
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        string UpdatedName = Console.ReadLine();
                        Console.ForegroundColor = ConsoleColor.White;
                        if (UpdatedName != "")
                        {
                            Categories[i].UpdateCategory(UpdatedName, IsMajorCategory);
                            Violation.SaveCategories(Categories);
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("  [OK] Category Updated!");
                            Console.ForegroundColor = ConsoleColor.White;
                            Thread.Sleep(1000);
                        }
                        break;
                    }
                }
            }
        }
        public void ManageViolationRecords()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("               MANAGE VIOLATION RECORDS               ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write("       Edit notes or delete recorded violations       ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.WriteLine("╚══════════════════════════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();

            if (!File.Exists(ViolationRecord.ViolationsPath))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  [!] No violation records found.");
                Console.ForegroundColor = ConsoleColor.White;
                Console.ReadKey(true);
                return;
            }

            List<string> Lines = File.ReadAllLines(ViolationRecord.ViolationsPath).ToList();
            if (Lines.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  [!] No violation records found.");
                Console.ForegroundColor = ConsoleColor.White;
                Console.ReadKey(true);
                return;
            }

            foreach (string Line in Lines)
            {
                string[] Parts = Line.Split('\t');
                if (Parts[4] == "Major")
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.White;
                }
                Console.WriteLine($"  [{Parts[0]}] {Parts[1]} - {Parts[2]} | {Parts[3]} ({Parts[4]}) | Notes: {Parts[5]}");
                Console.ForegroundColor = ConsoleColor.White;
            }

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("  Enter Record ID to Manage (or Enter to cancel): ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            string TargetID = Console.ReadLine();
            Console.ForegroundColor = ConsoleColor.White;

            if (TargetID == "") return;

            bool Found = false;
            for (int i = 0; i < Lines.Count; i++)
            {
                string[] Parts = Lines[i].Split('\t');
                if (Parts[0] == TargetID)
                {
                    Found = true;
                    Console.WriteLine("\n  [1] Edit Notes");
                    Console.WriteLine("  [2] Delete Record");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("  Choice: ");

                    ConsoleKeyInfo Choice = Console.ReadKey(true);
                    Console.WriteLine();

                    if (Choice.Key == ConsoleKey.D1 || Choice.Key == ConsoleKey.NumPad1)
                    {
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write("  New Notes: ");
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Parts[5] = Console.ReadLine();
                        Console.ForegroundColor = ConsoleColor.White;

                        Lines[i] = string.Join("\t", Parts);
                        File.WriteAllLines(ViolationRecord.ViolationsPath, Lines);

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("  [OK] Record Updated!");
                        Console.ForegroundColor = ConsoleColor.White;
                        Thread.Sleep(1000);
                    }
                    else if (Choice.Key == ConsoleKey.D2 || Choice.Key == ConsoleKey.NumPad2)
                    {
                        Lines.RemoveAt(i);
                        File.WriteAllLines(ViolationRecord.ViolationsPath, Lines);

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("  [OK] Record Deleted!");
                        Console.ForegroundColor = ConsoleColor.White;
                        Thread.Sleep(1000);
                    }
                    break;
                }
            }

            if (!Found)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("  [X] Record ID not found.");
                Console.ForegroundColor = ConsoleColor.White;
                Thread.Sleep(1000);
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

            string HeaderSub = $"{FoundStudent.Name} ({FoundStudent.StudentNumber})";
            if (HeaderSub.Length > 52)
            {
                HeaderSub = HeaderSub.Substring(0, 52);
            }

            int LeftSpaces = (54 - HeaderSub.Length) / 2;
            string CenteredSub = "";
            for (int i = 0; i < LeftSpaces; i++)
            {
                CenteredSub = CenteredSub + " ";
            }
            CenteredSub = CenteredSub + HeaderSub;
            while (CenteredSub.Length < 54)
            {
                CenteredSub = CenteredSub + " ";
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("              STUDENT ATTENDANCE HISTORY              ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write(CenteredSub);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.WriteLine("╚══════════════════════════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();

            int Count = 1;

            if (File.Exists(AttendancePath))
            {
                foreach (string Line in File.ReadAllLines(AttendancePath))
                {
                    string[] Parts = Line.Split('\t');
                    if (Parts[0] == FoundStudent.UID)
                    {
                        Console.WriteLine($"  [{Count}] {Parts[4]} | {Parts[5]} | {Parts[3]}");
                        Count++;
                    }
                }
            }

            if (Count == 1)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  [!] No attendance records found for this student.");
                Console.ForegroundColor = ConsoleColor.White;
            }

            Console.WriteLine("\n  Press any key to return...");
            Console.ReadKey(true);
        }
    }
    public class Report
    {
        public static string ReportPath = "ViolationReport.txt";

        public void Generate()
        {
            Console.Clear();

            string DateHeader = DateTime.Now.ToString("MMMM dd, yyyy hh:mm tt");
            int LeftSpaces = (54 - DateHeader.Length) / 2;
            string CenteredDate = "";
            for (int i = 0; i < LeftSpaces; i++)
            {
                CenteredDate = CenteredDate + " ";
            }
            CenteredDate = CenteredDate + DateHeader;
            while (CenteredDate.Length < 54)
            {
                CenteredDate = CenteredDate + " ";
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("               VIOLATION SUMMARY REPORT               ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write(CenteredDate);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            if (!File.Exists(ViolationRecord.ViolationsPath))
            {
                Console.WriteLine("╚══════════════════════════════════════════════════════╝");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  [!] No violation records found.");
                Console.ForegroundColor = ConsoleColor.White;
                Console.ReadKey(true);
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

            string TotalLine = $"   Total Violations : {Lines.Length}";
            while (TotalLine.Length < 54)
            {
                TotalLine = TotalLine + " ";
            }

            string MinorLine = $"   Minor Violations : {MinorCount}";
            while (MinorLine.Length < 54)
            {
                MinorLine = MinorLine + " ";
            }

            string MajorLine = $"   Major Violations : {MajorCount}";
            while (MajorLine.Length < 54)
            {
                MajorLine = MajorLine + " ";
            }

            Console.WriteLine("╠══════════════════════════════════════════════════════╣");
            Console.WriteLine("║                                                      ║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write(TotalLine);
            Console.WriteLine("║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(MinorLine);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write(MajorLine);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.WriteLine("║                                                      ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════╝");

            string ReportText =
                $"Generated On: {DateTime.Now}\n" +
                $"Total Violations: {Lines.Length}\n" +
                $"Minor Violations: {MinorCount}\n" +
                $"Major Violations: {MajorCount}\n";

            File.WriteAllText(ReportPath, ReportText);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  [OK] Saved to {ReportPath}");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n  Press any key to return...");
            Console.ReadKey(true);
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
            string Severity;
            if (ViolationInfo.IsMajor)
            {
                Severity = "Major";
            }
            else
            {
                Severity = "Minor";
            }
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

            string SubText = $"Student ID: {StudentNum}";
            int LeftSpaces = (54 - SubText.Length) / 2;
            string CenteredSub = "";
            for (int i = 0; i < LeftSpaces; i++)
            {
                CenteredSub = CenteredSub + " ";
            }
            CenteredSub = CenteredSub + SubText;
            while (CenteredSub.Length < 54)
            {
                CenteredSub = CenteredSub + " ";
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("              STUDENT VIOLATION HISTORY               ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write(CenteredSub);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.WriteLine("╚══════════════════════════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();

            if (!File.Exists(ViolationsPath))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  [!] No violation records found.");
                Console.ForegroundColor = ConsoleColor.White;
                Console.ReadKey(true);
                return;
            }

            string[] Lines = File.ReadAllLines(ViolationsPath);
            int Count = 0;

            foreach (string Line in Lines)
            {
                string[] Parts = Line.Split('\t');
                if (Parts[1] == StudentNum)
                {
                    if (Parts[4] == "Major")
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    Console.WriteLine($"  [{Parts[0]}] {Parts[1]} - {Parts[2]} | {Parts[3]} ({Parts[4]}) | Notes: {Parts[5]} | {Parts[6]} (By: {Parts[7]})");
                    Console.ForegroundColor = ConsoleColor.White;
                    Count++;
                }
            }

            if (Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  [!] No violation records found for this student.");
                Console.ForegroundColor = ConsoleColor.White;
            }

            Console.WriteLine("\n  Press any key to return...");
            Console.ReadKey(true);
        }
        public static void DisplayAllViolations()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("               ALL RECORDED VIOLATIONS                ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.Write("║");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write("             Campus-wide disciplinary log             ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║");

            Console.WriteLine("╚══════════════════════════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();

            if (!File.Exists(ViolationsPath))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  [!] No violation records found.");
                Console.ForegroundColor = ConsoleColor.White;
                Console.ReadKey(true);
                return;
            }

            string[] Lines = File.ReadAllLines(ViolationsPath);
            if (Lines.Length == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  [!] No violation records found.");
                Console.ForegroundColor = ConsoleColor.White;
                Console.ReadKey(true);
                return;
            }

            foreach (string Line in Lines)
            {
                string[] Parts = Line.Split('\t');
                if (Parts[4] == "Major")
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.White;
                }
                Console.WriteLine($"  [{Parts[0]}] {Parts[1]} - {Parts[2]} | {Parts[3]} ({Parts[4]}) | Notes: {Parts[5]} | {Parts[6]} (By: {Parts[7]})");
                Console.ForegroundColor = ConsoleColor.White;
            }

            Console.WriteLine("\n  Press any key to return...");
            Console.ReadKey(true);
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
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  [!] No Violation Categories Found.");
                Console.ForegroundColor = ConsoleColor.White;
                Console.ReadKey(true);
                return null;
            }

            while (true)
            {
                Console.Clear();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("╔══════════════════════════════════════════════════════╗");
                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("              SELECT VIOLATION CATEGORY               ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write("          Leave blank & press Enter to cancel         ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║");

                Console.WriteLine("╚══════════════════════════════════════════════════════╝");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();

                for (int i = 0; i < Categories.Count; i++)
                {
                    string Severity;
                    if (Categories[i].IsMajor)
                    {
                        Severity = "Major";
                        Console.ForegroundColor = ConsoleColor.Red;
                    }
                    else
                    {
                        Severity = "Minor";
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    Console.WriteLine($"  [{i + 1}] {Categories[i].CategoryName} ({Severity})");
                    Console.ForegroundColor = ConsoleColor.White;
                }

                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("  Choice: ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                string Input = Console.ReadLine();
                Console.ForegroundColor = ConsoleColor.White;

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
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("  [X] Invalid Choice!");
                        Console.ForegroundColor = ConsoleColor.White;
                        Thread.Sleep(1000);
                    }
                }
                catch
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("  [X] Invalid Choice!");
                    Console.ForegroundColor = ConsoleColor.White;
                    Thread.Sleep(1000);
                }
            }
        }
        public static void SaveCategories(List<Violation> Categories)
        {
            List<string> Lines = new List<string>();
            foreach (Violation Cat in Categories)
            {
                string MajorText;
                if (Cat.IsMajor)
                {
                    MajorText = "true";
                }
                else
                {
                    MajorText = "false";
                }
                Lines.Add($"{Cat.CategoryID}\t{Cat.CategoryName}\t{MajorText}");
            }
            File.WriteAllLines(CategoriesPath, Lines);
        }
    }
}