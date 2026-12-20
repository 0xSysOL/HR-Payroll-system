using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Layer
{
    internal class clsQueries
    {


        public class clsQCountry
        {
            public static string GetAll = "GetAllCountries";
        }

        public class clsQDepartment
        {

            public static string Add = "AddDepartment";

        } 

        public class clsQJobTitle
        {
            public static string Add = "AddJobTitle";

        }


        public class clsQPeople
        {

            public static string Add = "AddPerson";
            public static string Update = "UpdatePerson";
            public static string Delete = "DeletePerson";
            public static string SelectRecords = "SelectRecords_People";
            public static string SelectRecordsAndChooseColumns = "SelectRecordsAndChooseColumns_People";
            public static string IsNationalNoExists = "IsNationalNoExists";
            public static string IsPersonIDExists = "IsPersonExists";
            public static string GetPersonIDByID = "GetPersonIDByID";

            public static string PersonalInfo = "PersonalInformation";

        }

        public class clsQUser
        {
            public static string Add = "AddUser";
            public static string Update = "UpdateUser";
            public static string DeleteUser = "deleteUser";
            public static string SelectRecordsAndChooseColumns = "SelectRecordsAndChooseColumns_Users";
            public static string SelectRecords = "SelectRecords_User";
            public static string GetUserByID = "GetUserByID";
            public static string IsUserIDExists = "IsUserIDExists";
            public static string IsUsernameExists = "IsUsernameExists";


        }
        public class clsQEmployee
        {

            public static string Add = "AddEmployee";
            public static string Update = "UpdateEmployee";
            public static string IsEmployeeExists = "IsEmployeeExists";
            public static string IsManagerHasSubordinates = "IsManagerHasSubordinates";
            public static string GetEmployeeByID = "GetEmployeeByID";
            public static string SelectRecordsAndChooseColumns = "SelectRecordsAndChooseColumns_Employee";
            public static string SelectRecords = "SelectRecords_Employee";
            public static string EmployeeDirectory = "EmployeeDirectory";
            public static string EmploymentDetails = "EmploymentDetails";
            public static string GetManger = "GetManagerNameWithCountOfDirectReport";
            public static string GetTeam = "GetTeam";
            public static string GetTerminationsHistory = "TerminationsHistory";
            public static string Delete = "DeleteEmployee";
        }


        public class clsQApplication
        {
            public static string Add = "AddNewApplication";
            public static string Update = "UpdateApplication";

            public static string SelectRecords = "SelectRecords_Applications";
            public static string GetApplicationByID = "GetApplicationByID";
            public static string GetApplicationActivities = "ApplicationActivities";
            public static string IsApplicationExists = "IsApplicationExists";

        }

        public class clsQTermination
        {
            public static string Add = "AddTermination";


        }
        public class clsQPayrollReport
        {

            public static string IsFinancialDateExists = "IsFinancialDateExists";

        }
        public class clsQMonthlyPayroll
        {

            public static string GetMonthlyPayroll = "GetMonthlyPayroll";
            public static string GetPayrollRecords = "GetPayrollRecords";


        }

        public class clsQVacation
        {

            public static string AddVacation = "AddVacation";

            public static string GetVacationOverview = "GetVacationOverview";
            public static string GetEmployeeVacationRecord = "GetEmployeeVacationRecords";


        }

        public class clsQAttendance
        {
            public static string GetAttendanceRecords = "GetAttendanceRecords";
            public static string GetCalculateAttendances = "CalculateAttendances";
        }

    }
}
