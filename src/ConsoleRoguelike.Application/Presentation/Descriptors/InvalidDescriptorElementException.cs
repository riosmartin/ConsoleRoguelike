namespace ConsoleRoguelike.Application.Presentation.Descriptors;

public class InvalidDescriptorElementException : DescriptorException
{
    public InvalidDescriptorElementException(Descriptor descriptor, Type expectedType) : base($"Can't use a {descriptor.GetType().Name} with a non-{expectedType.Name} item")
    {

    }
}