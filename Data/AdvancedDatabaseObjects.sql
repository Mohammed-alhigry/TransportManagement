-- =============================================================
-- Advanced Database Objects - Transport Management System
-- ORACLE APEX (PL/SQL) Version
-- =============================================================

-- =============================================================
-- SECTION 1: ADDITIONAL VIEWS
-- =============================================================

CREATE OR REPLACE VIEW vw_DriverDetails AS
SELECT 
    d.Id,
    d.FullName,
    d.NationalId,
    d.LicenseNumber,
    d.Phone,
    d.Status,
    d.TotalTrips,
    d.Rating,
    b.PlateNumber AS AssignedBusPlate,
    o.Name AS OfficeName
FROM Drivers d
LEFT JOIN Buses b ON d.AssignedBusId = b.Id
LEFT JOIN Offices o ON d.OfficeId = o.Id;

CREATE OR REPLACE VIEW vw_RouteSummary AS
SELECT 
    r.Id,
    r.Name AS RouteName,
    r.Code,
    r.StartStation,
    r.EndStation,
    r.Distance,
    r.BasePrice,
    r.IsActive,
    COUNT(t.Id)        AS TotalTrips,
    NVL(SUM(t.Revenue), 0) AS TotalRevenue,
    NVL(AVG(t.PassengerCount), 0) AS AvgPassengers
FROM Routes r
LEFT JOIN Trips t ON r.Id = t.RouteId AND t.Status = 2
GROUP BY r.Id, r.Name, r.Code, r.StartStation, r.EndStation,
         r.Distance, r.BasePrice, r.IsActive;

CREATE OR REPLACE VIEW vw_TicketDetails AS
SELECT 
    tk.Id,
    tk.TicketNumber,
    tk.PassengerName,
    tk.Price,
    tk.IssuedAt,
    tk.ValidUntil,
    tk.IsUsed,
    tk.Type,
    r.Name  AS RouteName,
    r.Code  AS RouteCode
FROM Tickets tk
INNER JOIN Routes r ON tk.RouteId = r.Id;

CREATE OR REPLACE VIEW vw_TodayTrips AS
SELECT 
    t.Id,
    r.Name  AS RouteName,
    b.PlateNumber AS BusPlate,
    d.FullName    AS DriverName,
    t.DepartureTime,
    t.ArrivalTime,
    t.Status,
    t.PassengerCount,
    t.Revenue
FROM Trips t
INNER JOIN Routes r  ON t.RouteId  = r.Id
INNER JOIN Buses b   ON t.BusId    = b.Id
INNER JOIN Drivers d ON t.DriverId = d.Id
WHERE TRUNC(t.DepartureTime) = TRUNC(SYSDATE);

CREATE OR REPLACE VIEW vw_MonthlyRevenueByRoute AS
SELECT 
    r.Name AS RouteName,
    EXTRACT(MONTH FROM CAST(t.DepartureTime AS TIMESTAMP)) AS TripMonth,
    EXTRACT(YEAR FROM CAST(t.DepartureTime AS TIMESTAMP))  AS TripYear,
    COUNT(t.Id)            AS TripCount,
    NVL(SUM(t.Revenue), 0) AS MonthlyRevenue
FROM Trips t
INNER JOIN Routes r ON t.RouteId = r.Id
WHERE t.Status = 2
GROUP BY r.Name, EXTRACT(MONTH FROM CAST(t.DepartureTime AS TIMESTAMP)), EXTRACT(YEAR FROM CAST(t.DepartureTime AS TIMESTAMP));

-- =============================================================
-- SECTION 2: FUNCTIONS
-- =============================================================

CREATE OR REPLACE FUNCTION fn_GetTicketCountByRoute (p_RouteId IN NUMBER)
RETURN NUMBER
IS
    v_Count NUMBER;
BEGIN
    SELECT COUNT(Id) INTO v_Count
    FROM Tickets
    WHERE RouteId = p_RouteId AND IsUsed = 1;
    RETURN NVL(v_Count, 0);
