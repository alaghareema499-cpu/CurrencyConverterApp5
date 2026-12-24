using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;

namespace CurrencyConverterApp5
{
    public class RateService
    {
        // التاريخ -> (رمز العملة -> سعرها مقابل الدولار)
        private readonly SortedDictionary<DateTime, Dictionary<string, decimal>> _ratesByDate
            = new SortedDictionary<DateTime, Dictionary<string, decimal>>();

        public int DatesCount => _ratesByDate.Count;

        /// <summary>
        /// تحميل كل ملفات JSON من مجلد معين والتحقق من صحتها.
        /// </summary>
        public void LoadFromFolder(string folderPath)
        {
            _ratesByDate.Clear();

            if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
                throw new DirectoryNotFoundException("مجلد ملفات الأسعار غير موجود: " + folderPath);

            string[] files = Directory.GetFiles(folderPath, "*.json");

            if (files.Length == 0)
                throw new FileNotFoundException("لا توجد ملفات JSON للأسعار داخل المجلد: " + folderPath);

            var serializer = new JavaScriptSerializer();
            int loadedCount = 0;

            foreach (string file in files)
            {
                try
                {
                    string json = File.ReadAllText(file);
                    var root = serializer.Deserialize<Dictionary<string, object>>(json);

                    if (root == null ||
                        !root.ContainsKey("date") ||
                        !root.ContainsKey("base") ||
                        !root.ContainsKey("rates"))
                        continue;

                    string dateText = root["date"]?.ToString();
                    string baseCurrency = root["base"]?.ToString();

                    if (!DateTime.TryParseExact(
                            dateText,
                            "yyyy-MM-dd",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out DateTime date))
                        continue;

                    if (!string.Equals(baseCurrency, "USD", StringComparison.OrdinalIgnoreCase))
                        continue;

                    var ratesRaw = root["rates"] as Dictionary<string, object>;
                    if (ratesRaw == null || ratesRaw.Count == 0)
                        continue;

                    var rates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

                    foreach (var item in ratesRaw)
                    {
                        if (item.Value == null) continue;

                        decimal rate;
                        try
                        {
                            rate = System.Convert.ToDecimal(item.Value, CultureInfo.InvariantCulture);
                        }
                        catch
                        {
                            rates.Clear();
                            break;
                        }

                        if (rate <= 0)
                        {
                            rates.Clear();
                            break;
                        }

                        rates[item.Key] = rate;
                    }

                    if (rates.Count == 0)
                        continue;

                    // يجب وجود الدولار بسعر 1
                    if (!rates.ContainsKey("USD") || rates["USD"] != 1m)
                        continue;

                    _ratesByDate[date.Date] = rates;
                    loadedCount++;
                }
                catch
                {
                    // تجاهل أي ملف تالف
                }
            }

            if (_ratesByDate.Count == 0)
                throw new InvalidDataException("لم يتم تحميل أي أسعار صحيحة من ملفات JSON.");
        }

        public List<DateTime> GetAvailableDates()
        {
            return _ratesByDate.Keys.ToList();
        }

        public DateTime GetLatestDate()
        {
            if (_ratesByDate.Count == 0)
                throw new InvalidOperationException("لا توجد أسعار محملة.");

            return _ratesByDate.Keys.Last();
        }

        public Dictionary<string, decimal> GetRates(DateTime date)
        {
            if (!_ratesByDate.TryGetValue(date.Date, out var rates))
                throw new KeyNotFoundException("لا توجد أسعار لهذا التاريخ: " + date.ToString("yyyy-MM-dd"));

            return new Dictionary<string, decimal>(rates, StringComparer.OrdinalIgnoreCase);
        }

        public Dictionary<string, decimal> GetLatestRates(out DateTime latestDate)
        {
            latestDate = GetLatestDate();
            return GetRates(latestDate);
        }

        public List<string> GetCurrencies(DateTime date)
        {
            return GetRates(date)
                .Keys
                .OrderBy(c => c)
                .ToList();
        }

        /// <summary>
        /// الناتج = المبلغ × (سعر العملة الهدف ÷ سعر العملة المصدر)
        /// </summary>
        public decimal Convert(
            decimal amount,
            string fromCurrency,
            string toCurrency,
            DateTime date,
            out decimal unitRate)
        {
            if (amount < 0)
                throw new ArgumentException("المبلغ لا يمكن أن يكون سالباً.");

            if (string.IsNullOrWhiteSpace(fromCurrency) || string.IsNullOrWhiteSpace(toCurrency))
                throw new ArgumentException("يجب اختيار العملتين.");

            var rates = GetRates(date);

            if (!rates.TryGetValue(fromCurrency, out decimal fromRate))
                throw new ArgumentException("عملة المصدر غير موجودة: " + fromCurrency);

            if (!rates.TryGetValue(toCurrency, out decimal toRate))
                throw new ArgumentException("عملة الهدف غير موجودة: " + toCurrency);

            if (fromRate <= 0)
                throw new DivideByZeroException("سعر عملة المصدر غير صالح.");

            unitRate = toRate / fromRate; // سعر وحدة واحدة من المصدر بالهدف
            return amount * unitRate;
        }
    }
}