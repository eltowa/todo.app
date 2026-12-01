using System.Text.RegularExpressions;

namespace BuildingBlock.Functional.Errors;

/// <summary>
/// Constant definitions for error constraints, defaults, and metadata keys.
/// </summary>
public static partial class ErrorConstant
{
    #region Constraints

    /// <summary>
    /// Validation constraints for error properties.
    /// </summary>
    public static partial class Constraints
    {
        /// <summary>
        /// Constraints for error code.
        /// </summary>
        public static partial class Code
        {
            /// <summary>
            /// Error when a code is required but not provided.
            /// </summary>
            public static class Required
            {
                /// <summary>The error code.</summary>
                public const string Code = "error.code.required";
                /// <summary>The error message.</summary>
                public static readonly string Message = "The code is required.";
            }

            /// <summary>
            /// Maximum length constraint for error code.
            /// </summary>
            public static class MaxLength
            {
                /// <summary>The maximum allowed length.</summary>
                public const int Value = 100;
                /// <summary>The error code.</summary>
                public const string Code = "error.code.max_length";
                /// <summary>The error message.</summary>
                public static readonly string Message = $"The code exceeds the maximum length of {Value} characters.";
            }

            /// <summary>
            /// Pattern constraint for error code.
            /// </summary>
            public static partial class Pattern
            {
                /// <summary>The regex pattern value.</summary>
                public const string Value =
                @"^[a-z][a-z0-9]*(?:_[a-z0-9]+){0,5}(?:\.[a-z][a-z0-9]*(?:_[a-z0-9]+){0,5}){0,5}$";

                /// <summary>The compiled regex for validation.</summary>
                public static readonly Regex Regex = ErrorCodeRegex();

                [GeneratedRegex(Value, RegexOptions.Compiled | RegexOptions.CultureInvariant)]
                private static partial Regex ErrorCodeRegex();

                /// <summary>The error code.</summary>
                public const string Code = "error.code.pattern";
                /// <summary>The error message.</summary>
                public const string Message = "Error code must be 1-6 dot-separated segments in lowercase snake_case (each up to 6 words, e.g. 'metadata.key.not_found').";
            }
        }

        /// <summary>
        /// Constraints for error message.
        /// </summary>
        public static class Message
        {
            /// <summary>
            /// Error when a message is required but not provided.
            /// </summary>
            public static class Required
            {
                /// <summary>The error code.</summary>
                public const string Code = "error.message.required";
                /// <summary>The error message.</summary>
                public const string Message = "The message is required.";
            }

            /// <summary>
            /// Maximum length constraint for error message.
            /// </summary>
            public static class MaxLength
            {
                /// <summary>The maximum allowed length.</summary>
                public const int Value = 500;
                /// <summary>The error code.</summary>
                public const string Code = "error.message.max_length";
                /// <summary>The error message.</summary>
                public static readonly string Message = $"The message exceeds the maximum length of {Value} characters.";
            }
        }

        /// <summary>
        /// Constraints for error type.
        /// </summary>
        public static class Type
        {
            /// <summary>
            /// Error when a type is required but not provided.
            /// </summary>
            public static class Required
            {
                /// <summary>The error code.</summary>
                public const string Code = "error.type.required";
                /// <summary>The error message.</summary>
                public const string Message = "The type is required.";
            }

            /// <summary>
            /// Error when a type is out of the allowed range.
            /// </summary>
            public static class OutOfRange
            {
                /// <summary>The error code.</summary>
                public const string Code = "error.type.out_of_range";
                /// <summary>The error message.</summary>
                public const string Message = "The type is out of the allowed range.";
            }
        }
    }
    #endregion

    /// <summary>
    /// Default error values.
    /// </summary>
    public static class Default
    {
        #region Default Error

        /// <summary>The default error type.</summary>
        public const ErrorType Type = ErrorType.Unexpected;
        /// <summary>The default error code.</summary>
        public const string Code = "error.default";
        /// <summary>The default error message.</summary>
        public const string Message = "An unexpected error occurred.";

        #endregion

        #region None Error

        /// <summary>The 'none' error type.</summary>
        public const ErrorType NoneType = ErrorType.None;

        #endregion

        #region Default Error By Type

        /// <summary>Default unexpected error.</summary>
        public static class Unexpected
        {
            /// <summary>The error type.</summary>
            public const ErrorType Type = ErrorType.Unexpected;
            /// <summary>The error code.</summary>
            public const string Code = "error.unexpected";
            /// <summary>The error message.</summary>
            public const string Message = "An unexpected error occurred.";
        }

        /// <summary>Default validation error.</summary>
        public static class Validation
        {
            /// <summary>The error type.</summary>
            public const ErrorType Type = ErrorType.Validation;
            /// <summary>The error code.</summary>
            public const string Code = "validation.failed";
            /// <summary>The error message.</summary>
            public const string Message = "The supplied data failed validation.";
        }

        /// <summary>Default not found error.</summary>
        public static class NotFound
        {
            /// <summary>The error type.</summary>
            public const ErrorType Type = ErrorType.NotFound;
            /// <summary>The error code.</summary>
            public const string Code = "resource.not_found";
            /// <summary>The error message.</summary>
            public const string Message = "The requested resource could not be found.";
        }

