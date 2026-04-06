using System;
using System.Collections.Generic;

// ─────────────────────────────────────────────
//  ABSTRACT BASE CLASS  (OOP: Abstraction)
// ─────────────────────────────────────────────
abstract class TimeRecord
{
    public string    EmployeeNumber { get; protected set; }
    public string    EmployeeName   { get; protected set; }
    public string    OfficeLocation { get; protected set; }
    public DateTime? TimeIn         { get; protected set; }
    public DateTime? TimeOut        { get; protected set; }

    protected TimeRecord(string empNumber, string empName, string location)
    {
        EmployeeNumber = empNumber;
        EmployeeName   = empName;
        OfficeLocation = location;
    }

    // Abstract method — subclasses must implement
    public abstract string ComputeNote();

    public double GetTotalHours()
    {
        if (TimeIn == null || TimeOut == null) return 0;
        return (TimeOut.Value - TimeIn.Value).TotalHours;
    }
}

// ─────────────────────────────────────────────
//  CONCRETE CLASS  (OOP: Inheritance)
// ─────────────────────────────────────────────
class EmployeeTimeRecord : TimeRecord
{
    public EmployeeTimeRecord(string empNumber, string empName, string location)
        : base(empNumber, empName, location) { }

    public void RecordTimeIn(DateTime timeIn)   => TimeIn  = timeIn;
    public void RecordTimeOut(DateTime timeOut) => TimeOut = timeOut;

    // OOP: Encapsulation — note computation is self-contained
    public override string ComputeNote()
    {
        if (TimeIn == null || TimeOut == null) return "";

        double total    = GetTotalHours();
        const double std = 9.0;

        if (Math.Abs(total - std) < 0.0001)  return "";
        if (total < std)  return $"Early Out. Hours left: {std - total:0.##} hour(s)";
        return $"Overtime. Hours extended: {total - std:0.##} hour(s)";
    }
}

// ─────────────────────────────────────────────
//  TIMEZONE / LOCATION HELPER  (Encapsulation)
// ─────────────────────────────────────────────
static class OfficeLocationHelper
{
    public static TimeZoneInfo GetTimeZone(string location)
    {
        bool isWindows = OperatingSystem.IsWindows();

        return location.Trim().ToLower() switch
        {
            "philippines"  => TimeZoneInfo.FindSystemTimeZoneById(
                                  isWindows ? "Singapore Standard Time" : "Asia/Manila"),
            "united states"=> TimeZoneInfo.FindSystemTimeZoneById(
                                  isWindows ? "Eastern Standard Time"   : "America/New_York"),
            "india"        => TimeZoneInfo.FindSystemTimeZoneById(
                                  isWindows ? "India Standard Time"     : "Asia/Kolkata"),
            _              => throw new ArgumentException("Invalid office location.")
        };
    }

    public static DateTime GetLocalTime(string location)
        => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, GetTimeZone(location));

    // All locations share MM/dd/yy per the sample output
    public static string DateFormat => "MM/dd/yy";
}

// ─────────────────────────────────────────────
//  MAIN PROGRAM
// ─────────────────────────────────────────────
class Program
{
    // The required dictionary that stores all employee records
    static Dictionary<string, EmployeeTimeRecord> EmployeeTimeinTimeoutRecord
        = new Dictionary<string, EmployeeTimeRecord>();

