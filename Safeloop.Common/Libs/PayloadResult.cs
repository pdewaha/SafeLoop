namespace SafeLoop.Common
{
    public class PayloadResult
    {
        object payload;
        string message;

        public PayloadResult(object pPayload, string pMessage = null)
        {
            payload = pPayload;
            message = pMessage;

        }

        public T getPayload<T>() where T : class
        {
            return payload as T;
        }

        public bool isSuccess()
        {
            return payload!=null;
        }

        public string getMessage()
        {
            return message;
        }
    }
}
