namespace ClinicManagement.Exceptions
{
    public class AppException : Exception
    {
        public int StatusCode {  get; set; }
        public AppException(int statuscode, string message):base(message)
        {
            StatusCode = statuscode;
        }
    }
}
