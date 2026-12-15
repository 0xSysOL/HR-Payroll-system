namespace Models.DTOs.DTO_People
{
    public class MPersonalInformation
    {
        [DTOs.DbColumn("FirstName")]
      public  string FirstName { get; set; }

        [DTOs.DbColumn("SecondeName")]
        public string SecondeName { get; set; }

        [DTOs.DbColumn("ThirdName")]
        public string ThirdName { get; set; }

        [DTOs.DbColumn("PhoneNumber")]
        public string PhoneNumber { get; set; }

        [DTOs.DbColumn("Country")]
        public string Country { get; set; }

        [DTOs.DbColumn("Email")]
        public string Email { get; set; }
        [DTOs.DbColumn("Address")]
        public string Address { get; set; }

        [DTOs.DbColumn("DateOfBirth")]
        public DateTime DateOfBirth { get; set; }

        [DTOs.DbColumn("Gender")]
        public string Gender { get; set; }

    }
}
