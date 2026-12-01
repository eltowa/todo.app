namespace BuildingBlock.Functional.Optionals;

/// <summary>
/// Constant error definitions used by Maybe operations.
/// </summary>
public static class MaybeConstant
{
    #region Constraints

    /// <summary>
    /// Validation constraints for Maybe operations.
    /// </summary>
    public static class Constraints
    {
        /// <summary>
        /// Value-related constraint errors.
        /// </summary>
        public static class Value
        {
            /// <summary>Error when a value is required but the Maybe is empty.</summary>
            public static readonly Error Required = Error.Validation(
                "maybe.value.required",
                "The Maybe value is required but was None.");
        }

        /// <summary>
        /// Parameter-related constraint errors.
        /// </summary>
        public static class Parameter
        {
            /// <summary>Error when a required parameter is null.</summary>
            public static readonly Error Required = Error.Validation(
                "maybe.parameter.required",
                "The parameter is required but was null.");
        }
    }

    #endregion
}