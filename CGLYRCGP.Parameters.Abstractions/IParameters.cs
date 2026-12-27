using System;

namespace CGLYRCGP.Parameters.Abstractions {
    public interface IParameters {
        public IEnumerable<String> Keys { get; }
        public IEnumerable<String> SpareTokens { get; }
        public IEnumerable<(String, List<String>)> Matches { get; }


        public Boolean IsKeyPresent(String key);
        public void PushKey(String key);
        public void PushUnmatchedValue(String val);
        public void PushValue(String key, String val);
        public T GetValue<T>(String key, String? convName = null);
        public Boolean TryGetValue<T>(String key, out T? res, String? convName = null);
    }
}