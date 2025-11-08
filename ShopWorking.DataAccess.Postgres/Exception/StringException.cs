using Microsoft.Extensions.Logging;

namespace ShopWorking.Domain.ExceptionValueObject
{
    public class StringException
    {
        
        public static void ExceptionArgument(string strNameof, string? value)
        {
            if (string.IsNullOrEmpty(value)) {
                throw new ArgumentNullException(strNameof);
            }
        }
    }
}
