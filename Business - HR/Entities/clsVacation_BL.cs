using Business___HR.Utilities;
using Data_Layer.Entities;
using Models.DTOs;
using Models.DTOs.DTO_Vacation;
using Models.Filters;
using static Business___HR.Utilities.clsUtilities;
namespace Business___HR.Entities
{
    public class clsVacation_BL
    {
        MVacation StrVacation;

        public int? ID => StrVacation.VacationID;
        public clsVacation_BL(MVacation vacation)
        {
            StrVacation = vacation;

        }
        private bool ValidateVacationData()
        {
            // 1. Check Vacation Reason
            if (IsTextNullorEmpty(StrVacation.VacationReason))
            {
                throw new Exception( "Vacation reason cannot be null or empty");
            }

       
            if (StrVacation.VacationID <= 0)
            {
                throw new Exception( "Vacation ID must be greater than zero");
            }

            // 3. Check Application ID
            if (StrVacation.ApplicationID == null)
            {
                throw new Exception("Application ID cannot be null");
            }

            if (StrVacation.ApplicationID <= 0)
            {
                throw new Exception("Application ID must be greater than zero");
            }

            // 4. Check Begin Date
            if (StrVacation.BeginDate < DateTime.Now)
            {
                throw new Exception("Begin date cannot be in the past");
            }

            // 5. Check End Date
            if (StrVacation.EndDate <= DateTime.Now)
            {
                throw new Exception("End date must be in the future");
            }

            return false;

        }
        public bool Add()
        {
            if (ValidateVacationData())
                return false;
             

            return clsVacation_DL.Add(StrVacation);

        }

        public static MVacationOverview? GetVacationOverview()
        {
            return clsVacation_DL.GetVacationOverview();

        }

        public static List<MEmployeeVacationRecord> GetEmployeeVacationRecord(MPagination pagination)
        {
            return clsVacation_DL.GetEmployeeVacationRecord(pagination);
        }

    }


}
