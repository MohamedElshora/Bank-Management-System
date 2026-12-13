using Bank_Management_System.Core.Models.Interfaces;

namespace Bank_Management_System.DataAccess.Loaders.Implementation
{
    public abstract class FileLoader<T> : ILoader<T>
    {
        protected const string Delimiter = "|";

        private readonly string _filePath;
        protected readonly List<T> Items;

        protected FileLoader(string filePath)
        {
            _filePath = filePath;
            EnsureFileExists();
            Items = LoadFromDisk();
        }

        protected abstract string GetId(T entity);
        protected abstract string Serialize(T entity);
        protected abstract T Deserialize(string line);
        public abstract IReadOnlyList<T> GetAll();

        protected void ValidateFields(params string?[] fields)
        {
            if (fields.Any(ContainsDelimiter))
                throw new FormatException($"Serialized fields cannot contain the '{Delimiter}' delimiter.");
        }

        public bool ContainsDelimiter(string? value)
        {
            return value is not null && value.Contains(Delimiter);
        }

        public T? GetById(string id)
        {
            return Items.FirstOrDefault(item => GetId(item) == id);
        }

        public void Add(T entity)
        {
            Serialize(entity);
            Items.Add(entity);
            SaveToDisk();
        }

        public bool Update(T entity)
        {
            string targetId = GetId(entity);
            int index = Items.FindIndex(item => GetId(item) == targetId);

            if (index == -1)
                return false;

            Serialize(entity);
            Items[index] = entity;
            SaveToDisk();
            return true;
        }

        public bool Delete(string id)
        {
            int removed = Items.RemoveAll(item => GetId(item) == id);

            if (removed > 0)
                SaveToDisk();

            return removed > 0;
        }

        private void EnsureFileExists()
        {
            string? directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrWhiteSpace(directory))
                Directory.CreateDirectory(directory);

            if (!File.Exists(_filePath))
                File.WriteAllText(_filePath, string.Empty);
        }

        private List<T> LoadFromDisk()
        {
            var result = new List<T>();

            foreach (string line in File.ReadAllLines(_filePath))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                result.Add(Deserialize(line));
            }

            return result;
        }

        private void SaveToDisk()
        {
            string tempPath = _filePath + ".tmp";
            var lines = Items.Select(Serialize);

            File.WriteAllLines(tempPath, lines);
            File.Move(tempPath, _filePath, true);
        }
    }
}
