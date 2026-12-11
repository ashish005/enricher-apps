namespace Shared.BAL;

public interface IMessageTypeResolver
{
    Type Resolve(string messageTypeName);
}
