namespace Nocturnia.Models.Enums;

/// <summary>Kullanıcı rolleri. Veritabanındaki roles.name değerleriyle birebir aynıdır.</summary>
public enum UserRole { Guest, Receptionist, Housekeeping, Manager, Admin }

/// <summary>Odanın bugünkü fiziksel durumu. "Reserved" bilinçli olarak yoktur.</summary>
public enum RoomStatus { Available, Occupied, Cleaning, Maintenance }

public enum ReservationStatus { Pending, Confirmed, CheckedIn, CheckedOut, Cancelled, Rejected, NoShow }

public enum FolioStatus { Open, Closed }

public enum ChargeType { Accommodation, Service }

public enum PaymentMethod { Cash, SimulatedCard }

public enum PaymentStatus { Successful, Failed }

public enum HousekeepingStatus { Dirty, Cleaning, Clean, Inspected }

public enum ApprovalMode { Automatic, StaffApproval }

/// <summary>Misafir hizmet talebinin durumu.</summary>
public enum ServiceOrderStatus { Requested, Delivered, Cancelled }
