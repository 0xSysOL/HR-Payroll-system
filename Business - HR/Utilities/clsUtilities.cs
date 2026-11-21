using Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static Models.Enums.M_Enums;
namespace Business___HR.Utilities
{

    public class BusinessException : Exception
    {

        public int CodeError { get; }
        public BusinessException(int CodeError, string Message) : base(Message) => this.CodeError = CodeError;


    }

    internal class clsUtilities
    {
        #region OLD

        /*
        public static MPeople ConvertDataTableToMPeople(DataTable data)
        {
            MPeople Person = new MPeople();
            try
            {
                Person.PersonID = (int)data.Rows[0]["PersonID"];
                Person.NationalNo = data.Rows[0]["NationalNo"].ToString();
                Person.FirstName = data.Rows[0]["FirstName"].ToString();
                Person.SecondName = data.Rows[0]["SecondName"].ToString();
                Person.ThirdName = data.Rows[0]["ThirdName"].ToString();
                Person.LastName = data.Rows[0]["LastName"].ToString();
                Person.DateOfBirth = (DateTime)data.Rows[0]["DateOfBirth"];
                Person.Gender = (byte)data.Rows[0]["Gender"];
                Person.PhoneNumber = data.Rows[0]["PhoneNumber"].ToString();
                Person.Address = data.Rows[0]["Address"].ToString();
                Person.Email = data.Rows[0]["Email"].ToString();
                Person.ImagePath = data.Rows[0]["ImagePath"].ToString();
                Person.CountryID = (int)data.Rows[0]["CountryID"];
            }
            catch
            {
                Console.Write("Errore In Methode:" + "ConvertDataTableToMPeople");
                return null;
            }


            return Person;
        }
        public static MEmployee ConvertDataTableToMEmployee(DataTable data)
        {
            MEmployee employee = new MEmployee();


            if (data.Rows.Count > 0)
            {
                var row = data.Rows[0];

                employee.EmployeeID = row["EmployeeID"] != DBNull.Value ? (int?)row["EmployeeID"] : null;
                employee.PersonID = row["PersonID"] != DBNull.Value ? (int?)row["PersonID"] : null;
                employee.ManagerID = row["ManagerID"] != DBNull.Value ? (int?)row["ManagerID"] : null;
                employee.DepartmentID = row["DepartmentID"] != DBNull.Value ? (int?)row["DepartmentID"] : null;
                employee.CreateByUserID = row["CreateByUserID"] != DBNull.Value ? (int?)row["CreateByUserID"] : null;
                employee.Salary = row["EmployeeSalary"] != DBNull.Value ? (decimal?)row["EmployeeSalary"] : null;
                employee.Status = row["EmployeeStatus"] != DBNull.Value ? (byte?)row["EmployeeStatus"] : null;
                employee.HireDate = row["HireDate"] != DBNull.Value ? (DateTime?)row["HireDate"] : null;
            }


            return employee;
        }

        public static MUser ConvertDataTableToMUser(DataTable data)
        {

            if (data == null)
                return null;


            MUser user = new MUser();

            try
            {
                user.UserID = Convert.ToInt32(data.Rows[0]["UserID"]);
                user.Username = data.Rows[0]["Username"].ToString();
                user.Password = data.Rows[0]["Password"].ToString();
                user.IsActive = Convert.ToBoolean(data.Rows[0]["IsActive"]);
                user.EmployeeID = Convert.ToInt32(data.Rows[0]["PersonID"]);
            }catch
            {
                Console.Write("Errore In Methode:" + "ConvertDataTableToMUser");
                return null;
            }


            return user;
        }

        */
        #endregion 



        public static eMode ChangeModeToUpdate(eMode mode)
        {

            if (mode == eMode.Add)
                mode = eMode.Update;

            return mode;
        }



        public static string HashPassword(string Value)
        {
            byte[] Values = Encoding.UTF8.GetBytes(Value);
            SHA256 Hash = SHA256.Create();
            byte[] HBValues = Hash.ComputeHash(Values);

            string HashValue = "";

            for (int i = 0; i < HBValues.Length; i++)

            {

                HashValue += HBValues[i].ToString("x2");



            }

            return HashValue;
        }


        public static bool IsNull(object Value) => Value == null;

        public static bool IsTextNullorEmpty(string Value) => string.IsNullOrEmpty(Value);



    }


}
