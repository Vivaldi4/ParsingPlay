using System;
using System.IO;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System.Collections.Generic;
using System.Threading;
using System.Text.RegularExpressions;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace ParsingPlay
{
    internal class Program
    {
        private const string Ops = "//button[@aria-label='Подробнее об игре \"Описание игры\"']";//Описание игры
        private const string Price = "#yDmH0d > div.VfPpkd-Sx9Kwc.cC1eCc.UDxLd.PzCPDd.HQdjr.VfPpkd-Sx9Kwc-OWXEXe-FNFY6c > div.VfPpkd-wzTsW > div > div > div > div > div.fysCi > div.G1zzid > div:nth-child(5) > div.reAt0";//Цена за донат
        private const string Game = "#yDmH0d > div.VfPpkd-Sx9Kwc.cC1eCc.UDxLd.PzCPDd.HQdjr.VfPpkd-Sx9Kwc-OWXEXe-FNFY6c > div.VfPpkd-wzTsW > div > div > div > div > div.t8iiQe > div > div > h5";//название игры
        private const string Fake = "#yDmH0d > div.VfPpkd-Sx9Kwc.cC1eCc.UDxLd.PzCPDd.HQdjr.VfPpkd-Sx9Kwc-OWXEXe-FNFY6c > div.VfPpkd-wzTsW > div > div > div > div > div.fysCi > div.G1zzid > div:nth-child(5) > div.q078ud";//проверка на фейк
        static async Task Main(string[] args)
        {
            await Task.Delay(1000);
            ChromeDriverService service = ChromeDriverService.CreateDefaultService();
            ChromeOptions options = new ChromeOptions();
            ChromeDriver driver = new ChromeDriver(service,options);
            Console.WriteLine("Укажите сылку на игру которую хотите проверить без 2х символов");
            string baseUrl = Console.ReadLine(); // Replace with your base URL
            List<string> valuesCodeCountry = new List<string> { "Code country", "BO", "BR", "CL", "CO", "CR", "MX", "PY", "PE", "DZ", "BG", "CZ", "DK", "EG", "GE", "GH", "HU", "IQ", "IL", "JO", "KE", "LI", "MA", "NG", "PL", "NO", "QA", "RO", "SA", "RS", "ZA", "SE", "CH", "TZ", "TR", "AE", "BD", "HK", "IN", "ID", "JP", "MO", "MM", "NZ", "PK", "PH", "KR", "SG", "LK", "TW", "TH", "VN", "KZ", "UA", };
            List<string> valuesCountry = new List<string> { "Country", "Боливия", "Бразилия", "Чили", "Колумбия", "Коста-Рика", "Мексика", "Парагвай", "Перу", "Алжир", "Болгария", "Чехия", "Дания", "Египет", "Грузия", "Гана", "Венгрия", "Ирак", "Израиль", "Иордания", "Кения", "Лихтенштейн", "Марокко", "Нигерия", "Польша", "Норвегия", "Катар", "Румыния", "Саудовская Аравия", "Сербия", "Южно-Африканская Республика", "Швеция", "Швейцария", "Танзания", "Турция", "Объединенные Арабские Эмираты", "Бангладеш", "Гонконг", "Индия", "Индонезия", "Япония", "Макау", "Мьянма", "Новая Зеландия", "Пакистан", "Филиппины", "Южная Корея", "Сингапур", "Шри-Ланка", "Тайвань", "Таиланд", "Вьетнам", "Казахстан", "Украина" };
            List<string> valuesCodeMoney = new List<string> { "Сurrency code", "BOB", "BRL", "CLP", "COP", "CRC", "MXN", "PYG", "PEN", "DZD", "BGN", "CZK", "DKK", "EGP", "GEL", "GHS", "HUF", "IQD", "ILS", "JOD", "KES", "CHF", "MAD", "NGN", "PLN", "NOK", "QAR", "RON", "SAR", "RSD", "ZAR", "SEK", "CHF", "TZS", "TRY", "AED", "BDT", "HKD", "INR", "IDR", "JPY", "MOP", "MMK", "NZD", "PKR", "PHP", "KRW", "SGD", "LKR", "TWD", "THB", "VND", "KZT", "UAH" };
            List<string> valuesMin = new List<string> { "Min Price" };
            List<string> valuesMax = new List<string> { "Max Price" };
            List<string> valuesMinInUsd = new List<string> { "Min in USD" };
            List<string> valuesMaxInUsd = new List<string> { "Max in USD" };
            List<string> allData = new List<string> { };
            // Создаем экземпляр GoogleHelper
            GoogleHelper helper = new GoogleHelper(Settings.Default.GoogleToken, Settings.Default.SheetFileName);
            bool success = await helper.Start();
            if (success)
            {
                for (int i = 1; i < valuesCodeCountry.Count; i++)
                {
                    // Modify the last two characters of the URL
                    string modifiedUrl = $"{baseUrl}{valuesCodeCountry[i]}";

                    // Navigate to the modified URL
                    driver.Navigate().GoToUrl(modifiedUrl);
                    
                    try
                    {
                        //driver.FindElement(By.XPath("//button[@aria-label='Подробнее об игре \"Описание игры\"']")).Click();
                        // Найди элемент кнопки по атрибуту aria-label
                        driver.FindElement(By.XPath(Ops)).Click();

                        System.Threading.Thread.Sleep(1500);

                        // Найди элемент по указанному CSS-селектору
                        var value = driver.FindElement(By.CssSelector(Price)).Text;
                        if (value == "Количество скачиваний: 10 000 000+") {
                            value=driver.FindElement(By.CssSelector("#yDmH0d > div.VfPpkd-Sx9Kwc.cC1eCc.UDxLd.PzCPDd.HQdjr.VfPpkd-Sx9Kwc-OWXEXe-FNFY6c > div.VfPpkd-wzTsW > div > div > div > div > div.fysCi > div.G1zzid > div:nth-child(6) > div.reAt0")).Text;
                        }
                        //Получаю Название игры
                        if (i == 1)
                        {  
                            allData.Add(driver.FindElement(By.CssSelector(Game)).Text); 
                            await helper.CreateNewSheetAsync(allData[0]);
                        }
                        //string pattern = @"(\b\d[\d., ]+\d\b)";
                        string pattern = @"(\b\d{1,3}(?:[., ]\d{3})*(?:,\d{1,2})?\b)";
                        MatchCollection matches = Regex.Matches(value, pattern);
                        if ((driver.FindElement(By.CssSelector(Fake)).Text == "Разрешения") || (driver.FindElement(By.CssSelector(Fake)).Text == "Возрастные ограничения") )
                        {
                            valuesMin.Add("Нет цены!"); valuesMax.Add("Нет цены!");valuesMinInUsd.Add("Нет цены!");valuesMaxInUsd.Add("Нет цены!");
                        }
                        else
                        {
                            foreach (Match match in matches)
                            {
                                string matchValue = match.Groups[1].Value;

                                bool hasFraction = matchValue.Contains(",") || matchValue.Contains(".");
                                if (!hasFraction)
                                {
                                    if (decimal.TryParse(matchValue.Replace(" ", "").Replace(",", "."), out decimal number))
                                    {
                                        if (valuesMin.Count <= i)
                                        {
                                            valuesMin.Add($"{number:0.00}".Replace(" ", ""));
                                        }
                                        else
                                        {
                                            valuesMax.Add($"{number:0.00}".Replace(" ", ""));
                                        }
                                        Console.WriteLine($"{number:0.00}");
                                    }
                                }
                                else
                                {
                                    if (valuesMin.Count <= i)
                                    {
                                        valuesMin.Add(matchValue.Replace(" ", ""));
                                    }
                                    else
                                    {
                                        valuesMax.Add(matchValue.Replace(" ", ""));
                                    }
                                    Console.WriteLine(matchValue);
                                }
                            }

                            Console.WriteLine($"Value of element in {valuesCodeCountry[i]}: {value}");
                            valuesMinInUsd.Add($"=GOOGLEFINANCE(\"{valuesCodeMoney[i]}USD\")*{valuesMin[i]}");
                            valuesMaxInUsd.Add($"=GOOGLEFINANCE(\"{valuesCodeMoney[i]}USD\")*{valuesMax[i]}");
                        }
                    }
                    catch (NoSuchElementException)
                    {
                        Console.WriteLine($"Element not found on {modifiedUrl}"); valuesMax.Add("Нет цены");valuesMin.Add("Нет цены");valuesMaxInUsd.Add("Нет цены");valuesMinInUsd.Add("Нет цены");
                    }

                    // You can add additional logic or actions here

                    // Optional: Add a delay between page accesses to avoid overwhelming the server
                    //System.Threading.Thread.Sleep(2000); // Adjust the delay time (in milliseconds) as needed
                }
                //string filePath = "C:\\Users\\max.REGPALATA\\source\\repos\\ParsingPlay\\outputcsv\\output.csv"; // Путь к вашему CSV файлу
                //WriteToCSV(filePath, allData);
                //Console.WriteLine("Данные успешно записаны в CSV файл.");
                //string newSheetId = helper.CreateNewSheet(allData[0]);
                helper.SetLIstAll(valuesCodeCountry, valuesCountry, valuesMin, valuesMax, valuesCodeMoney, valuesMinInUsd, valuesMaxInUsd);
                //helper.SetAll( new List<List<string>> { valuesCodeCountry, valuesCountry, valuesMin, valuesMax, valuesCodeMoney, valuesMinInUsd, valuesMaxInUsd });
                // Close the browser
                driver.Quit();
            }
            else { Console.WriteLine("Гугл хелпер не стартанул");}
        }
        static void WriteToCSV(string filePath, List<string> allData)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    for (int i = 0; i < allData.Count; i += 3)
                    {
                        writer.WriteLine($"{allData[i]};{allData[i + 1]};{allData[i + 2]}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка: {ex.Message}");
            }
        }

    }
    
}
