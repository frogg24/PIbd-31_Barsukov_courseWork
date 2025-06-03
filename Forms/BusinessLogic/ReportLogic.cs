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

namespace BusinessLogic
{
    public class ReportLogic: IReportLogic
    {
        private readonly IRoomStorage _roomStorage;
        private readonly IBuildingStorage _buildingStorage;

        public ReportLogic(IRoomStorage RoomStorage, IBuildingStorage buildingStorage)
        {
            _roomStorage = RoomStorage;
            _buildingStorage = buildingStorage;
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
            XFont titleFont = new XFont("Arial", 14);
            XFont regularFont = new XFont("Arial", 12);
            XFont boldFont = new XFont("Arial", 12, XFontStyleEx.Bold);

            // Создаем графический контекст
            using var gfx = XGraphics.FromPdfPage(page);
            var tf = new XTextFormatter(gfx);

            double marginLeft = 20;
            double marginTop = 50;
            double lineSpacing = 20;
            double yPosition = marginTop;
            double contentWidth = page.Width - marginLeft;

            tf.Alignment = XParagraphAlignment.Right;
            tf.DrawString(
                $"УТВЕРЖДАЮ\nИ. о. ректора УлГТУ\n_____________________\n«___» ____________ 20__г.",
                regularFont, XBrushes.Black, new XRect(marginLeft, yPosition, contentWidth - 10, page.Height));

            yPosition += lineSpacing * 3;

            if (model.Type == 1)
            {
                tf.Alignment = XParagraphAlignment.Center;
                tf.DrawString(
                    $"АКТ\nприемки в эксплуатацию аудитории №{model.RoomNumber}, уч. корпуса {model.BuildingNumber}",
                    titleFont, XBrushes.Black, new XRect(marginLeft, yPosition, contentWidth, page.Height));

                yPosition += lineSpacing * 2;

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
    }
}
