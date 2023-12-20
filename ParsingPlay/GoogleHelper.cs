using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Sheets.v4;
using Google.Apis.Sheets.v4.Data;
using Google.Apis.Util.Store;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ParsingPlay
{
    class GoogleHelper
    {
        private readonly string token;
        private readonly string sheetFileName;
        private UserCredential credentials;
        private DriveService driveService;
        private SheetsService sheetService;
        private string sheetFileId;
        private string sheetName;

        public string ApplicationName { get; private set; } = "LearningTogetherSharp";

        public string[] Scopes { get; private set; } = new string[] {
            DriveService.Scope.Drive,
        SheetsService.Scope.Spreadsheets};

        public GoogleHelper(string token, string sheetFileName)
        {
            this.token = token;
            this.sheetFileName = sheetFileName;
        }

        internal async Task<bool> Start()
        {
            string credentialPath = Path.Combine(
                Environment.CurrentDirectory,
                ".credentials",
                ApplicationName);
            using (var strm = new MemoryStream(Encoding.UTF8.GetBytes(this.token)))
            {
                this.credentials = await GoogleWebAuthorizationBroker.AuthorizeAsync(
                    clientSecrets: GoogleClientSecrets.FromStream(strm).Secrets,
                    scopes: this.Scopes,
                    user: "user",
                    taskCancellationToken: CancellationToken.None,
                    new FileDataStore(credentialPath, true));
            }

            this.driveService = new DriveService(new Google.Apis.Services.BaseClientService.Initializer
            {
                HttpClientInitializer = this.credentials,
                ApplicationName = ApplicationName,
            });

            this.sheetService = new SheetsService(new Google.Apis.Services.BaseClientService.Initializer
            {
                HttpClientInitializer = this.credentials,
                ApplicationName = ApplicationName,
            });

            var request = this.driveService.Files.List();
            var response = request.Execute();

            foreach (var file in response.Files)
            {
                if (file.Name == this.sheetFileName)
                {
                    this.sheetFileId = file.Id;
                    break;
                }
            }

            if (!string.IsNullOrEmpty(this.sheetFileId))
            {
                var sheetRequest = this.sheetService.Spreadsheets.Get(this.sheetFileId);
                var sheetResponse = sheetRequest.Execute();

                this.sheetName = sheetResponse.Sheets[0].Properties.Title;

                return true;
            }

            return false;
        }
        internal async Task CreateNewSheetAsync(string sheetName)
        {
            // Создаем новый объект листа
            var addSheetRequest = new Request
            {
                AddSheet = new AddSheetRequest
                {
                    Properties = new SheetProperties
                    {
                        Title = sheetName // Устанавливаем название нового листа
                    }
                }
            };

            // Создаем запрос на добавление нового листа
            var batchUpdateSpreadsheetRequest = new BatchUpdateSpreadsheetRequest
            {
                Requests = new List<Request> { addSheetRequest }
            };

            // Выполняем запрос на добавление нового листа
            var request = this.sheetService.Spreadsheets.BatchUpdate(batchUpdateSpreadsheetRequest, this.sheetFileId);
            request.Execute();
            await this.UpdateSheetInfoAsync(sheetName);
        }
        internal async Task UpdateSheetInfoAsync(string newSheetName)
        {
            var spreadsheet =  await this.sheetService.Spreadsheets.Get(this.sheetFileId).ExecuteAsync();
            var sheets = spreadsheet.Sheets;

            foreach (var sheet in sheets)
            {
                if (sheet.Properties.Title == newSheetName)
                {
                    this.sheetName = sheet.Properties.Title;
                    break;
                }
            }
        }
        internal string Get( string cellName)
        {
            var range = this.sheetName + "!" + cellName + ":" + cellName;

            var request = this.sheetService.Spreadsheets.Values.Get(
                 spreadsheetId: this.sheetFileId,
                  range: range
                );

            var response = request.Execute();
            return response.Values?.First()?.First()?.ToString();
        }
        internal void Set( string cellName, string value)
        {  
            var range = this.sheetName + "!" + cellName + ":" + cellName;
            var values = new List<IList<object>> { new List<object> { value } };

            var request = this.sheetService.Spreadsheets.Values.Update(
                new Google.Apis.Sheets.v4.Data.ValueRange { Values = values },
                 spreadsheetId: this.sheetFileId,
                  range: range
                );
            request.ValueInputOption =
                SpreadsheetsResource.ValuesResource.UpdateRequest.ValueInputOptionEnum.USERENTERED;

            var response = request.Execute();
        }
        internal void SetLIstAll(params List<string>[] columnsData)
        {
            if (columnsData.Length == 0)
            {
                throw new ArgumentException("At least one column data should be provided.");
            }

            int rowCount = columnsData[0].Count; // Предполагаем, что количество строк одинаково во всех списках

            var valuesToWrite = new List<IList<object>>();

            for (int i = 0; i < rowCount; i++)
            {
                var rowData = new List<object>();

                // Добавляем данные для каждого столбца в соответствующую строку
                foreach (var column in columnsData)
                {
                    if (i < column.Count)
                    {
                        rowData.Add(column[i]);
                    }
                    else
                    {
                        rowData.Add(""); // или другое пустое значение по умолчанию
                    }
                }

                valuesToWrite.Add(rowData);
            }

            // Определяем диапазон для записи данных
            char lastColumn = (char)('A' + columnsData.Length - 1);
            string range = $"{this.sheetName}!A1:{lastColumn}{valuesToWrite.Count}";

            // Создаем объект ValueRange и устанавливаем в него значения
            var valueRange = new Google.Apis.Sheets.v4.Data.ValueRange
            {
                Values = valuesToWrite
            };

            // Создаем запрос для записи данных в таблицу
            var request = this.sheetService.Spreadsheets.Values.Update(valueRange, this.sheetFileId, range);
            request.ValueInputOption = SpreadsheetsResource.ValuesResource.UpdateRequest.ValueInputOptionEnum.USERENTERED;

            // Выполняем запрос
            var response = request.Execute();
        }
        internal void SetLIst(List<string> columnsData)
        {
            var valuesToWrite = new List<IList<object>>();

            // Предположим, что columnsData имеет ровно 54 элемента
            for (int i = 0; i < columnsData.Count; i++)
            {
                // Создаем новый список для каждой строки в valuesToWrite
                var rowData = new List<object> { columnsData[i] };
                valuesToWrite.Add(rowData);
            }

            // Определяем диапазон для записи данных
            var range = $"{this.sheetName}!A1:A{columnsData.Count}";
            var request = this.sheetService.Spreadsheets.Values.Update(
                new Google.Apis.Sheets.v4.Data.ValueRange { Values =valuesToWrite },
                 spreadsheetId: this.sheetFileId,
                  range: range
                );
            request.ValueInputOption =
                SpreadsheetsResource.ValuesResource.UpdateRequest.ValueInputOptionEnum.USERENTERED;

            var response = request.Execute();
        }
        /* internal void SetAll( params List<List<string>>[] columnsData)
         {
             if (columnsData.Length == 0)
             {
                 throw new ArgumentException("At least one column data should be provided.");
             }

             // Находим максимальную длину из предоставленных списков значений
             int maxRows = columnsData.Max(column => column.Count);

             // Создаем список для хранения значений всех столбцов
             List<IList<object>> valuesToWrite = new List<IList<object>>();

             // Заполняем список данными из предоставленных списков
             for (int row = 0; row < maxRows; row++)
             {
                 var rowData = new List<object>();

                 // Получаем данные для каждого столбца, добавляем их в общий список значений
                 foreach (var column in columnsData)
                 {
                     // Если для данного столбца нет данных в текущей строке, добавляем пустое значение
                     if (row < column.Count)
                     {
                         rowData.Add(column[row]);
                     }
                     else
                     {
                         rowData.Add(""); // или другое пустое значение по умолчанию
                     }
                 }

                 valuesToWrite.Add(rowData);
             }
             // Определяем диапазон для записи данных
             char lastColumn = (char)('A' + columnsData[0].Count - 1);
             string range = $"{this.sheetName}!A1:{lastColumn}{columnsData[0][0].Count}";

             // Создаем объект ValueRange и устанавливаем в него значения
             var valueRange = new Google.Apis.Sheets.v4.Data.ValueRange
             {
                 Values = valuesToWrite
             };

             // Создаем запрос для записи данных в таблицу
             var request = this.sheetService.Spreadsheets.Values.Update(valueRange, this.sheetFileId, range);
             request.ValueInputOption = SpreadsheetsResource.ValuesResource.UpdateRequest.ValueInputOptionEnum.USERENTERED;

             // Выполняем запрос
             var response  = request.Execute();
         }*/
    }
}
