SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF COL_LENGTH(N'dbo.CheckIns', N'CheckOutTime') IS NULL
BEGIN
    ALTER TABLE dbo.CheckIns ADD CheckOutTime datetime2 NULL;

    EXEC(N'
        UPDATE c
        SET CheckOutTime = CASE
            WHEN b.UpdatedAt >= c.CheckInTime AND b.UpdatedAt <= DATEADD(HOUR, 7, SYSUTCDATETIME()) THEN b.UpdatedAt
            WHEN b.EndTime >= c.CheckInTime AND b.EndTime <= DATEADD(HOUR, 7, SYSUTCDATETIME()) THEN b.EndTime
            ELSE c.CheckInTime
        END
        FROM dbo.CheckIns AS c
        INNER JOIN dbo.Bookings AS b ON b.BookingId = c.BookingId
        WHERE b.Status = N''COMPLETED'';
    ');
END;

-- Older completed bookings can have been updated after the gym closed.
-- Keep the booking's audit timestamp and cap only the attendance checkout time.
EXEC(N'
    UPDATE c
    SET CheckOutTime = closeOfDay.ClosingTime
    FROM dbo.CheckIns AS c
    CROSS APPLY (VALUES (DATEADD(HOUR, 22, CONVERT(datetime2, CONVERT(date, c.CheckInTime)))))
        AS closeOfDay (ClosingTime)
    WHERE c.CheckInTime <= closeOfDay.ClosingTime
      AND c.CheckOutTime > closeOfDay.ClosingTime;
');

COMMIT TRANSACTION;
