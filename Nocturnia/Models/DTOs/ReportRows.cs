namespace Nocturnia.Models.DTOs;

/// <summary>Günlük tahsilat satırı (yalnızca başarılı ödemeler).</summary>
public sealed record DailyCollectionRow(DateOnly Day, int PaymentCount, decimal CashTotal, decimal CardTotal, decimal Total);

/// <summary>Günlük doluluk satırı.</summary>
public sealed record OccupancyRow(DateOnly Day, int OccupiedRooms, int SellableRooms, decimal Rate);

/// <summary>Hizmet kullanım satırı.</summary>
public sealed record ServiceUsageRow(string ServiceName, int TimesUsed, int TotalQuantity, decimal TotalAmount);

/// <summary>Rezervasyon durum özeti.</summary>
public sealed record ReservationStatusRow(string Status, int Count, decimal TotalAmount);

/// <summary>Misafir konaklama özeti.</summary>
public sealed record GuestStayRow(string GuestName, string? Email, int StayCount, int TotalNights, decimal TotalCharges);
