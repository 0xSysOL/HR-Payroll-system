
using Business___HR.Entities;
using Models;
namespace Api_Layer
{
    public class clsAPIUtilities
    {

        public static MErrorInformation ConvertExceptionToCostum(Exception e) => new MErrorInformation(e);


        public static void SendExceptionInfo(Exception e)
        {
            _ = Task.Run(async () =>
            {
                await clsClient_BL.Start(clsAPIUtilities.ConvertExceptionToCostum(e));
            });
        }

    }

}
