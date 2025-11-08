namespace ShopWorking.Domain.ExceptionValueObject
{
    public class GuidException
    {
        public static void ExceptionArgument(string strNameof, Guid? id)
        {
            if (Guid.Empty == id.Value || Guid.Equals(Guid.Empty, id.Value)) 
            {
                throw new ArgumentNullException(strNameof);
            }
        }
    }
}
