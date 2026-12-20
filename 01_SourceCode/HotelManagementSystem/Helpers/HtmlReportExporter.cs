using System.Text;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Helpers
{
    /// <summary>
    /// Dream Kingdom Resort Boutique Hotel raporlarını şık bir HTML özet sayfası olarak dışa aktarır.
    /// </summary>
    public static class HtmlReportExporter
    {
        public static string ExportSummaryHtml(
            string outputPath,
            DashboardSummary summary,
            List<RoomStatusReportItem> roomStatuses,
            List<RoomTypeRevenueReportItem> revenues,
            List<Reservation> reservations,
            Func<int, string> getCustomerName,
            Func<int, string> getRoomName,
            DateTime startDate,
            DateTime endDate)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html><html lang='tr'><head><meta charset='UTF-8'>");
            sb.AppendLine("<title>Dream Kingdom Resort Boutique Hotel - Yönetim Raporu</title>");
            sb.AppendLine("<style>");
            sb.AppendLine("body{font-family:'Segoe UI',sans-serif;background:#f4f6f4;color:#1f2a24;margin:0;padding:32px;}");
            sb.AppendLine(".wrap{max-width:1040px;margin:0 auto;background:#fff;border-radius:14px;padding:32px;box-shadow:0 8px 28px rgba(0,0,0,.08);}");
            sb.AppendLine(".hero{background:linear-gradient(135deg,#13322b,#1e4d40);color:#fff;padding:24px 28px;border-radius:10px;margin-bottom:24px;}");
            sb.AppendLine(".hero h1{margin:0;font-size:24px;color:#e6c57a;} .hero p{margin:6px 0 0;opacity:.9;font-size:13px;}");
            sb.AppendLine(".kpis{display:grid;grid-template-columns:repeat(4,1fr);gap:14px;margin-bottom:24px;}");
            sb.AppendLine(".kpi{background:#f8faf8;border:1px solid #dde5df;border-left:4px solid #c59b43;padding:14px;border-radius:8px;}");
            sb.AppendLine(".kpi .lbl{font-size:12px;color:#5a6b61;} .kpi .val{font-size:22px;font-weight:700;color:#13322b;margin-top:4px;}");
            sb.AppendLine("h2{color:#13322b;border-bottom:2px solid #e6c57a;padding-bottom:6px;margin-top:26px;font-size:17px;}");
            sb.AppendLine("table{width:100%;border-collapse:collapse;margin-top:10px;font-size:13px;}");
            sb.AppendLine("th{background:#13322b;color:#fff;text-align:left;padding:9px 10px;} td{padding:8px 10px;border-bottom:1px solid #e6ece8;}");
            sb.AppendLine("tr:nth-child(even){background:#fafcfa;} .foot{margin-top:28px;font-size:12px;color:#667;text-align:right;}");
            sb.AppendLine("</style></head><body><div class='wrap'>");
            sb.AppendLine("<div class='hero'><h1>Dream Kingdom Resort Boutique Hotel</h1>");
            sb.AppendLine($"<p>Muğla Doğa İçi Tepe Konumlu Butik Otel • Rapor Aralığı: {startDate:dd.MM.yyyy} - {endDate:dd.MM.yyyy} • Oluşturma: {DateTime.Now:dd.MM.yyyy HH:mm}</p></div>");

            sb.AppendLine("<div class='kpis'>");
            sb.AppendLine($"<div class='kpi'><div class='lbl'>Toplam Oda (Muğla İlçeleri)</div><div class='val'>{summary.TotalRooms}</div></div>");
            sb.AppendLine($"<div class='kpi'><div class='lbl'>Müsait / Dolu</div><div class='val'>{summary.AvailableRooms} / {summary.OccupiedRooms}</div></div>");
            sb.AppendLine($"<div class='kpi'><div class='lbl'>Aktif Rezervasyon</div><div class='val'>{summary.ActiveReservations}</div></div>");
            sb.AppendLine($"<div class='kpi'><div class='lbl'>Tahsil Edilen Gelir</div><div class='val'>{summary.TotalCollectedRevenue:N0} ₺</div></div>");
            sb.AppendLine("</div>");

            sb.AppendLine("<h2>1. Oda Türlerine Göre Dağılım ve Gelir Özeti</h2><table><thead><tr><th>Oda Türü</th><th>Tepe Katı</th><th>Oda Sayısı</th><th>Rezervasyon</th><th>Toplam Gelir</th></tr></thead><tbody>");
            foreach (var r in revenues)
                sb.AppendLine($"<tr><td>{r.RoomTypeName}</td><td>Kat {r.TierLevel}</td><td>{r.RoomCount}</td><td>{r.ReservationCount}</td><td>{r.TotalRevenue:N2} ₺</td></tr>");
            sb.AppendLine("</tbody></table>");

            sb.AppendLine("<h2>2. Oda Durum Dağılımı</h2><table><thead><tr><th>Durum</th><th>Oda Sayısı</th><th>Odalar</th></tr></thead><tbody>");
            foreach (var s in roomStatuses)
                sb.AppendLine($"<tr><td>{s.StatusName}</td><td>{s.RoomCount}</td><td>{s.RoomNames}</td></tr>");
            sb.AppendLine("</tbody></table>");

            sb.AppendLine($"<h2>3. Tarih Aralığındaki Rezervasyonlar ({reservations.Count} kayıt)</h2><table><thead><tr><th>#</th><th>Müşteri</th><th>Oda</th><th>Giriş</th><th>Çıkış</th><th>Tutar</th><th>Durum</th></tr></thead><tbody>");
            foreach (var res in reservations)
                sb.AppendLine($"<tr><td>#{res.Id}</td><td>{getCustomerName(res.CustomerId)}</td><td>{getRoomName(res.RoomId)}</td><td>{res.CheckInDate:dd.MM.yyyy}</td><td>{res.CheckOutDate:dd.MM.yyyy}</td><td>{res.TotalAmount:N2} ₺</td><td>{ValidationHelper.FormatReservationStatus(res.Status)}</td></tr>");
            sb.AppendLine("</tbody></table>");

            sb.AppendLine("<div class='foot'>Dream Kingdom Resort Boutique Hotel • BGY203/YBS223 OOP Final Projesi • Veysel Kaan Düman (25905009)</div>");
            sb.AppendLine("</div></body></html>");

            File.WriteAllText(outputPath, sb.ToString(), Encoding.UTF8);
            return outputPath;
        }
    }
}