END;
/

CREATE OR REPLACE FUNCTION fn_GetDriverRatingLabel (p_Rating IN NUMBER)
RETURN NVARCHAR2
IS
    v_Label NVARCHAR2(20);
BEGIN
    IF p_Rating >= 4.5 THEN      v_Label := N'ممتاز';
    ELSIF p_Rating >= 3.5 THEN   v_Label := N'جيد جداً';
    ELSIF p_Rating >= 2.5 THEN   v_Label := N'جيد';
    ELSE                         v_Label := N'يحتاج تحسين';
    END IF;
    RETURN v_Label;
END;
/

CREATE OR REPLACE FUNCTION fn_IsBusAvailable (p_BusId IN NUMBER)
RETURN NUMBER
IS
    v_InTrip NUMBER;
BEGIN
    SELECT COUNT(Id) INTO v_InTrip
    FROM Trips
    WHERE BusId = p_BusId AND Status = 1; -- 1 = InProgress
    IF v_InTrip > 0 THEN RETURN 0; END IF;
    RETURN 1;
END;
/

CREATE OR REPLACE FUNCTION fn_GetDriverRevenue (p_DriverId IN NUMBER)
RETURN NUMBER
IS
    v_Total NUMBER;
BEGIN
    SELECT NVL(SUM(Revenue), 0) INTO v_Total
    FROM Trips
    WHERE DriverId = p_DriverId AND Status = 2;
    RETURN v_Total;
END;
/

CREATE OR REPLACE FUNCTION fn_GetBusUtilization (p_BusId IN NUMBER)
RETURN NUMBER
IS
    v_TotalTrips NUMBER;
    v_CompletedTrips NUMBER;
BEGIN
    SELECT COUNT(Id) INTO v_TotalTrips FROM Trips WHERE BusId = p_BusId;
    SELECT COUNT(Id) INTO v_CompletedTrips FROM Trips WHERE BusId = p_BusId AND Status = 2;
    IF NVL(v_TotalTrips, 0) = 0 THEN RETURN 0; END IF;
    RETURN (v_CompletedTrips / v_TotalTrips) * 100;
END;
/

-- =============================================================
-- SECTION 3: TRIGGERS
-- =============================================================

CREATE OR REPLACE TRIGGER trg_PreventOfficeDelete
BEFORE DELETE ON Offices
FOR EACH ROW
DECLARE
    v_BusCount NUMBER;
    v_DriverCount NUMBER;
BEGIN
    SELECT COUNT(*) INTO v_BusCount FROM Buses WHERE OfficeId = :OLD.Id;
    IF v_BusCount > 0 THEN
        RAISE_APPLICATION_ERROR(-20001, 'لا يمكن حذف المكتب لأنه يحتوي على حافلات مرتبطة.');
    END IF;

    SELECT COUNT(*) INTO v_DriverCount FROM Drivers WHERE OfficeId = :OLD.Id;
    IF v_DriverCount > 0 THEN
        RAISE_APPLICATION_ERROR(-20002, 'لا يمكن حذف المكتب لأنه يحتوي على سائقين مرتبطين.');
    END IF;
END;
/

CREATE OR REPLACE TRIGGER trg_NotifyTripCompleted
AFTER UPDATE ON Trips
FOR EACH ROW
BEGIN
    IF :NEW.Status = 2 AND :OLD.Status <> 2 THEN
        INSERT INTO Notifications (Title, Message, Type)
        VALUES (N'رحلة مكتملة', N'تمت الرحلة رقم ' || :NEW.Id || N' بإيراد: ' || :NEW.Revenue || N' ريال', 'success');
    END IF;
END;
/

CREATE OR REPLACE TRIGGER trg_ValidateTicketRoute
BEFORE INSERT ON Tickets
FOR EACH ROW
DECLARE
    v_IsActive NUMBER;
