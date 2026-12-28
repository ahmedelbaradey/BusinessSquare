namespace BusinessSquare.BuildingBlocks.Application.Errors;

/// <summary>Recognizes one kind of failure. To handle a new kind, add a translator; the others stay as they are.</summary>
public interface IErrorTranslator
{
    /// <summary>Null when this is not the translator's kind of failure.</summary>
    ErrorDescription? Translate(Exception exception);
}
