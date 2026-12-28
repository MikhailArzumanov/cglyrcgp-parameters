namespace CGLYRCGP.Parameters.Abstractions;

/// <summary>
/// A delegate, that accepts an indexed collection of <see cref="String"/> values, 
/// representing option-arguments, converts them into the target type and returns <see cref="Object"/> value.
/// </summary>
/// <param name="vals">A collection of option-arguments.</param>
/// <returns>Returns a converted value.</returns>
public delegate Object ValConverter(String[] vals);