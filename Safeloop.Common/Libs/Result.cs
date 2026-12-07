namespace SafeLoop.Common
{
    public class Result
    {
        bool success;
        string message;

        public Result(bool pSuccess, string pMessage = null)
        {
            success = pSuccess;
            message = pMessage;
        }

        public Result(PayloadResult pPayloadResult)
        {
            success = pPayloadResult.isSuccess();
            message = pPayloadResult.getMessage();
        }

        public bool isSuccess()
        {
            return success;
        }

        public string getMessage()
        {
            return message;
        }
    }
}
