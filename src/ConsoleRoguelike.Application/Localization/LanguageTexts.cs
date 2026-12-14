using System.Globalization;
using Linguini.Bundle;
using Linguini.Bundle.Builder;
using Linguini.Bundle.Errors;
using Linguini.Shared.Types.Bundle;
using Linguini.Syntax.Ast;

namespace ConsoleRoguelike.Application.Localization;

/// <summary>
/// The texts of one language, read from Fluent (.ftl) files. This is the only class that knows the library reading them.
/// </summary>
public class LanguageTexts
{
    private const char AttributeSeparator = '.';

    private readonly FluentBundle _bundle;

    public string Code { get; }
    public CultureInfo Culture { get; }

    /// <param name="code">The code of the language, like "en" or "es". Decides its plurals and how its decimals are written.</param>
    /// <param name="files">The contents of its files.</param>
    /// <param name="functions">What the texts can call, like RESOURCE("Hp"). Each one receives what is between the quotes.</param>
    public LanguageTexts(string code, IEnumerable<string> files, Dictionary<string, Func<string, string>> functions)
    {
        Code = code ?? throw new ArgumentNullException(nameof(code));
        ArgumentNullException.ThrowIfNull(files);
        ArgumentNullException.ThrowIfNull(functions);

        Culture = CultureInfo.GetCultureInfo(code);
        _bundle = CreateBundle(functions);
        foreach (string file in files)
        {
            AddFile(file);
        }
    }

    private FluentBundle CreateBundle(Dictionary<string, Func<string, string>> functions)
    {
        //Isolating would surround the arguments with invisible characters, which the font would draw.
        //The transformation isn't applied to the arguments nor to what the functions return, so the game's symbols are kept.
        LinguiniBuilder.IReadyStep builder = LinguiniBuilder.Builder()
                                                            .CultureInfo(Culture)
                                                            .SkipResources()
                                                            .SetUseIsolating(false)
                                                            .SetTransformFunc(GlyphEncoder.Encode);

        foreach (KeyValuePair<string, Func<string, string>> function in functions)
        {
            builder.AddFunction(function.Key, (arguments, _) => (FluentString)function.Value(arguments.Single().AsString()));
        }

        (FluentBundle bundle, List<FluentError> errors) = ((LinguiniBuilder.IBuildStep)builder).Build();
        ThrowIfAny(errors);
        return bundle;
    }

    private void AddFile(string file)
    {
        _bundle.AddResource(file.Replace("\r\n", "\n"), out List<FluentError> errors);
        ThrowIfAny(errors);
    }

    private void ThrowIfAny(List<FluentError> errors)
    {
        if (errors?.Count > 0)
            throw new LocalizationException($"The texts of '{Code}' have errors: {string.Join(", ", errors)}");
    }

    /// <summary>
    /// The key of every text and attribute.
    /// </summary>
    public IEnumerable<string> GetKeys()
    {
        foreach (string id in _bundle.GetMessageEnumerable())
        {
            if (Has(id))
                yield return id;

            _bundle.TryGetAstMessage(id, out AstMessage message);
            foreach (Linguini.Syntax.Ast.Attribute attribute in message.Attributes)
            {
                yield return $"{id}{AttributeSeparator}{attribute.Id}";
            }
        }
    }

    /// <param name="key">The key of a text, or the one of an attribute of a text: "item-Apple.description".</param>
    public bool Has(string key)
    {
        (string id, string attribute) = SplitKey(key);
        if (!_bundle.TryGetAstMessage(id, out AstMessage message))
            return false;

        return attribute is null ? message.Value is not null : message.Attributes.Any(x => x.Id.ToString() == attribute);
    }

    /// <summary>
    /// The text of a key the language <see cref="Has"/>. An error (a missing argument, for example) leaves a mark in the text
    /// and is described in <paramref name="error"/>, which is null otherwise.
    /// </summary>
    public string Get(string key, (string Name, object Value)[] arguments, out string error)
    {
        (string id, string attribute) = SplitKey(key);
        Dictionary<string, IFluentType> values = arguments.SelectMany(ExpandName).ToDictionary(x => x.Name, x => ConvertArgument(key, x.Name, x.Value));

        _bundle.TryGetMessage(id, attribute, values, out IList<FluentError> errors, out string text);
        error = errors?.Count > 0 ? string.Join(", ", errors) : null;
        return text;
    }

    private static (string Id, string Attribute) SplitKey(string key)
    {
        int separator = key.IndexOf(AttributeSeparator);
        return separator < 0 ? (key, null) : (key[..separator], key[(separator + 1)..]);
    }

    private static IEnumerable<(string Name, object Value)> ExpandName((string Name, object Value) argument)
    {
        if (argument.Value is not LocalizedName name)
            return new[] { argument };

        return new (string, object)[]
        {
            (argument.Name, name.Text),
            ($"{argument.Name}Gender", name.Gender),
            ($"{argument.Name}Initial", name.StartsWithVowel ? "vowel" : "consonant")
        };
    }

    private static IFluentType ConvertArgument(string key, string name, object value)
    {
        return value switch
        {
            string text => (FluentString)text,
            int number => (FluentNumber)number,
            //Decimals would be written the same way in every language.
            float or double or decimal => throw new ArgumentException($"The argument '{name}' of '{key}' has decimals: use {nameof(GameTexts)}.{nameof(GameTexts.FormatDecimal)}"),
            _ => throw new ArgumentException($"The argument '{name}' of '{key}' is neither a text, an integer nor a {nameof(LocalizedName)}")
        };
    }
}
