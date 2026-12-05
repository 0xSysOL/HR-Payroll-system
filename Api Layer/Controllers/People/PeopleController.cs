using Business___HR.Entities;
using Microsoft.AspNetCore.Mvc;
using Models.DTOs.DTO_People;

namespace Api_Layer.Controllers.People
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeopleController : ControllerBase
    {
        [HttpPost("AddNewPerson", Name = "Adding New Person")]
        public ActionResult<int> AddPerson(/*Your DTO*/object ObPerson)
        {

            return BadRequest("Not Init");
        }


        [HttpGet("GetPersonalInfo{NationalNo}", Name = "Get Perosnal Information")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<PersonalInformation> GetPersonalInformation(string NationalNo)
        {

            try
            {
                if (!clsPeople_BL.IsNationalNoExists(NationalNo))
                    return NotFound();

                return Ok(clsPeople_BL.PersonalInformation(NationalNo));
            }
            catch (Exception e)
            {
                /* to Func*/
                //   _ = Task.Run(async () =>
                //{
                //    await clsClient_BL.Start(clsAPIUtilities.ConvertExceptionToCostum(e));
                //});

                return StatusCode(500);

            }


        }


    }


}