BEGIN
    SELECT IsActive INTO v_IsActive FROM Routes WHERE Id = :NEW.RouteId;
    IF v_IsActive = 0 THEN
        RAISE_APPLICATION_ERROR(-20003, 'لا يمكن إصدار تذكرة لمسار غير نشط.');
    END IF;
END;
/

CREATE OR REPLACE TRIGGER trg_BusMaintenanceAlert
AFTER UPDATE ON Buses
FOR EACH ROW
BEGIN
    IF :NEW.Status = 1 AND :OLD.Status <> 1 THEN -- 1 = Maintenance
        INSERT INTO Notifications (Title, Message, Type)
        VALUES (N'تنبيه صيانة', N'الحافلة ذات اللوحة ' || :NEW.PlateNumber || N' دخلت قسم الصيانة.', 'warning');
    END IF;
END;
/

CREATE OR REPLACE TRIGGER trg_UpdateBusDriverTrips
AFTER UPDATE ON Trips
FOR EACH ROW
BEGIN
    IF :NEW.Status = 2 AND :OLD.Status <> 2 THEN
        UPDATE Buses
        SET TotalTrips = NVL(TotalTrips, 0) + 1,
            TotalRevenue = NVL(TotalRevenue, 0) + :NEW.Revenue
        WHERE Id = :NEW.BusId;

        UPDATE Drivers
        SET TotalTrips = NVL(TotalTrips, 0) + 1
        WHERE Id = :NEW.DriverId;
        
        UPDATE Routes
        SET TotalTrips = NVL(TotalTrips, 0) + 1,
            TotalRevenue = NVL(TotalRevenue, 0) + :NEW.Revenue
        WHERE Id = :NEW.RouteId;
    END IF;
END;
/

-- =============================================================
-- SECTION 4: STORED PROCEDURES
-- =============================================================

CREATE OR REPLACE PROCEDURE sp_AddBus (
    p_PlateNumber IN NVARCHAR2,
    p_Model       IN NVARCHAR2,
    p_Brand       IN NVARCHAR2,
    p_Year        IN NUMBER,
    p_Capacity    IN NUMBER,
    p_OfficeId    IN NUMBER,
    p_Notes       IN CLOB,
    p_NewBusId    OUT NUMBER
)
IS
    v_Exists NUMBER;
BEGIN
    SELECT COUNT(*) INTO v_Exists FROM Buses WHERE PlateNumber = p_PlateNumber;
    IF v_Exists > 0 THEN
        RAISE_APPLICATION_ERROR(-20004, 'رقم اللوحة موجود مسبقاً.');
    END IF;

    INSERT INTO Buses (PlateNumber, Model, Brand, Year, Capacity, OfficeId, Notes, Status)
    VALUES (p_PlateNumber, p_Model, p_Brand, p_Year, p_Capacity, p_OfficeId, p_Notes, 0)
    RETURNING Id INTO p_NewBusId;
END;
/

CREATE OR REPLACE PROCEDURE sp_AddDriver (
    p_FullName      IN NVARCHAR2,
    p_NationalId    IN NVARCHAR2,
    p_LicenseNumber IN NVARCHAR2,
    p_Phone         IN NVARCHAR2,
    p_BirthDate     IN DATE,
    p_OfficeId      IN NUMBER,
    p_Notes         IN CLOB,
    p_NewDriverId   OUT NUMBER
)
IS
    v_Exists NUMBER;
BEGIN
    SELECT COUNT(*) INTO v_Exists FROM Drivers WHERE NationalId = p_NationalId;
    IF v_Exists > 0 THEN
        RAISE_APPLICATION_ERROR(-20005, 'رقم الهوية الوطنية مسجل مسبقاً.');
    END IF;

    INSERT INTO Drivers (FullName, NationalId, LicenseNumber, Phone, BirthDate, OfficeId, Notes, Status)
    VALUES (p_FullName, p_NationalId, p_LicenseNumber, p_Phone, p_BirthDate, p_OfficeId, p_Notes, 0)
    RETURNING Id INTO p_NewDriverId;
END;
/