    static void Main()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("   EMPLOYEE TIME IN / TIME OUT SYSTEM   ");
            Console.WriteLine("========================================");
            Console.WriteLine("[1] Time In");
            Console.WriteLine("[2] Time Out");
            Console.WriteLine("[3] View All Records");
            Console.WriteLine("[4] Exit");
            Console.Write("Choose an option: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1": DoTimeIn();       break;
                case "2": DoTimeOut();      break;
                case "3": ViewAllRecords(); break;
                case "4": running = false;  break;
                default : Console.WriteLine("Invalid option. Please try again."); break;
            }
        }

        Console.WriteLine("\nGoodbye!");
    }

    // ── TIME IN ──────────────────────────────────────────────
    static void DoTimeIn()
    {
        Console.WriteLine("\n--- TIME IN ---");

        Console.Write("Employee Number: ");
        string empNumber = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(empNumber))
        {
            Console.WriteLine("Employee number cannot be empty.");
            return;
        }

        // Prevent duplicate time-in
        if (EmployeeTimeinTimeoutRecord.TryGetValue(empNumber, out var existing) &&
            existing.TimeIn != null && existing.TimeOut == null)
        {
            Console.WriteLine("This employee has already clocked in and has not yet clocked out.");
            return;
        }

        Console.Write("Employee Name: ");
        string empName = Console.ReadLine()?.Trim();

        string location = GetValidLocation();
        if (location == null) return;

        DateTime localNow = OfficeLocationHelper.GetLocalTime(location);

        var record = new EmployeeTimeRecord(empNumber, empName, location);
        record.RecordTimeIn(localNow);
        EmployeeTimeinTimeoutRecord[empNumber] = record;

        Console.WriteLine("\nYou clocked in at:");
        Console.WriteLine($"Date:{localNow.ToString(OfficeLocationHelper.DateFormat)}");
        Console.WriteLine($"Time: {localNow:hh:mm:ss tt}");

        Console.WriteLine("\nEmployee Log:");
        Console.WriteLine($"Name:{empName}");
        Console.WriteLine($"Location:{location}");
        Console.WriteLine($"Time-In:{localNow.ToString(OfficeLocationHelper.DateFormat)} {localNow:hh:mm:ss tt}");
    }

    // ── TIME OUT ─────────────────────────────────────────────
    static void DoTimeOut()
    {
        Console.WriteLine("\n--- TIME OUT ---");

        Console.Write("Employee Number: ");
        string empNumber = Console.ReadLine()?.Trim();

        if (!EmployeeTimeinTimeoutRecord.TryGetValue(empNumber, out var record) ||
            record.TimeIn == null)
        {
            Console.WriteLine("No Time-In record found for this employee number.");
            return;
        }

        if (record.TimeOut != null)
        {
            Console.WriteLine("This employee has already clocked out.");
            return;
        }

        DateTime localNow = OfficeLocationHelper.GetLocalTime(record.OfficeLocation);
        record.RecordTimeOut(localNow);

        string note       = record.ComputeNote();
        double totalHours = record.GetTotalHours();

        Console.WriteLine("\nYou clocked out at:");
        Console.WriteLine($"Date:{localNow.ToString(OfficeLocationHelper.DateFormat)}");
        Console.WriteLine($"Time: {localNow:hh:mm:ss tt}");

        Console.WriteLine("\nEmployee Log:");
        Console.WriteLine($"Name:{record.EmployeeName}");
        Console.WriteLine($"Location:{record.OfficeLocation}");
        Console.WriteLine($"Time-In:{record.TimeIn!.Value.ToString(OfficeLocationHelper.DateFormat)} {record.TimeIn.Value:hh:mm:ss tt}");
        Console.WriteLine($"Time-Out:{localNow.ToString(OfficeLocationHelper.DateFormat)} {localNow:hh:mm:ss tt}");
        Console.WriteLine($"Total Hours:{totalHours:0.##}");
        Console.WriteLine($"Note:{(string.IsNullOrEmpty(note) ? "(none — standard 9 hours)" : note)}");
    }

    // ── VIEW ALL RECORDS ──────────────────────────────────────
    static void ViewAllRecords()
    {
        if (EmployeeTimeinTimeoutRecord.Count == 0)
        {
            Console.WriteLine("\nNo records found.");
            return;
        }

        Console.WriteLine("\n======== EMPLOYEE TIMEIN-TIMEOUT RECORD ========");

        foreach (var kvp in EmployeeTimeinTimeoutRecord)
        {
            var r   = kvp.Value;
            var fmt = OfficeLocationHelper.DateFormat;

            Console.WriteLine($"\nEmployee Number : {r.EmployeeNumber}");
            Console.WriteLine($"Employee Name   : {r.EmployeeName}");
            Console.WriteLine($"Office Location : {r.OfficeLocation}");

            if (r.TimeIn != null)
            {
                Console.WriteLine($"Time In  → Date : {r.TimeIn.Value.ToString(fmt)}");
                Console.WriteLine($"           Time : {r.TimeIn.Value:hh:mm:ss tt}");
            }

            if (r.TimeOut != null)
            {
                Console.WriteLine($"Time Out → Date : {r.TimeOut.Value.ToString(fmt)}");
                Console.WriteLine($"           Time : {r.TimeOut.Value:hh:mm:ss tt}");
                Console.WriteLine($"Total Hours     : {r.GetTotalHours():0.##}");
                string note = r.ComputeNote();
                Console.WriteLine($"Note            : {(string.IsNullOrEmpty(note) ? "(none — standard 9 hours)" : note)}");
            }
            else
            {
                Console.WriteLine("Status          : Not yet clocked out");
            }

            Console.WriteLine("------------------------------------------------");
        }
    }

    // ── HELPER: validate office location ─────────────────────
    static string GetValidLocation()
    {
        Console.Write("Which office are you located? (Philippines / United States / India): ");
        string input = Console.ReadLine()?.Trim() ?? "";

        string[] valid = { "Philippines", "United States", "India" };
        foreach (var loc in valid)
            if (string.Equals(input, loc, StringComparison.OrdinalIgnoreCase))
                return loc;

        Console.WriteLine("Invalid office location. Accepted values: Philippines, United States, India.");
        return null;
    }
}