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
                int size = 0;
                
                XFont mainFont = new XFont(model.FontStyle, 18, XFontStyleEx.Bold);
                XFont secondaryFont = new XFont(model.FontStyle, 14);
                if (model.FontSize == "small")
                {
                    mainFont = new XFont(model.FontStyle, 16, XFontStyleEx.Bold);
                    mainFont = new XFont(model.FontStyle, 12);
                }

                if (model.FontStyle == "none")
                {
                    mainFont = new XFont("Arial", 18, XFontStyleEx.Bold);
                    secondaryFont = new XFont("Arial", 14);
                }

                // Центральные координаты
                double centerX = titlePage.Width / 2;
                double centerY = titlePage.Height / 2;

                // Формируем текст
                string line1 = "САНИТАРНО-ТЕХНИЧЕСКИЙ ПАСПОРТ №_______";
                string line2 = $"аудитория      {model.RoomNumber} учебный корпус {model.BuildingNumber}";

                // Рисуем первую строку
                titleGfx.DrawString(line1,
                                  mainFont,
                                  XBrushes.Black,
                                  new XRect(0, centerY - 40, titlePage.Width, 30),
                                  XStringFormats.TopCenter);

                // Рисуем вторую строку
                titleGfx.DrawString(line2,
                                  secondaryFont,
                                  XBrushes.Black,
                                  new XRect(0, centerY, titlePage.Width, 30),
                                  XStringFormats.TopCenter);
            }

            // ============== СТРАНИЦА 2: ТАБЛИЦЫ ==============
            var contentPage = document.AddPage();
            contentPage.Size = PdfSharp.PageSize.A4;
            using (var gfx = XGraphics.FromPdfPage(contentPage))
            {
                // Настройки шрифтов
                XFont titleFont = new XFont(model.FontStyle, 14, XFontStyleEx.Bold);
                XFont sectionFont = new XFont(model.FontStyle, 12, XFontStyleEx.Bold);
                XFont regularFont = new XFont(model.FontStyle, 12);
                XFont boldFont = new XFont(model.FontStyle, 12, XFontStyleEx.Bold);

                if (model.FontStyle == "none")
                {
                    titleFont = new XFont("Arial", 14, XFontStyleEx.Bold);
                    sectionFont = new XFont("Arial", 12, XFontStyleEx.Bold);
                    regularFont = new XFont("Arial", 12);
                    titleFont = new XFont("Arial", 12, XFontStyleEx.Bold);
                }
                if (model.FontStyle == "Verdana")
                {
                    titleFont = new XFont("Verdana", 12, XFontStyleEx.Bold);
                    sectionFont = new XFont("Verdana", 10, XFontStyleEx.Bold);
                    regularFont = new XFont("Verdana", 10);
                    titleFont = new XFont("Verdana", 10, XFontStyleEx.Bold);
                }

                if (model.FontSize == "small")
                {
                    titleFont = new XFont(model.FontStyle, 12, XFontStyleEx.Bold);
                    sectionFont = new XFont(model.FontStyle, 10, XFontStyleEx.Bold);
                    regularFont = new XFont(model.FontStyle, 10);
                    titleFont = new XFont(model.FontStyle, 10, XFontStyleEx.Bold);

                    if (model.FontStyle == "Verdana")
                    {
                        titleFont = new XFont("Verdana", 10, XFontStyleEx.Bold);
                        sectionFont = new XFont("Verdana", 8, XFontStyleEx.Bold);
                        regularFont = new XFont("Verdana", 8);
                        titleFont = new XFont("Verdana", 8, XFontStyleEx.Bold);
                    }
                }

                double marginLeft = 20;
                double marginTop = 50;
                double lineSpacing = 20;
                double yPosition = marginTop;
                double contentWidth = contentPage.Width - marginLeft * 2;
                double rowHeight = 25;

                // Заголовок на второй странице
                gfx.DrawString($"Техническое оснащение аудитории",
                              titleFont,
                              XBrushes.Black,
                              new XRect(marginLeft, yPosition, contentWidth, 30),
                              XStringFormats.TopLeft);
                yPosition += 40;

                // Таблица техники
                if (model.RoomTechnics?.Any() == true)
                {
                    gfx.DrawString("Техническое оснащение:",
                                  sectionFont,
                                  XBrushes.Black,
                                  new XRect(marginLeft, yPosition, contentWidth, rowHeight),
                                  XStringFormats.CenterLeft);
                    yPosition += rowHeight;

                    // Заголовки таблицы
                    var techColumns = new (string Header, double Width)[]
                    {
                ("Наименование", contentWidth * 0.7),
                ("Количество", contentWidth * 0.3)
                    };

                    // Рисуем заголовки
                    double x = marginLeft;
                    foreach (var col in techColumns)
                    {
                        gfx.DrawRectangle(XPens.Black, XBrushes.LightGray,
                                         new XRect(x, yPosition, col.Width, rowHeight));
                        gfx.DrawString(col.Header, boldFont, XBrushes.Black,
                                      new XRect(x, yPosition, col.Width, rowHeight),
                                      XStringFormats.Center);
                        x += col.Width;
                    }
                    yPosition += rowHeight;

                    // Данные техники
                    foreach (var item in model.RoomTechnics)
                    {
                        x = marginLeft;
                        gfx.DrawRectangle(XPens.Black, XBrushes.White,
                                         new XRect(x, yPosition, techColumns[0].Width, rowHeight));
                        gfx.DrawString(item.TechnicName, regularFont, XBrushes.Black,
                                      new XRect(x + 5, yPosition, techColumns[0].Width - 10, rowHeight),
                                      XStringFormats.CenterLeft);

                        x += techColumns[0].Width;

                        gfx.DrawRectangle(XPens.Black, XBrushes.White,
                                         new XRect(x, yPosition, techColumns[1].Width, rowHeight));
                        gfx.DrawString(item.Quantity.ToString(), regularFont, XBrushes.Black,
                                      new XRect(x, yPosition, techColumns[1].Width, rowHeight),
                                      XStringFormats.Center);
                        yPosition += rowHeight;
                    }
                    yPosition += lineSpacing * 2;
                }

                // Таблица истории
                if (model.Histories?.Any() == true)
                {
                    gfx.DrawString("История изменений:",
                                  sectionFont,
                                  XBrushes.Black,
                                  new XRect(marginLeft, yPosition, contentWidth, rowHeight),
                                  XStringFormats.CenterLeft);
                    yPosition += rowHeight;

                    var histColumns = new (string Header, double Width)[]
                    {
                ("Дата", contentWidth * 0.3),
                ("Комментарий", contentWidth * 0.7)
                    };

                    // Заголовки таблицы
                    double x = marginLeft;
                    foreach (var col in histColumns)
                    {
                        gfx.DrawRectangle(XPens.Black, XBrushes.LightGray,
                                         new XRect(x, yPosition, col.Width, rowHeight));
                        gfx.DrawString(col.Header, boldFont, XBrushes.Black,
                                      new XRect(x, yPosition, col.Width, rowHeight),
                                      XStringFormats.Center);
                        x += col.Width;
                    }
                    yPosition += rowHeight;

                    // Данные истории
                    foreach (var item in model.Histories)
                    {
                        x = marginLeft;

                        // Форматируем дату
                        string dateText = item.EndDate.HasValue
                            ? $"{item.StartDate:dd.MM.yyyy} - {item.EndDate:dd.MM.yyyy}"
                            : $"{item.StartDate:dd.MM.yyyy}";

                        // Столбец с датой
                        gfx.DrawRectangle(XPens.Black, XBrushes.White,
                                         new XRect(x, yPosition, histColumns[0].Width, rowHeight));
                        gfx.DrawString(dateText, regularFont, XBrushes.Black,
                                      new XRect(x + 5, yPosition, histColumns[0].Width - 10, rowHeight),
                                      XStringFormats.CenterLeft);

                        x += histColumns[0].Width;

                        // Столбец с комментарием
                        gfx.DrawRectangle(XPens.Black, XBrushes.White,
                                         new XRect(x, yPosition, histColumns[1].Width, rowHeight));
                        gfx.DrawString(item.Comment ?? string.Empty, regularFont, XBrushes.Black,
                                      new XRect(x + 5, yPosition, histColumns[1].Width - 10, rowHeight),
                                      XStringFormats.CenterLeft);

                        yPosition += rowHeight;
                    }
                }
            }

            // Сохраняем в MemoryStream
            using var stream = new MemoryStream();
            document.Save(stream, false);
            return stream.ToArray();
        }

        public async Task<byte[]> CreateAnalisis()
        {
            var rooms = await _roomStorage.GetFullList();

            // Создаем новый документ
            using var document = new PdfDocument();
            var page = document.AddPage();
            page.Size = PdfSharp.PageSize.A5;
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