CREATE OR REPLACE PROCEDURE sp_AssignDriverToBus (
    p_DriverId IN NUMBER,
    p_BusId    IN NUMBER
)
IS
BEGIN
    -- Unlink old assignments
    UPDATE Buses   SET AssignedDriverId = NULL WHERE AssignedDriverId = p_DriverId;
    UPDATE Drivers SET AssignedBusId    = NULL WHERE AssignedBusId    = p_BusId;

    -- Create new assignment
    UPDATE Buses   SET AssignedDriverId = p_DriverId WHERE Id = p_BusId;
    UPDATE Drivers SET AssignedBusId    = p_BusId    WHERE Id = p_DriverId;
END;
/

CREATE OR REPLACE PROCEDURE sp_CompleteTrip (
    p_TripId         IN NUMBER,
    p_ArrivalTime    IN TIMESTAMP,
    p_PassengerCount IN NUMBER,
    p_Revenue        IN NUMBER
)
IS
BEGIN
    UPDATE Trips
    SET Status         = 2,
        ArrivalTime    = p_ArrivalTime,
        PassengerCount = p_PassengerCount,
        Revenue        = p_Revenue
    WHERE Id = p_TripId;
END;
/

CREATE OR REPLACE PROCEDURE sp_GetFullDashboard (
    p_TotalBuses OUT NUMBER,
    p_ActiveBuses OUT NUMBER,
    p_TotalDrivers OUT NUMBER,
    p_ActiveDrivers OUT NUMBER,
    p_ActiveRoutes OUT NUMBER,
    p_TripsToday OUT NUMBER,
    p_RevenueToday OUT NUMBER,
    p_TripsThisMonth OUT NUMBER,
    p_RevenueThisMonth OUT NUMBER,
    p_TotalTickets OUT NUMBER,
    p_UsedTickets OUT NUMBER
)
IS
BEGIN
    SELECT COUNT(*) INTO p_TotalBuses FROM Buses;
    SELECT COUNT(*) INTO p_ActiveBuses FROM Buses WHERE Status = 0;
    
    SELECT COUNT(*) INTO p_TotalDrivers FROM Drivers;
    SELECT COUNT(*) INTO p_ActiveDrivers FROM Drivers WHERE Status = 0;
    
    SELECT COUNT(*) INTO p_ActiveRoutes FROM Routes WHERE IsActive = 1;
    
    SELECT COUNT(*), NVL(SUM(Revenue),0) 
    INTO p_TripsToday, p_RevenueToday 
    FROM Trips WHERE TRUNC(DepartureTime) = TRUNC(SYSDATE) AND Status = 2;
    
    SELECT COUNT(*), NVL(SUM(Revenue),0) 
    INTO p_TripsThisMonth, p_RevenueThisMonth 
    FROM Trips 
    WHERE EXTRACT(MONTH FROM CAST(DepartureTime AS TIMESTAMP)) = EXTRACT(MONTH FROM SYSDATE)
      AND EXTRACT(YEAR FROM CAST(DepartureTime AS TIMESTAMP)) = EXTRACT(YEAR FROM SYSDATE) 
      AND Status = 2;
      
    SELECT COUNT(*) INTO p_TotalTickets FROM Tickets;
    SELECT COUNT(*) INTO p_UsedTickets FROM Tickets WHERE IsUsed = 1;
END;
/

CREATE OR REPLACE PROCEDURE sp_SearchBuses (
    p_Keyword  IN NVARCHAR2,
    p_Status   IN NUMBER,
    p_OfficeId IN NUMBER,
    p_Cursor   OUT SYS_REFCURSOR
)
IS
BEGIN
    OPEN p_Cursor FOR
    SELECT 
        b.Id, b.PlateNumber, b.Brand, b.Model, b.Year,
        b.Capacity, b.Status, b.TotalTrips, b.TotalRevenue,
        o.Name AS OfficeName,
        d.FullName AS DriverName
    FROM Buses b
    LEFT JOIN Offices o  ON b.OfficeId         = o.Id
    LEFT JOIN Drivers d  ON b.AssignedDriverId  = d.Id
    WHERE 
        (p_Keyword IS NULL OR b.PlateNumber LIKE '%' || p_Keyword || '%'
                           OR b.Brand       LIKE '%' || p_Keyword || '%'
                           OR b.Model       LIKE '%' || p_Keyword || '%')
    AND (p_Status IS NULL OR b.Status = p_Status)
    AND (p_OfficeId IS NULL OR b.OfficeId = p_OfficeId);
