using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Shared.Helpers.DateTimeOperation
{
    public static class DateOperation
    {
        public static  string lomardatefrom
        {
            get
            {
                DateTime time = DateTime.Now;
                int hour = time.Hour;

                if (hour >= 0 && hour < 7)
                {
                    DateTime datefrom = DateTime.Today.AddDays(-1);
                    string fromdate = string.Empty;

                    return fromdate = datefrom.ToString("yyyy-MM-dd 07:00:00");
                }
                else
                {
                    DateTime datefrom = DateTime.Today.AddDays(0);
                    string fromdate = string.Empty;

                    return fromdate = datefrom.ToString("yyyy-MM-dd 07:00:00");
                }



            }
        }

        public static DateTime lomardatetime
        {
            get
            {
                DateTime time = DateTime.Now;
                int hour = time.Hour;

                if (hour >= 0 && hour < 7)
                {
                    DateTime datefrom = DateTime.Today.AddDays(-1);
                    string fromdate = datefrom.ToString("yyyy-MM-dd 11:30:00");

                    return DateTime.ParseExact(fromdate, "yyyy-MM-dd HH:mm:ss", null);

                }
                else
                {
                    DateTime datefrom = DateTime.Today.AddDays(0);
                    string fromdate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");

                    return DateTime.ParseExact(fromdate, "yyyy-MM-dd HH:mm:ss.fff", null);
                }



            }
        }

        public static DateTime lomardate
        {

            get
            {
                DateTime time = DateTime.Now;
                int hour = time.Hour;

                if (hour >= 0 && hour < 7)
                {
                    DateTime datefrom = DateTime.Today.AddDays(-1);
                    string fromdate = datefrom.ToString();

                    return DateTime.ParseExact(fromdate, "yyyy-MM-dd", null);
                }
                else
                {
                    DateTime datefrom = DateTime.Today.AddDays(0);
                    string fromdate = datefrom.ToString();

                    return DateTime.ParseExact(fromdate, "yyyy-MM-dd", null);
                }



            }
        }

        public static string lomardateto
        {

            get
            {
                DateTime time = DateTime.Now;
                int hour = time.Hour;

                if (hour >= 0 && hour < 7)
                {
                    DateTime dateto = DateTime.Today.AddDays(0);
                    string todate = string.Empty;

                    return todate = dateto.ToString("yyyy-MM-dd 07:00:00");
                }
                else
                {
                    DateTime dateto = DateTime.Today.AddDays(+1);
                    string todate = string.Empty;

                    return todate = dateto.ToString("yyyy-MM-dd 07:00:00");
                }



            }
        }

        public static string lomardatehigri
        {
            get
            {
                return ConvertDateCalendar(DateTime.Now);
            }
        }

        public static string ConvertDateCalendar(DateTime DateConv)
        {
            string Calendar = "Hijri";
            string DateLangCulture = "en-US";
            System.Globalization.DateTimeFormatInfo DTFormat;
            DateLangCulture = DateLangCulture.ToLower();
            /// We can't have the hijri date writen in English. We will get a runtime error - LAITH - 11/13/2005 1:01:45 PM -

            if (Calendar == "Hijri" && DateLangCulture.StartsWith("en-"))
            {
                DateLangCulture = "ar-sa";
            }

            /// Set the date time format to the given culture - LAITH - 11/13/2005 1:04:22 PM -
            DTFormat = new System.Globalization.CultureInfo(DateLangCulture, false).DateTimeFormat;

            /// Set the calendar property of the date time format to the given calendar - LAITH - 11/13/2005 1:04:52 PM -
            switch (Calendar)
            {
                case "Hijri":
                    DTFormat.Calendar = new System.Globalization.HijriCalendar();
                    break;

                case "Gregorian":
                    DTFormat.Calendar = new System.Globalization.GregorianCalendar();
                    break;

                default:
                    return "";
            }

            /// We format the date structure to whatever we want - LAITH - 11/13/2005 1:05:39 PM -
            DTFormat.ShortDatePattern = "dd/MM/yyyy";
            return (DateConv.Date.ToString("f", DTFormat));
        }

    }
}
