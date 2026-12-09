namespace MedCareCore.Helpers
{
    /// <summary>
    /// دوال مساعدة للواجهات (الأحرف الأولى للأسماء، ألوان وأيقونات حالات المواعيد)
    /// </summary>
    public static class UiHelpers
    {
        public static string Initials(string? name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "?";
            var parts = name.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var first = char.ToUpper(parts[0][0]).ToString();
            // الحروف العربية تتصل ببعضها فيبدو الحرفان ككلمة؛ نكتفي بالحرف الأول للأسماء العربية
            if (parts[0][0] >= '؀' && parts[0][0] <= 'ۿ') return first;
            return parts.Length > 1 ? first + char.ToUpper(parts[^1][0]) : first;
        }

        public static string StatusClass(string? status) => status switch
        {
            "Pending" => "status-pending",
            "Confirmed" => "status-confirmed",
            "Completed" => "status-completed",
            "Cancelled" => "status-cancelled",
            _ => "status-neutral"
        };

        public static string StatusIcon(string? status) => status switch
        {
            "Pending" => "bi-hourglass-split",
            "Confirmed" => "bi-check2-circle",
            "Completed" => "bi-clipboard2-check",
            "Cancelled" => "bi-x-circle",
            _ => "bi-circle"
        };

        public static int Age(DateTime dob)
        {
            var today = DateTime.Today;
            var age = today.Year - dob.Year;
            if (dob.Date > today.AddYears(-age)) age--;
            return Math.Max(age, 0);
        }
    }
}
