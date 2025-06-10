using Contracts.Other;
using Contracts.SearchModels;
using Contracts.StorageContracts;
using Contracts.ViewModels;
using PdfSharp.Drawing.Layout;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Contracts.BusinesLogicContracts;
using System.Drawing;
using System.ComponentModel;
using System.Reflection;

namespace BusinessLogic
{
    public class ReportLogic: IReportLogic
    {
        private readonly IRoomStorage _roomStorage;
        private readonly IBuildingStorage _buildingStorage;
        private readonly ILessonStorage _lessonStorage;

        public ReportLogic(IRoomStorage RoomStorage, IBuildingStorage buildingStorage, ILessonStorage lessonStorage)
        {
            _roomStorage = RoomStorage;
            _buildingStorage = buildingStorage;
            _lessonStorage = lessonStorage;
        }

        public async Task<byte[]> CreateDoc(RoomReport? model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            // Создаем PDF-документ
            using var document = new PdfDocument();
            var page = document.AddPage();
            page.Size = PdfSharp.PageSize.A4;

            // Настройки шрифтов
            XFont titleFont = new XFont(model.FontStyle, 14);
            XFont regularFont = new XFont(model.FontStyle, 12);
            XFont boldFont = new XFont(model.FontStyle, 12, XFontStyleEx.Bold);
            if (model.FontStyle == "none")
            {
                titleFont = new XFont("Arial", 14);
                regularFont = new XFont("Arial", 12);
                boldFont = new XFont("Arial", 12, XFontStyleEx.Bold);
            }
            if (model.FontSize == "small")
            {
                titleFont = new XFont("Arial", 12);
                regularFont = new XFont("Arial", 10);
                boldFont = new XFont("Arial", 10, XFontStyleEx.Bold);
            }

            // Создаем графический контекст
            using var gfx = XGraphics.FromPdfPage(page);
            var tf = new XTextFormatter(gfx);

            double marginLeft = 20;
            double marginTop = 50;
            double lineSpacing = 20;
            double yPosition = marginTop;
            double contentWidth = page.Width - marginLeft;

            if (model.FontStyle == "Vernada")
            {
                lineSpacing += 5;
            }

            tf.Alignment = XParagraphAlignment.Right;
            tf.DrawString(
                $"УТВЕРЖДАЮ\nИ. о. ректора УлГТУ\n_____________________\n {model.date.Date.ToString("dd.MM.yyyy")}",
                regularFont, XBrushes.Black, new XRect(marginLeft, yPosition, contentWidth - 10, page.Height));

            yPosition += lineSpacing * 3;
            if (model.FontStyle == "Vernada")
            {
                yPosition += 20;
            }

            if (model.Type == 1)
            {
                tf.Alignment = XParagraphAlignment.Center;
                tf.DrawString(
                    $"АКТ\nприемки в эксплуатацию аудитории №{model.RoomNumber}, уч. корпуса {model.BuildingNumber}",
                    titleFont, XBrushes.Black, new XRect(marginLeft, yPosition, contentWidth, page.Height));

                yPosition += lineSpacing * 3;

                tf.Alignment = XParagraphAlignment.Left;
                tf.DrawString(
                    $"Действующая комиссия произвела осмотр подготовленного к приемке в эксплуатацию" +
                    $"по адресу: г. Ульяновск, ул. Северный венец д.32, {model.BuildingNumber} учебный корпус, аудитория №{model.RoomNumber}.\r\n",
                    regularFont, XBrushes.Black, new XRect(marginLeft, yPosition, contentWidth, page.Height));

                yPosition += lineSpacing * 2;

                tf.DrawString(
                    $"Комиссия установила: состояние лаборатории, помещения, рабочих мест, вентиляционных систем, электрических сетей, " +
                    $"размещение оборудования, обеспечение средствами пожаротушения, инструкцией по охране труда и пожарной безопасности " +
                    $"при работе в аудитории, соответствует предъявленным требованиям и обеспечивает безопасные и здоровые условия труда и занятий.\r\n",
                    regularFont, XBrushes.Black, new XRect(marginLeft, yPosition, contentWidth, page.Height));

                yPosition += lineSpacing * 4;

                tf.DrawString(
                    $"Заключение. Предъявленную к приемке аудиторию {model.RoomNumber} принять в эксплуатацию",
                    regularFont, XBrushes.Black, new XRect(marginLeft, yPosition, contentWidth, page.Height));

                yPosition += lineSpacing * 2;
            }

            if (model.Type == 2)
            {
                tf.Alignment = XParagraphAlignment.Center;
                tf.DrawString(
                    $"АКТ\nвывода из эксплуатации аудитории №{model.RoomNumber}, уч. корпуса {model.BuildingNumber}",
                    titleFont, XBrushes.Black, new XRect(marginLeft, yPosition, contentWidth, page.Height));

                yPosition += lineSpacing * 3;

                tf.Alignment = XParagraphAlignment.Left;
                tf.DrawString(
                    $"Действующая комиссия произвела осмотр аудитории, подлежащей выводу из эксплуатации " +
                    $"по адресу: г. Ульяновск, ул. Северный венец д.32, {model.BuildingNumber} учебный корпус, аудитория №{model.RoomNumber}.\r\n",
                    regularFont, XBrushes.Black, new XRect(marginLeft, yPosition, contentWidth, page.Height));

                yPosition += lineSpacing * 2;

                tf.DrawString(
                    $"Комиссия установила: состояние лаборатории, помещения, рабочих мест, вентиляционных систем, электрических сетей, " +
                    $"размещение оборудования, обеспечение средствами пожаротушения, инструкцией по охране труда и пожарной безопасности " +
                    $"при работе в аудитории, не соответствует предъявленным требованиям и не обеспечивает безопасные и здоровые условия труда и занятий.\r\n",
                    regularFont, XBrushes.Black, new XRect(marginLeft, yPosition, contentWidth, page.Height));

                yPosition += lineSpacing * 4;

                tf.DrawString(
                    $"Заключение. Аудиторию №{model.RoomNumber} вывести из эксплуатации",
                    regularFont, XBrushes.Black, new XRect(marginLeft, yPosition, contentWidth, page.Height));

                yPosition += lineSpacing * 2;
            }

            if (model.Type == 3)
            {
                tf.Alignment = XParagraphAlignment.Center;
                tf.DrawString(
                    $"АКТ\nвывода из эксплуатации аудитории №{model.RoomNumber}, уч. корпуса {model.BuildingNumber} в связи с ремонтом",
                    titleFont, XBrushes.Black, new XRect(marginLeft, yPosition, contentWidth, page.Height));

                yPosition += lineSpacing * 3;

                tf.Alignment = XParagraphAlignment.Left;
                tf.DrawString(
                    $"Действующая комиссия произвела осмотр аудитории, подлежащей выводу из эксплуатации " +
                    $"по адресу: г. Ульяновск, ул. Северный венец д.32, {model.BuildingNumber} учебный корпус, аудитория №{model.RoomNumber}.\r\n",
                    regularFont, XBrushes.Black, new XRect(marginLeft, yPosition, contentWidth, page.Height));

                yPosition += lineSpacing * 2;

                tf.DrawString(
                    $"Комиссия установила: состояние лаборатории, помещения, рабочих мест, вентиляционных систем, электрических сетей, " +
                    $"размещение оборудования, обеспечение средствами пожаротушения, инструкцией по охране труда и пожарной безопасности " +
                    $"при работе в аудитории, не соответствует предъявленным требованиям и не обеспечивает безопасные и здоровые условия труда и занятий.\r\n",
                    regularFont, XBrushes.Black, new XRect(marginLeft, yPosition, contentWidth, page.Height));

                yPosition += lineSpacing * 4;

                tf.DrawString(
                    $"Заключение. Аудиторию №{model.RoomNumber} вывести из эксплуатации для проведения ремонтных работ с {model.date.Date.ToString("dd.MM.yyyy")} по {model.dateEnd.Value.Date.ToString("dd.MM.yyyy")}",
                    regularFont, XBrushes.Black, new XRect(marginLeft, yPosition, contentWidth, page.Height));

                yPosition += lineSpacing * 2;
            }

            foreach (var signature in model.signs)
            {
                tf.DrawString($"{signature.Position}          ___________________________ /{signature.Name}/", regularFont,
                    XBrushes.Black, new XRect(marginLeft, yPosition, contentWidth, page.Height));
                yPosition += lineSpacing * 2;
            }

            // Сохраняем в MemoryStream
            using var stream = new MemoryStream();
            document.Save(stream, false);
            return stream.ToArray();
        }

