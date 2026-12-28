namespace CGLYRCGP.Parameters.Abstractions {
    /// <summary>
    /// An interface, that responses for building and reading 
    /// the parameters of a command line in parsed representation.
    /// </summary>
    public interface IParameters {
        /// <summary>
        /// The keys of a builded model -- the options according to the POSIX standard.
        /// </summary>
        public IEnumerable<String> Keys { get; }
        /// <summary>
        /// Tokens, that wasn't matched with any options. Arguments according to the POSIX standard.
        /// </summary>
        public IEnumerable<String> SpareTokens { get; }
        /// <summary>
        /// Pairs of keys (options) and values arrays (option-arguments) of a builded model.
        /// </summary>
        public IEnumerable<(String, List<String>)> Matches { get; }

        /// <summary>
        /// A method, that checks if a key is presented in the model.
        /// </summary>
        /// <param name="key">Subject of the checking.</param>
        /// <returns>Returns flag, that answers the predicate.</returns>
        public Boolean IsKeyPresent(String key);
        /// <summary>
        /// A method, that adds a key to the model.
        /// </summary>
        /// <param name="key">The subject of adding.</param>
        public void PushKey(String key);
        /// <summary>
        /// A method, that adds a spare token to the model.
        /// </summary>
        /// <param name="val">The subject of adding.</param>
        public void PushUnmatchedValue(String val);
        /// <summary>
        /// A method, that either 
        ///     creates a match entry with an array of one element 
        ///     namely the `val` as the value and the `key` as the key
        ///     if there is no entry
        ///     or adds the named value to the collection of values, located by the `key`.
        /// </summary>
        /// <param name="key">The subject key, an option.</param>
        /// <param name="val">The subject val, an option-argument.</param>
        public void PushValue(String key, String val);
        /// <summary>
        /// A method, that accesses the option-argument container, located by the passed `key`, 
        /// and converts it to the `T` type 
        /// either by the std converter for the type 
        /// or by explicitly set `convName` converter.
        /// <br/><br/>
        /// If the value was not found, throws an exception.
        /// </summary>
        /// <exception cref="KeyNotFoundException"></exception>
        /// <typeparam name="T">The type of the result of the conversion.</typeparam>
        /// <param name="key">The key of the values.</param>
        /// <param name="convName">The name of the target converter. Optional.</param>
        /// <returns>Returns a converted value.</returns>
        public T GetValue<T>(String key, String? convName = null);
        /// <summary>
        /// A method, that accesses the option-argument container, located by the passed `key`, 
        /// and converts it to the `T` type 
        /// either by the std converter for the type 
        /// or by explicitly set `convName` converter.
        /// <br/><br/>
        /// If the value was not found, sets out parameter as default.
        /// </summary>
        /// <typeparam name="T">The type of the result of the conversion.</typeparam>
        /// <param name="key">The key of the values.</param>
        /// <param name="res">The target of the conversion. If the key was not present, sets as default.</param>
        /// <param name="convName">The name of the target converter. Optional.</param>
        /// <returns>A flag, that indicates if the getting attempt was succeeded.</returns>
        public Boolean TryGetValue<T>(String key, out T? res, String? convName = null);
    }
}