        /// <summary>Default conflict error.</summary>
        public static class Conflict
        {
            /// <summary>The error type.</summary>
            public const ErrorType Type = ErrorType.Conflict;
            /// <summary>The error code.</summary>
            public const string Code = "resource.conflict";
            /// <summary>The error message.</summary>
            public const string Message = "The requested operation conflicts with the current resource state.";
        }

        /// <summary>Default unauthorized error.</summary>
        public static class Unauthorized
        {
            /// <summary>The error type.</summary>
            public const ErrorType Type = ErrorType.Unauthorized;
            /// <summary>The error code.</summary>
            public const string Code = "access.unauthorized";
            /// <summary>The error message.</summary>
            public const string Message = "Authentication is required to perform this operation.";
        }

        /// <summary>Default forbidden error.</summary>
        public static class Forbidden
        {
            /// <summary>The error type.</summary>
            public const ErrorType Type = ErrorType.Forbidden;
            /// <summary>The error code.</summary>
            public const string Code = "access.forbidden";
            /// <summary>The error message.</summary>
            public const string Message = "You do not have permission to perform this operation.";
        }

        /// <summary>Default business rule error.</summary>
        public static class BusinessRule
        {
            /// <summary>The error type.</summary>
            public const ErrorType Type = ErrorType.BusinessRule;
            /// <summary>The error code.</summary>
            public const string Code = "business.rule_violation";
            /// <summary>The error message.</summary>
            public const string Message = "The requested operation violates a business rule.";
        }

        /// <summary>Default dependency error.</summary>
        public static class Dependency
        {
            /// <summary>The error type.</summary>
            public const ErrorType Type = ErrorType.Dependency;
            /// <summary>The error code.</summary>
            public const string Code = "dependency.failed";
            /// <summary>The error message.</summary>
            public const string Message = "A required external dependency failed to complete the operation.";
        }

        /// <summary>Default timeout error.</summary>
        public static class Timeout
        {
            /// <summary>The error type.</summary>
            public const ErrorType Type = ErrorType.Timeout;
            /// <summary>The error code.</summary>
            public const string Code = "system.timeout";
            /// <summary>The error message.</summary>
            public const string Message = "The operation exceeded the allowed execution time.";
        }

        /// <summary>Default rate limited error.</summary>
        public static class RateLimited
        {
            /// <summary>The error type.</summary>
            public const ErrorType Type = ErrorType.RateLimited;
            /// <summary>The error code.</summary>
            public const string Code = "system.rate_limited";
            /// <summary>The error message.</summary>
            public const string Message = "The allowed request limit has been exceeded.";
        }

        /// <summary>Default cancelled error.</summary>
        public static class Cancelled
        {
            /// <summary>The error type.</summary>
            public const ErrorType Type = ErrorType.Cancelled;
            /// <summary>The error code.</summary>
            public const string Code = "system.cancelled";
            /// <summary>The error message.</summary>
            public const string Message = "The operation was cancelled.";
        }

        /// <summary>Default not supported error.</summary>
        public static class NotSupported
        {
            /// <summary>The error type.</summary>
            public const ErrorType Type = ErrorType.NotSupported;
            /// <summary>The error code.</summary>
            public const string Code = "error.not_supported";
            /// <summary>The error message.</summary>
            public const string Message = "The requested operation is not supported.";
        }

        /// <summary>Default invalid state error.</summary>
        public static class InvalidState
        {
            /// <summary>The error type.</summary>
            public const ErrorType Type = ErrorType.InvalidState;
            /// <summary>The error code.</summary>
            public const string Code = "error.invalid_state";
            /// <summary>The error message.</summary>
            public const string Message = "The operation cannot be performed in the current state.";
        }
        #endregion
    }

    #region Well-known metadata

    /// <summary>
    /// Standard metadata keys used across errors and results.
    /// </summary>
    public static class Metadata
    {
        /// <summary>
        /// Key for the distributed trace identifier.
        /// </summary>
        public const string TraceId = "TraceId";

        /// <summary>
        /// Key for the error timestamp.
        /// </summary>
        public const string Timestamp = "Timestamp";

        /// <summary>
        /// Key for the affected resource identifier.
        /// </summary>
        public const string Resource = "Resource";

        /// <summary>
        /// Key for the field identifier (e.g., validation field).
        /// </summary>
        public const string Field = "Field";

        /// <summary>
        /// Key for the retry attempt number.
        /// </summary>
        public const string Attempt = "Attempt";

        /// <summary>
        /// Key for the type of the provider exception behind a failure.
        /// </summary>
        public const string ExceptionType = "ExceptionType";

        /// <summary>
        /// Key for the text of the provider exception behind a failure.
        /// </summary>
        public const string ExceptionMessage = "ExceptionMessage";

        /// <summary>
        /// Key for the inner exception of the provider exception behind a failure.
        /// </summary>
        public const string InnerException = "InnerException";
    }
    #endregion
}