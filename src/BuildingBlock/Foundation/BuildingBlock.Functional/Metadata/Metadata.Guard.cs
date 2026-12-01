namespace BuildingBlock.Functional.Metadata;

public static class MetadataGuard
{
    #region Key
    public static class Key
    {
        public static void Required(string key)
        {
            var message = ErrorMessage(
                MetadataConstant.Key.Required.Code,
                MetadataConstant.Key.Required.Message);

            if (key is null)
                throw new ArgumentNullException(nameof(key), message);

            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException(message, nameof(key));
        }

        public static void Length(string key)
        {
            Required(key);

            if (key.Length < MetadataConstant.Key.Length.Min || key.Length > MetadataConstant.Key.Length.Max)
            {
                throw new ArgumentException(
                    ErrorMessage(
                        MetadataConstant.Key.Length.Code,
                        MetadataConstant.Key.Length.Message),
                    nameof(key));
            }
        }
    }
    #endregion
    #region Value
    public static class Value
    {
        public static void Required(
            object? value, 
            bool isRequired = MetadataConstant.Value.Required.Default)
        {
            if (isRequired && value is null)
            {
                throw new ArgumentNullException(
                    nameof(value),
                    ErrorMessage(
                        MetadataConstant.Value.Required.Code,
                        MetadataConstant.Value.Required.Message));
            }
        }
    }
    #endregion

    #region Parameter
    public static class Parameter
    {
        public static void Required(
            object? value,
            string parameter,
            bool isRequired = MetadataConstant.Parameter.Required.Default)
        {
            if (isRequired && value is null)
            {
                throw new ArgumentNullException(
                    parameter,
                    ErrorMessage(
                        MetadataConstant.Parameter.Required.Code(parameter),
                        MetadataConstant.Parameter.Required.Message(parameter)));
            }
        }
    }
    #endregion

    #region Helpers
    public static string ErrorMessage(string code, string message) => $"{code}: {message}";
    #endregion
}