        public async Task<byte[]> CreateRoomCard(RoomCard model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            using var document = new PdfDocument();

            // ============== СТРАНИЦА 1: ТИТУЛЬНЫЙ ЛИСТ ==============
            var titlePage = document.AddPage();
            titlePage.Size = PdfSharp.PageSize.A4;

            using (var titleGfx = XGraphics.FromPdfPage(titlePage))
            {
                // Шрифты
                XFont mainFont = new XFont(model.FontStyle, 18, XFontStyleEx.Bold);
                XFont secondaryFont = new XFont(model.FontStyle, 14);

                if (model.FontSize == "small")
                {
                    mainFont = new XFont(model.FontStyle, 16, XFontStyleEx.Bold);
                    secondaryFont = new XFont(model.FontStyle, 12);
                }

                if (model.FontStyle == "none")
                {
                    mainFont = new XFont("Arial", 18, XFontStyleEx.Bold);
                    secondaryFont = new XFont("Arial", 14);
                }

                // Центральные координаты
                double centerX = titlePage.Width / 2;
                double centerY = titlePage.Height / 2;

                string imagePath = "..\\BusinessLogic\\images\\headReport.jpg";
                XImage logo = XImage.FromFile(imagePath);
                titleGfx.DrawImage(logo, new XRect(20, 10, titlePage.Width-40, 100));

                // Формируем текст
                string line1 = "САНИТАРНО-ТЕХНИЧЕСКИЙ ПАСПОРТ №_______";
                string line2 = $"аудитория {model.RoomNumber} учебный корпус {model.BuildingNumber}";

                // Рисуем строки
                titleGfx.DrawString(line1, mainFont, XBrushes.Black,
                                  new XRect(0, centerY - 40, titlePage.Width, 30),
                                  XStringFormats.TopCenter);

                titleGfx.DrawString(line2, secondaryFont, XBrushes.Black,
                                  new XRect(0, centerY, titlePage.Width, 30),
                                  XStringFormats.TopCenter);
            }

            // Инициализация шрифтов для таблиц
            XFont sectionFont = new XFont(model.FontStyle, 12, XFontStyleEx.Bold);
            XFont regularFont = new XFont(model.FontStyle, 12);
            XFont boldFont = new XFont(model.FontStyle, 12, XFontStyleEx.Bold);

            if (model.FontStyle == "none")
            {
                sectionFont = new XFont("Arial", 12, XFontStyleEx.Bold);
                regularFont = new XFont("Arial", 12);
                boldFont = new XFont("Arial", 12, XFontStyleEx.Bold);
            }
            else if (model.FontStyle == "Verdana")
            {
                sectionFont = new XFont("Verdana", 10, XFontStyleEx.Bold);
                regularFont = new XFont("Verdana", 10);
                boldFont = new XFont("Verdana", 10, XFontStyleEx.Bold);
            }

            if (model.FontSize == "small")
            {
                sectionFont = new XFont(model.FontStyle, 10, XFontStyleEx.Bold);
                regularFont = new XFont(model.FontStyle, 10);
                boldFont = new XFont(model.FontStyle, 10, XFontStyleEx.Bold);

                if (model.FontStyle == "Verdana")
                {
                    sectionFont = new XFont("Verdana", 8, XFontStyleEx.Bold);
                    regularFont = new XFont("Verdana", 8);
                    boldFont = new XFont("Verdana", 8, XFontStyleEx.Bold);
                }
            }

            // ============== ФУНКЦИЯ ДЛЯ РИСОВАНИЯ ТАБЛИЦ ==============
            void DrawTable(PdfPage page, XGraphics gfx, ref double yPosition,
                  List<TableRow> rows, string title,
                  (string Header, double Width)[] columns)
            {
                const double marginLeft = 20;
                const double marginTop = 50;
                const double cellPadding = 4;
                double contentWidth = page.Width - marginLeft * 2;
                double pageBottom = page.Height - 50;

                // Вычисляем высоту строки текста
                double lineHeight = gfx.MeasureString("A", regularFont).Height;

                // Функция для переноса текста
                List<string> WrapText(string text, double maxWidth)
                {
                    if (string.IsNullOrEmpty(text))
                        return new List<string> { "" };

                    var result = new List<string>();
                    var words = text.Split(' ');
                    var currentLine = new StringBuilder();

                    foreach (var word in words)
                    {
                        var testLine = currentLine.Length > 0
                            ? currentLine + " " + word
                            : word;

                        if (gfx.MeasureString(testLine, regularFont).Width <= maxWidth)
                        {
                            currentLine.Append(currentLine.Length > 0 ? " " + word : word);
                        }
                        else
                        {
                            if (currentLine.Length > 0)
                            {
                                result.Add(currentLine.ToString());
                                currentLine.Clear();
                            }

                            // Обработка длинных слов без пробелов
                            foreach (var character in word)
                            {
                                var testChar = currentLine + character.ToString();
                                if (gfx.MeasureString(testChar, regularFont).Width > maxWidth)
                                {
                                    result.Add(currentLine.ToString());
                                    currentLine.Clear();
                                }
                                currentLine.Append(character);
                            }
                        }
                    }

                    if (currentLine.Length > 0)
                        result.Add(currentLine.ToString());

                    return result;
                }

                // Заголовок таблицы
                if (!string.IsNullOrEmpty(title))
                {
                    gfx.DrawString(title, sectionFont, XBrushes.Black,
                                  new XRect(marginLeft, yPosition, contentWidth, lineHeight),
                                  XStringFormats.CenterLeft);
                    yPosition += lineHeight;
                }

                // Заголовки столбцов
                double headerHeight = lineHeight + cellPadding * 2;
                double x = marginLeft;
                foreach (var col in columns)
                {
                    gfx.DrawRectangle(XPens.Black, XBrushes.LightGray,
                                     new XRect(x, yPosition, col.Width, headerHeight));
                    gfx.DrawString(col.Header, boldFont, XBrushes.Black,
                                  new XRect(x, yPosition, col.Width, headerHeight),
                                  XStringFormats.Center);
                    x += col.Width;
                }
                yPosition += headerHeight;

                // Данные таблицы
                foreach (var row in rows)
                {
                    // Подготовка текста с переносами
                    var cellLines = new List<List<string>>();
                    int maxLineCount = 1;

                    for (int i = 0; i < row.Cells.Count; i++)
                    {
                        double maxWidth = columns[i].Width - 10; // Отступы 5+5
                        var lines = WrapText(row.Cells[i], maxWidth);
                        cellLines.Add(lines);
                        if (lines.Count > maxLineCount) maxLineCount = lines.Count;
                    }

                    // Вычисление высоты строки
                    double rowHeight = maxLineCount * lineHeight + cellPadding * 2;

                    // Проверка на переполнение страницы
                    if (yPosition + rowHeight > pageBottom)
                    {
                        page = document.AddPage();
                        page.Size = PdfSharp.PageSize.A4;
                        gfx = XGraphics.FromPdfPage(page);
                        yPosition = marginTop;

                        // Перерисовка заголовков
                        x = marginLeft;
                        foreach (var col in columns)
                        {
                            gfx.DrawRectangle(XPens.Black, XBrushes.LightGray,
                                            new XRect(x, yPosition, col.Width, headerHeight));
                            gfx.DrawString(col.Header, boldFont, XBrushes.Black,
                                          new XRect(x, yPosition, col.Width, headerHeight),
                                          XStringFormats.Center);
                            x += col.Width;
                        }
                        yPosition += headerHeight;
                    }

                    // Рисование ячеек
                    x = marginLeft;
                    for (int i = 0; i < row.Cells.Count; i++)
                    {
                        gfx.DrawRectangle(XPens.Black, XBrushes.White,
                                        new XRect(x, yPosition, columns[i].Width, rowHeight));

                        double textY = yPosition + cellPadding;
                        foreach (var line in cellLines[i])
                        {
                            gfx.DrawString(line, regularFont, XBrushes.Black,
                                          new XRect(x + 5, textY, columns[i].Width - 10, lineHeight),
                                          XStringFormats.CenterLeft);
                            textY += lineHeight;
                        }

                        x += columns[i].Width;
                    }
                    yPosition += rowHeight;
                }

                yPosition += 30;
            }

            // ============== ТАБЛИЦА 1: ТЕХНИЧЕСКОЕ ОСНАЩЕНИЕ ==============
            if (model.RoomTechnics?.Any() == true)
            {
                var techPage = document.AddPage();
                techPage.Size = PdfSharp.PageSize.A4;
                using var gfx = XGraphics.FromPdfPage(techPage);

                double yPosition = 50;
                double contentWidth = techPage.Width - 40;

                // Подготавливаем данные
                var techRows = model.RoomTechnics.Select(t =>
                    new TableRow(new List<string> { t.TechnicName, t.Quantity.ToString(), (string.IsNullOrEmpty(t.Descriprion) ? "---" : t.Descriprion) })
                ).ToList();

                var techColumns = new (string, double)[]
                {
                    ("Наименование", contentWidth * 0.3),
                    ("Количество", contentWidth * 0.2),
                    ("Характеристика", contentWidth * 0.5),
                };

                DrawTable(techPage, gfx, ref yPosition, techRows, "Техническое оснащение:", techColumns);
            }

            // ============== ТАБЛИЦА 2: ИСТОРИЯ ИЗМЕНЕНИЙ ==============
            if (model.Histories?.Any() == true)
            {
                var historyPage = document.AddPage();
                historyPage.Size = PdfSharp.PageSize.A4;
                using var gfx = XGraphics.FromPdfPage(historyPage);

                double yPosition = 50;
                double contentWidth = historyPage.Width - 40;

                // Подготавливаем данные
                var historyRows = model.Histories.Select(h =>
                {
                    string date = h.EndDate.HasValue
                        ? $"{h.StartDate:dd.MM.yyyy} - {h.EndDate:dd.MM.yyyy}"
                        : $"{h.StartDate:dd.MM.yyyy}";
                    return new TableRow(new List<string> { date, h.Comment ?? string.Empty });
                }).ToList();

                var historyColumns = new (string, double)[]
                {
                    ("Дата", contentWidth * 0.3),
                    ("Комментарий", contentWidth * 0.7)
                };

                DrawTable(historyPage, gfx, ref yPosition, historyRows, "История изменений:", historyColumns);
            }

            // ============== ТАБЛИЦА 3: ХАРАКТЕРИСТИКИ ПОМЕЩЕНИЯ ==============
            var room = await _roomStorage.GetElement(new RoomSearchModel() { Id = model.RoomId });
            if (model != null)
            {
                var characteristicsPage = document.AddPage();
                characteristicsPage.Size = PdfSharp.PageSize.A4;
                using var gfx = XGraphics.FromPdfPage(characteristicsPage);
                double yPosition = 50;
                double contentWidth = characteristicsPage.Width - 40;
                // Подготавливаем данные
                var characteristicsRows = new List<TableRow>
                {
                    new TableRow(new List<string> { "1. Назначение лекционного класса", !string.IsNullOrWhiteSpace(room.Purpose) ? room.Purpose : "---" }),
                    new TableRow(new List<string> { "2. Категория помещения (по СНиП, ПУЭ)", !string.IsNullOrWhiteSpace(room.Category) ? room.Category : "---" }),
                    new TableRow(new List<string> { "3. Площадь общая (м²)", room.TotalArea.HasValue && room.TotalArea.Value != 0 ? room.TotalArea.Value.ToString() : "---" }),
                    new TableRow(new List<string> { "4. Площадь, занимаемая оборудованием (ПК) (м²)", room.EquipmentArea.HasValue && room.EquipmentArea.Value != 0 ? room.EquipmentArea.Value.ToString() : "---" }),
                    new TableRow(new List<string> { "7. Количество рабочих мест", room.NumberOfWorkstations.HasValue && room.NumberOfWorkstations.Value != 0 ? room.NumberOfWorkstations.Value.ToString() : "---" }),
                    new TableRow(new List<string> { "8. Предельная нагрузка на перекрытие (кг/м²)", room.MaximumLoad.HasValue && room.MaximumLoad.Value != 0 ? room.MaximumLoad.Value.ToString() : "---" }),
                    new TableRow(new List<string> { "9. Вид освещения", !string.IsNullOrWhiteSpace(room.LightingType) ? room.LightingType : "---" }),
                    new TableRow(new List<string> { "10. Освещенность (лк)", room.Illuminance.HasValue && room.Illuminance.Value != 0 ? room.Illuminance.Value.ToString() : "---" }),
                    new TableRow(new List<string> { "11. Система вентиляции", !string.IsNullOrWhiteSpace(room.VentilationSystem) ? room.VentilationSystem : "---" }),
                    new TableRow(new List<string> { "12. Система отопления", !string.IsNullOrWhiteSpace(room.HeatingSystem) ? room.HeatingSystem : "---" }),
                    new TableRow(new List<string> { "13. Температура и влажность", !string.IsNullOrWhiteSpace(room.TemperatureAndHumidity) ? room.TemperatureAndHumidity : "---" }),
                    new TableRow(new List<string> { "14. Система водоснабжения", !string.IsNullOrWhiteSpace(room.WaterSupplySystem) ? room.WaterSupplySystem : "---" }),
                    new TableRow(new List<string> { "15. Система канализации", !string.IsNullOrWhiteSpace(room.SewageSystem) ? room.SewageSystem : "---" }),
                    new TableRow(new List<string> { "16. Наличие централизованных разводок", !string.IsNullOrWhiteSpace(room.CentralizedPipelines) ? room.CentralizedPipelines : "---" }),
                    new TableRow(new List<string> { "17. Система защиты электроустановок и электрооборудования", !string.IsNullOrWhiteSpace(room.ElectricalProtectionSystem) ? room.ElectricalProtectionSystem : "---" }),
                    new TableRow(new List<string> { "18. Наличие сигнализации", !string.IsNullOrWhiteSpace(room.AlarmSystem) ? room.AlarmSystem : "---" }),
                    new TableRow(new List<string> { "19. Предохранительная техника", !string.IsNullOrWhiteSpace(room.ProtectiveEquipment) ? room.ProtectiveEquipment : "---" }),
                    new TableRow(new List<string> { "20. Система или средства пожаротушения", !string.IsNullOrWhiteSpace(room.FireExtinguishingSystem) ? room.FireExtinguishingSystem : "---" }),
                    new TableRow(new List<string> { "21. Наличие средств оказания первой доврачебной помощи", !string.IsNullOrWhiteSpace(room.FirstAidKit) ? room.FirstAidKit : "---" })
                };

                var characteristicsColumns = new (string Header, double Width)[]
                {
                    ("Пункт", contentWidth * 0.3),
                    ("Характеристика", contentWidth * 0.7)
                };

                DrawTable(characteristicsPage, gfx, ref yPosition, characteristicsRows, "Характеристики помещения:", characteristicsColumns);
            }

            // ============== СТРАНИЦА С ФОТОГРАФИЕЙ ПОМЕЩЕНИЯ ==============
            if (room != null && !string.IsNullOrWhiteSpace(room.ImageString))
            {
                var photoPage = document.AddPage();
                photoPage.Size = PdfSharp.PageSize.A4;
                using var gfx = XGraphics.FromPdfPage(photoPage);

                double margin = 50;
                double maxWidth = photoPage.Width - 2 * margin;
                double maxHeight = photoPage.Height - 2 * margin;

                // Обрабатываем Base64 (удаляем data-uri префикс при наличии)
                string base64Data = room.ImageString;
                int commaIndex = base64Data.IndexOf(',');
                if (commaIndex != -1)
                {
                    base64Data = base64Data.Substring(commaIndex + 1);
                }

                try
                {
                    // Конвертируем Base64 в изображение
                    byte[] imageBytes = Convert.FromBase64String(base64Data);
                    using var ms = new MemoryStream(imageBytes);
                    XImage image = XImage.FromStream(ms);

                    // Рассчитываем пропорции
                    double ratioX = maxWidth / image.PixelWidth;
                    double ratioY = maxHeight / image.PixelHeight;
                    double ratio = Math.Min(ratioX, ratioY);

                    // Новые размеры с сохранением пропорций
                    double newWidth = image.PixelWidth * ratio;
                    double newHeight = image.PixelHeight * ratio;

                    // Центрируем изображение
                    double x = margin + (maxWidth - newWidth) / 2;
                    double y = margin + (maxHeight - newHeight) / 2;

                    // Рисуем изображение
                    gfx.DrawImage(image, x, y, newWidth, newHeight);

                    // Добавляем подпись
                    XFont font = new XFont(model.FontStyle ?? "Arial", 12);
                    gfx.DrawString("План помещения", font, XBrushes.Black,
                                  new XRect(0, 20, photoPage.Width, 20),
                                  XStringFormats.TopCenter);
                }
                catch
                {
                    // Обработка ошибок (некорректный Base64 или формат изображения)
                    XFont font = new XFont("Arial", 14);
                    gfx.DrawString("Ошибка загрузки изображения", font, XBrushes.Red,
                                  new XRect(0, photoPage.Height / 2, photoPage.Width, 30),
                                  XStringFormats.TopCenter);
                }
            }

            // Сохраняем в MemoryStream
            using var stream = new MemoryStream();
            document.Save(stream, false);
            return stream.ToArray();
        }

