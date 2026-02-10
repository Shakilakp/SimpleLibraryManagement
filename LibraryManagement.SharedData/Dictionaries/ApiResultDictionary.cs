using System.ComponentModel;
using static LibraryManagement.SharedData.Constants.ApiResultStatusCode;

namespace LibraryManagement.SharedData.Dictionaries
{
    public static class ApiResultDictionary
    {
        #region Constants

        #region General
        public static class General
        {
            [Description("عملیات با موفقیت انجام شد")]
            public const string Successful = "1000";

            [Description("خطای سیستمی")]
            public const string Error = "-1000";
            [Description("درخواست نامعتبر")]
            public const string InvalidRequest = "-1001";
            [Description("فرمت فایل ارسالی معتبر نمی باشد")]
            public const string InvalidFile = "-1002";
            [Description("حجم فایل ارسالی بیشتر از حجم مجاز می باشد")]
            public const string InvalidFileLengh = "-1003";
            [Description("پیوست نمی تواند خالی باشد")]
            public const string NullFile = "-1004";
            [Description("مشکلی در ثبت فایل وجود دارد لطفا دوباره تلاش کنید")]
            public const string FileNotCopy = "-1005";
            [Description("لطفا شماره موبایل را وارد کنید")]
            public const string MobileNumberIsNull = "-1006";
            [Description("خطا در ثبت اطلاعات")]
            public const string SaveNotComplete = "-1007";
            [Description("کد پیامک شما معتبر نمی باشد")]
            public const string SmsCodeIsInvalid = "-1008";
            [Description("کد پیامک شده هنوز معتبر است")]
            public const string PreviousSmsCodeIsStillValid = "-1009";
            [Description("قبلا ثبت شده است")]
            public const string DuplicateError = "-1010";
            [Description("ضمائم یافت نشد")]
            public const string AttachmentNotFound = "-1011";
            [Description("دسترسی کاربر فعال نمی باشد")]
            public const string ForbiddenAccess = "-1012";
        }
        #endregion

        #region Book
        public static class Book
        {
            [Description("کتاب یافت نشد")]
            public const string BookNotFound = "-2000";
            [Description("شناسه ISBN تکراری است")]
            public const string DuplicateISBN = "-2001";
        }
        #endregion

        #region BookCopy
        public static class BookCopy
        {
            [Description("کپی کتاب یافت نشد")]
            public const string BookCopyNotFound = "-3000";
            [Description("نسخه کتاب موجود نیست")]
            public const string AvailableBookCopyNotFound = "-3001";
        }
        #endregion

        #region Loan
        public static class Loan
        {
            [Description("کتاب امانت گرفته شده یافت نشد")]
            public const string LoanNotFound = "-4000";
        }
        #endregion

        #endregion

        #region Dictionary

        #region GeneralDictionary
        public static IDictionary<string, string> GeneralResultDictionary =>
        new Dictionary<string, string>
        {
                { GeneralStatusCode.Successful , "عملیات با موفقیت انجام شد" },

                { GeneralStatusCode.Error , "خطای سیستمی" },
                { GeneralStatusCode.InvalidRequest , "درخواست نامعتبر" },
                { GeneralStatusCode.InvalidFile , "فرمت فایل ارسالی معتبر نمی باشد" },
                { GeneralStatusCode.InvalidFileLengh , "حجم فایل ارسالی بیشتر از حجم مجاز می باشد" },
                { GeneralStatusCode.NullFile , "پیوست نمی تواند خالی باشد" },
                { GeneralStatusCode.FileNotCopy , "مشکلی در ثبت فایل وجود دارد لطفا دوباره تلاش کنید" },
                { GeneralStatusCode.MobileNumberIsNull , "لطفا شماره موبایل را وارد کنید" },
                { GeneralStatusCode.SaveNotComplete , "خطا در ثبت اطلاعات" },
                { GeneralStatusCode.SmsCodeIsInvalid , "کد پیامک شما معتبر نمی باشد" },
                { GeneralStatusCode.PreviousSmsCodeIsStillValid , "کد پیامک شده هنوز معتبر است" },
                { GeneralStatusCode.DuplicateError , "قبلا ثبت شده است" },
                { GeneralStatusCode.AttachmentNotFound , "ضمائم یافت نشد" },
                { GeneralStatusCode.ForbiddenAccess , "دسترسی کاربر فعال نمی باشد" },

        };
        #endregion

        #region BookDictionary
        public static IDictionary<string, string> BookResultDictionary =>
        new Dictionary<string, string>
        {
                { BookStatusCode.BookNotFound , "کتاب یافت نشد" },
                { BookStatusCode.DuplicateISBN , "شناسه ISBN تکراری است" },
        };
        #endregion

        #region BookCopyDictionary
        public static IDictionary<string, string> BookCopyResultDictionary =>
        new Dictionary<string, string>
        {
                { BookCopyStatusCode.BookCopyNotFound , "کپی کتاب یافت نشد" },
                { BookCopyStatusCode.AvailableBookCopyNotFound , "نسخه کتاب موجود نیست" },
        };
        #endregion

        #region LoanDictionary
        public static IDictionary<string, string> LoanResultDictionary =>
        new Dictionary<string, string>
        {
                { LoanStatusCode.LoanNotFound , "کتاب امانت گرفته شده یافت نشد" },
        };
        #endregion

        #endregion
    }
}
