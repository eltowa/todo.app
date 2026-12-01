namespace BuildingBlock.Domain.StronglyTypedIds;

public static class StronglyTypedIdConstant
{
    public static class DefaultValue
    {
        public const string Code = "strongly_typed_id.default";
        public const string Message = "Strongly typed identifier cannot use the default value.";
    }
    public static class Null
    {
        public const string Code = "strongly_typed_id.null";
        public const string Message = "Strongly typed identifier cannot be null.";
    }
    public static class EmptyString
    {
        public const string Code = "strongly_typed_id.empty_string";
        public const string Message = "Strongly typed identifier cannot use an empty string.";
    }
}

