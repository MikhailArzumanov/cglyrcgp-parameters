namespace CGLYRCGP.Parameters.Abstractions;

/// <summary>
/// An interface, that is responsible for creating an empty <see cref="IParameters"/> object. <br/>
/// A virtual constructor for the named type.
/// </summary>
public interface IParametersFactory {
    /// <summary>
    /// A method, creating an instance of the <see cref="IParameters"/> type.
    /// </summary>
    /// <returns>
    /// Returns an empty <see cref="IParameters"/> object.
    /// </returns>
    public IParameters Build();
}