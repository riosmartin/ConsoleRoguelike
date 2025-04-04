namespace ConsoleRoguelike.Application.Presentation.Descriptors;

public class InvalidDescriptorElementException<DescriptorType> : DescriptorException
{
    public InvalidDescriptorElementException(Type expectedType) : base($"Can't use a {typeof(DescriptorType).Name} with a non-{expectedType.Name} item")
    {

    }
}