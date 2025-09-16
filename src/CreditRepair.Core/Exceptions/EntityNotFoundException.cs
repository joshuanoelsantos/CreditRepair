namespace CreditRepair.Core.Exceptions
{
    public class EntityNotFoundException : DomainValidationException
    {
        public EntityNotFoundException(string entityName) : base($"{entityName} does not exists.")
        {
        }
    }
}