END;
/

CREATE OR REPLACE PROCEDURE sp_SearchDrivers (
    p_Keyword  IN NVARCHAR2,
    p_Status   IN NUMBER,
    p_OfficeId IN NUMBER,
    p_Cursor   OUT SYS_REFCURSOR
)
IS
BEGIN
    OPEN p_Cursor FOR
    SELECT 
        d.Id, d.FullName, d.NationalId, d.LicenseNumber,
        d.Phone, d.Status, d.TotalTrips, d.Rating,
        o.Name AS OfficeName,
        b.PlateNumber AS AssignedBus
    FROM Drivers d
    LEFT JOIN Offices o ON d.OfficeId      = o.Id
    LEFT JOIN Buses   b ON d.AssignedBusId = b.Id
    WHERE 
        (p_Keyword IS NULL OR d.FullName      LIKE '%' || p_Keyword || '%'
                           OR d.NationalId    LIKE '%' || p_Keyword || '%'
                           OR d.LicenseNumber LIKE '%' || p_Keyword || '%')
    AND (p_Status   IS NULL OR d.Status   = p_Status)
    AND (p_OfficeId IS NULL OR d.OfficeId = p_OfficeId);
END;
/

CREATE OR REPLACE PROCEDURE sp_IssueTicket (
    p_PassengerName IN NVARCHAR2,
    p_RouteId       IN NUMBER,
    p_Type          IN NUMBER,
    p_Price         IN NUMBER,
    p_NewTicketId   OUT NUMBER,
    p_TicketNumber  OUT NVARCHAR2
)
IS
    v_ValidUntil TIMESTAMP;
BEGIN
    p_TicketNumber := 'TKT-' || TO_CHAR(SYSDATE, 'YYYYMMDD') || '-' || TRUNC(DBMS_RANDOM.VALUE(1000, 9999));

    IF p_Type = 0 THEN v_ValidUntil := SYSDATE + 1;
    ELSIF p_Type = 1 THEN v_ValidUntil := ADD_MONTHS(SYSDATE, 1);
    ELSIF p_Type = 2 THEN v_ValidUntil := SYSDATE + 7;
    ELSIF p_Type = 3 THEN v_ValidUntil := ADD_MONTHS(SYSDATE, 6);
    ELSIF p_Type = 4 THEN v_ValidUntil := ADD_MONTHS(SYSDATE, 3);
    ELSE v_ValidUntil := SYSDATE + 1;
    END IF;

    INSERT INTO Tickets (TicketNumber, Type, RouteId, Price, ValidUntil, PassengerName)
    VALUES (p_TicketNumber, p_Type, p_RouteId, p_Price, v_ValidUntil, p_PassengerName)
    RETURNING Id INTO p_NewTicketId;
END;
/

CREATE OR REPLACE PROCEDURE sp_GetUnreadNotifications (
    p_Cursor OUT SYS_REFCURSOR
)
IS
BEGIN
    OPEN p_Cursor FOR
    SELECT Id, Title, Message, Type, CreatedAt
    FROM Notifications
    WHERE IsRead = 0
    ORDER BY CreatedAt DESC;
END;
/

CREATE OR REPLACE PROCEDURE sp_MarkNotificationsRead (
    p_UpdatedCount OUT NUMBER
)
IS
BEGIN
    UPDATE Notifications SET IsRead = 1 WHERE IsRead = 0;
    p_UpdatedCount := SQL%ROWCOUNT;
END;
/
