namespace WebApi01.Helper
{
    public static class DateHelper
    {
        public static string FormatDate(DateTime date)
        {
            return date.ToString("yyyy-MM-dd");
        }
    }
}
