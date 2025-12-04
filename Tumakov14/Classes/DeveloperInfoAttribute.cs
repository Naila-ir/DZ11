namespace Tumakov14.Classes
{
    /// <summary> Атрибут для хранения имени разработчика, организации и (опционально) даты разработки класса </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class DeveloperInfoAttribute : Attribute
    {
        public string DeveloperName { get; }
        public string Organization { get; }
        public string Date { get; }

        public DeveloperInfoAttribute(string developerName)
        {
            DeveloperName = developerName;
            Organization = string.Empty;
            Date = string.Empty;
        }

        public DeveloperInfoAttribute(string developerName, string organization)
        {
            DeveloperName = developerName;
            Organization = organization;
            Date = string.Empty;
        }

        public DeveloperInfoAttribute(string developerName, string organization, string date)
        {
            DeveloperName = developerName;
            Organization = organization;
            Date = date;
        }
    }
}
