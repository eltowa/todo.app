namespace BuildingBlock.Functional.Metadata;

public static class MetadataConstant
{
    public static class Key
    {
        public static class Required
        {
            public const bool Default = true;
            public const string Code = "metadata.key.required"; 
            public const string Message = "The key is required.";
        }

        public static class Length
        {
            public const int Min = 1;
            public const int Max = 255;
            public const string Code = "metadata.key.length";
            public const string Message = "The key length is invalid.";
        }
    }
    public static class Value
    {
        public static class Required
        {
            public const bool Default = false;
            public const string Code = "metadata.value.required"; 
            public const string Message = "The value is required.";
        }
        public static class NotNull
        {
            public const bool Default = false;
            public const string Code = "metadata.value.notnull"; 
            public const string Message = "The value cannot be null.";
        }
    }

    public static class Parameter
    {
        public static class Required
        {
            public const bool Default = true;
            public static string Code(string parameter) => $"metadata.{parameter}.required"; 
            public static string Message(string parameter) => $"The parameter '{parameter}' is required.";
        }
    }
}