        // Вспомогательный класс для строк таблицы
        private class TableRow
        {
            public List<string> Cells { get; }
            public TableRow(List<string> cells) => Cells = cells;
        }

        public async Task<byte[]> CreateAnalisis()
        {
            var rooms = await _roomStorage.GetFullList();

            // Создаем новый документ
            using var document = new PdfDocument();
            var page = document.AddPage();
            page.Size = PdfSharp.PageSize.A4;
            var gfx = XGraphics.FromPdfPage(page);
            var font = new XFont("Arial", 12, XFontStyleEx.Regular);
            var brush = XBrushes.Black;

            List<string> res = new();

            var lessons = await _lessonStorage.GetFullList();

            var uniqueTimeSlots = lessons
                .GroupBy(l => new { l.Day, l.Time, l.RoomId })
                .Select(g => g.First())
                .ToList();

            // Группируем уникальные временные слоты по аудиториям
            var roomUsage = uniqueTimeSlots
                .GroupBy(slot => slot.RoomId) // Группируем по ID аудитории
                .Select(g => new
                {
                    RoomNumber = g.First().RoomNumber, // Берем номер аудитории из первого элемента группы
                    Count = g.Count() // Количество уроков в этой аудитории
                })
                .ToList();

            foreach (var item in roomUsage)
            {
                float result = ((float)item.Count)/48f*100f;
                res.Add($"Аудитория {item.RoomNumber}: {result}% времени занята");
            }


            var yPosition = 50; // Начальная позиция по Y (от верхнего края)
            const int lineHeight = 20; // Высота строки
            const int xPosition = 50; // Отступ слева

            // Добавляем заголовок
            gfx.DrawString("Анализ загруженности аудиторий",
                          new XFont("Arial", 16, XFontStyleEx.Bold),
                          brush,
                          new XPoint(xPosition, yPosition));
            yPosition += lineHeight * 2; // Пропуск строки после заголовка

            // Добавляем каждую строку из res
            foreach (var line in res)
            {
                gfx.DrawString(line, font, brush, new XPoint(xPosition, yPosition));
                yPosition += lineHeight;
            }

            // Сохраняем в MemoryStream
            using var stream = new MemoryStream();
            document.Save(stream, false);
            return stream.ToArray();
        }
    }
}
