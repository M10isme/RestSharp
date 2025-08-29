namespace Test.Core.Shared
{
    public static class DataStorage
    {
        private static AsyncLocal<Dictionary<string, object>> _dataStorage = new AsyncLocal<Dictionary<string, object>>();

        public static void InitStorage()
        {
            _dataStorage.Value = new Dictionary<string, object>();
        }

        public static void SetData(string key, object value)
        {
            if (_dataStorage.Value == null)
            {
                InitStorage();
            }
            _dataStorage.Value![key] = value;
        }

        public static object? GetData(string key)
        {
            if (_dataStorage.Value != null && _dataStorage.Value.ContainsKey(key))
            {
                return _dataStorage.Value[key];
            }
            return null;
        }

        public static void ClearData()
        {
            _dataStorage.Value?.Clear();
        }
    }
}