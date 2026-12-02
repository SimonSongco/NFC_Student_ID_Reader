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
            AttendanceSystem System = new AttendanceSystem();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Username: ");
                string InputUsername = Console.ReadLine();

                Console.WriteLine("Password: ");
                string InputPassword = Console.ReadLine();

                User CurrentUser = System.Login(InputUsername, InputPassword);

                if (CurrentUser == null)
                {
                    Console.WriteLine("Invalid Username or Password!");
                    Console.ReadKey();
                    continue;
                }

                switch (CurrentUser.Role)
                {
                    case "Professor":
                        ShowProfessorMenu(System, CurrentUser);
                        break;
                    case "Guard":
                        break;
                    case "Admin":
                        break;
                }
            }
        }

        static void ShowProfessorMenu(AttendanceSystem System, User Prof)
        {
            Console.Clear();
            Console.WriteLine("[1] Start Attendance");
            Console.WriteLine("[2] View Class Attendance");
            Console.WriteLine("[3] View Student Attendance History");
            Console.WriteLine("[4] Record Student Violation");
            Console.WriteLine("[5] Search Student");
            Console.WriteLine("[6] Logout");
            ConsoleKeyInfo ProfChoice = Console.ReadKey();

                    switch (ProfChoice.Key)
                    {
                        case ConsoleKey.D1:
                            while (true)
                            {
                                Console.Clear();
                                Console.Write("Tap ID Card: ");
                                string IdCard = Console.ReadLine();
                                bool StudentFound = false;
                                bool StudentAlreadyScan = false;

                                if (IdCard == "")
                                {
                                    break;
                                }

                                foreach (string stuline in File.ReadAllLines(DatabasePath))
                                {
                                    string[] parts1 = stuline.Split('\t');

                                    if (IdCard == parts1[0])
                                    {
                                        string StudentUID = parts1[0];
                                        string StudentName = parts1[1];
                                        string StudentNumber = parts1[2];
                                        DateTime CurrentTime = DateTime.Now;

                                        string AttendanceLine = $"{StudentUID}\t{StudentName}\t{StudentNumber}\t{CurrentTime}\n";

                                        Console.Clear();

                                        foreach (string attline in File.ReadAllLines(AttendancePath))
                                        {
                                            string[] parts2 = attline.Split('\t');

                                            if (parts2[0] == StudentUID)
                                            {
                                                DateTime recordedTime = DateTime.Parse(parts2[3]);
                                                TimeSpan difference = CurrentTime - recordedTime;

                                                int MinutesPassed = (int)difference.TotalMinutes;

                                                if (MinutesPassed < 15)
                                                {
                                                    Console.WriteLine("Cannot Scan Again!");
                                                    StudentAlreadyScan = true;
                                                    break;
                                                }
                                            }
                                        }

                                        if (!StudentAlreadyScan)
                                        {
                                            Console.WriteLine("Student Recorded!");
                                            File.AppendAllText(AttendancePath, AttendanceLine);
                                        }

                                        StudentFound = true;
                                        Thread.Sleep(1000);
                                        break;
                                    }
                                }

                                if (!StudentFound)
                                {
                                    Console.WriteLine("Student Not Found In Database");
                                    Console.ReadKey();
                                }
                            }
                            break;
                        case ConsoleKey.D2:
                            break;
                        case ConsoleKey.D3:
                            break;
                        case ConsoleKey.D4:
                            break;
                        case ConsoleKey.D5:
                            break;
                        case ConsoleKey.D6:
                            break;
                    }
                break;
                case "2":
                    break;
                case "3":
                    break;
            }

            return false;
        }
    }
}