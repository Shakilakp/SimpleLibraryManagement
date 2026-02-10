namespace LibraryManagement.SharedData.Constants
{
    public static class ApiResultStatusCode
    {
        /// <summary>
        /// عمومی
        /// </summary>
        /// Range -1000 
        public static class GeneralStatusCode
        {
            public const string Successful = "1000";

            public const string Error = "-1000";
            public const string InvalidRequest = "-1001";
            public const string InvalidFile = "-1002";
            public const string InvalidFileLengh = "-1003";
            public const string NullFile = "-1004";
            public const string FileNotCopy = "-1005";
            public const string MobileNumberIsNull = "-1006";
            public const string SaveNotComplete = "-1007";
            public const string SmsCodeIsInvalid = "-1008";
            public const string PreviousSmsCodeIsStillValid = "-1009";
            public const string DuplicateError = "-1010";
            public const string AttachmentNotFound = "-1011";
            public const string ForbiddenAccess = "-1012";
        }

        /// <summary>
        /// کتاب
        /// </summary>
        /// Range -2000 
        public static class BookStatusCode
        {
            public const string BookNotFound = "-2000";
            public const string DuplicateISBN = "-2001";
        }

        /// <summary>
        /// کپی کتاب
        /// </summary>
        /// Range -3000 
        public static class BookCopyStatusCode
        {
            public const string BookCopyNotFound = "-3000";
            public const string AvailableBookCopyNotFound = "-3001";
        }

        /// <summary>
        /// امانت
        /// </summary>
        /// Range -4000 
        public static class LoanStatusCode
        {
            public const string LoanNotFound = "-4000";
        }
    }
}
