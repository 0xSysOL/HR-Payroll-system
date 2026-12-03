
using Models;
namespace Api_Layer
{
    public class clsAPIUtilities
    {

        public static MErrorInformation ConvertExceptionToCostum(Exception e) => new MErrorInformation(e);

    }

}
