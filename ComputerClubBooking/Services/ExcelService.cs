using ClosedXML.Excel;
using ComputerClubBooking.Models;

namespace ComputerClubBooking.Services;

public interface IExcelService
{
    byte[] ExportBookings(IEnumerable<Booking> bookings);
    byte[] ExportClubs(IEnumerable<Club> clubs);
    List<Club> ImportClubs(Stream stream);
}

public class ExcelService : IExcelService
{
    public byte[] ExportBookings(IEnumerable<Booking> bookings)
    {
        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("Бронирования");

        // Заголовки
        var headers = new[] { "ID", "Пользователь", "Клуб", "Компьютер", "Тариф",
                               "Начало", "Окончание", "Стоимость (руб.)", "Статус", "Примечания" };
        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(1, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromArgb(0x1a, 0x73, 0xe8);
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }

        // Данные
        int row = 2;
        foreach (var b in bookings)
        {
            ws.Cell(row, 1).Value = b.Id;
            ws.Cell(row, 2).Value = b.User?.FullName ?? b.UserId;
            ws.Cell(row, 3).Value = b.Computer?.Club?.Name ?? "—";
            ws.Cell(row, 4).Value = $"{b.Computer?.Name} (№{b.Computer?.Number})";
            ws.Cell(row, 5).Value = b.Tariff?.Name ?? "—";
            ws.Cell(row, 6).Value = b.StartTime.ToString("dd.MM.yyyy HH:mm");
            ws.Cell(row, 7).Value = b.EndTime.ToString("dd.MM.yyyy HH:mm");
            ws.Cell(row, 8).Value = (double)b.TotalCost;
            ws.Cell(row, 9).Value = GetStatusName(b.Status);
            ws.Cell(row, 10).Value = b.Notes ?? "";

            if (row % 2 == 0)
                ws.Row(row).Style.Fill.BackgroundColor = XLColor.FromArgb(0xf8, 0xf9, 0xfa);

            row++;
        }

        ws.Columns().AdjustToContents();
        ws.SheetView.FreezeRows(1);

        // Итоговая строка
        if (row > 2)
        {
            ws.Cell(row, 7).Value = "Итого:";
            ws.Cell(row, 7).Style.Font.Bold = true;
            ws.Cell(row, 8).FormulaA1 = $"=SUM(H2:H{row - 1})";
            ws.Cell(row, 8).Style.Font.Bold = true;
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public byte[] ExportClubs(IEnumerable<Club> clubs)
    {
        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("Клубы");

        var headers = new[] { "ID", "Название", "Город", "Адрес", "Телефон",
                               "Email", "Открытие", "Закрытие", "Активен" };
        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(1, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromArgb(0x1a, 0x73, 0xe8);
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }

        int row = 2;
        foreach (var c in clubs)
        {
            ws.Cell(row, 1).Value = c.Id;
            ws.Cell(row, 2).Value = c.Name;
            ws.Cell(row, 3).Value = c.City;
            ws.Cell(row, 4).Value = c.Address;
            ws.Cell(row, 5).Value = c.PhoneNumber ?? "";
            ws.Cell(row, 6).Value = c.Email ?? "";
            ws.Cell(row, 7).Value = c.OpenTime.ToString("HH:mm");
            ws.Cell(row, 8).Value = c.CloseTime.ToString("HH:mm");
            ws.Cell(row, 9).Value = c.IsActive ? "Да" : "Нет";

            if (row % 2 == 0)
                ws.Row(row).Style.Fill.BackgroundColor = XLColor.FromArgb(0xf8, 0xf9, 0xfa);
            row++;
        }

        ws.Columns().AdjustToContents();
        ws.SheetView.FreezeRows(1);

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public List<Club> ImportClubs(Stream stream)
    {
        var clubs = new List<Club>();
        using var workbook = new XLWorkbook(stream);
        var ws = workbook.Worksheet(1);
        var rows = ws.RangeUsed()?.RowsUsed().Skip(1); // пропускаем заголовок

        if (rows == null) return clubs;

        foreach (var row in rows)
        {
            var name = row.Cell(2).GetString().Trim();
            var city = row.Cell(3).GetString().Trim();
            var address = row.Cell(4).GetString().Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(city) || string.IsNullOrEmpty(address))
                continue;

            var club = new Club
            {
                Name = name,
                City = city,
                Address = address,
                PhoneNumber = row.Cell(5).GetString().Trim().NullIfEmpty(),
                Email = row.Cell(6).GetString().Trim().NullIfEmpty(),
                IsActive = true
            };

            if (TimeOnly.TryParse(row.Cell(7).GetString(), out var open))
                club.OpenTime = open;
            if (TimeOnly.TryParse(row.Cell(8).GetString(), out var close))
                club.CloseTime = close;

            clubs.Add(club);
        }

        return clubs;
    }

    private static string GetStatusName(BookingStatus status) => status switch
    {
        BookingStatus.Pending => "Ожидание",
        BookingStatus.Active => "Активно",
        BookingStatus.Completed => "Завершено",
        BookingStatus.Cancelled => "Отменено",
        _ => "Неизвестно"
    };
}

file static class StringExtensions
{
    public static string? NullIfEmpty(this string? s) =>
        string.IsNullOrWhiteSpace(s) ? null : s;
}
