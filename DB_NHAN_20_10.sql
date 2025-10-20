USE QuanLySinhVien;
GO

-- === XÓA CÁC BẢNG NẾU ĐÃ TỒN TẠI ===
IF OBJECT_ID('HocPhiSinhVien', 'U') IS NOT NULL DROP TABLE HocPhiSinhVien;
IF OBJECT_ID('Major', 'U') IS NOT NULL DROP TABLE Major;
IF OBJECT_ID('Student', 'U') IS NOT NULL DROP TABLE Student;
IF OBJECT_ID('Faculty', 'U') IS NOT NULL DROP TABLE Faculty;
IF OBJECT_ID('HocKy', 'U') IS NOT NULL DROP TABLE HocKy;
IF OBJECT_ID('He', 'U') IS NOT NULL DROP TABLE He;
GO

-- === TẠO BẢNG ===
CREATE TABLE Faculty (FacultyID INT PRIMARY KEY, FacultyName NVARCHAR(255) NOT NULL);
CREATE TABLE Major (
    FacultyID INT NOT NULL,
    MajorID INT NOT NULL CHECK (MajorID >= 0),
    Name NVARCHAR(255) NOT NULL,
    PRIMARY KEY (FacultyID, MajorID),
    FOREIGN KEY (FacultyID) REFERENCES Faculty(FacultyID)
);
CREATE TABLE He (HeID INT PRIMARY KEY, HeName NVARCHAR(100) NOT NULL);
CREATE TABLE HocKy (HocKyID INT PRIMARY KEY, TenHocKy NVARCHAR(100) NOT NULL, NamHoc NVARCHAR(20) NOT NULL);
CREATE TABLE Student (
    StudentID NVARCHAR(10) PRIMARY KEY,
    FullName NVARCHAR(255) NOT NULL,
    AverageScore FLOAT NOT NULL,
    FacultyID INT NOT NULL,
    MajorID INT NOT NULL,
    Avatar NVARCHAR(255),
    HeID INT NULL,
    FOREIGN KEY (FacultyID) REFERENCES Faculty(FacultyID),
    FOREIGN KEY (HeID) REFERENCES He(HeID)
);
CREATE TABLE HocPhiSinhVien (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    StudentID NVARCHAR(10) NOT NULL,
    HoTen NVARCHAR(255) NOT NULL,
    Email NVARCHAR(100),
    SDT NVARCHAR(20),
    HocPhi DECIMAL(18,2) NOT NULL CHECK (HocPhi >= 0),
    TinhTrang NVARCHAR(50) NOT NULL CHECK (TinhTrang IN (N'Đã đóng', N'Chưa đóng')),
    FOREIGN KEY (StudentID) REFERENCES Student(StudentID)
);
GO

-- === DỮ LIỆU MẪU ===
INSERT INTO Faculty VALUES (1, N'Công nghệ thông tin'), (2, N'Ngoại ngữ');
INSERT INTO Major VALUES (1, 1, N'Công nghệ phần mềm'), (1, 2, N'An toàn thông tin'), (2, 3, N'Tiếng Anh Thương Mại');
INSERT INTO He VALUES (1, N'Chất lượng cao'), (2, N'Đại trà'), (3, N'Việt - Nhật'), (4, N'Việt - Hàn'), (5, N'Cử nhân quốc tế'), (6, N'Sau đại học');
INSERT INTO HocKy VALUES
(1, N'Học kỳ 1A', N'2024-2025'), (2, N'Học kỳ 1B', N'2024-2025'), (3, N'Học kỳ 2A', N'2024-2025'),
(4, N'Học kỳ 2B', N'2024-2025'), (5, N'Học kỳ Hè', N'2024-2025'), (6, N'Học kỳ 1A', N'2025-2026'), (7, N'Học kỳ 1B', N'2025-2026');
GO

-- === SINH VIÊN (12 ban đầu + 11 mới, bao gồm SV023) ===
DECLARE @NewStudents TABLE (
    StudentID NVARCHAR(10),
    FullName NVARCHAR(255),
    AverageScore FLOAT,
    FacultyID INT,
    MajorID INT,
    Avatar NVARCHAR(255),
    HeID INT
);

INSERT INTO @NewStudents VALUES
('SV001', N'Nguyễn Văn A', 8.0, 1, 1, '', 2),
('SV002', N'Trần Thị B', 7.5, 2, 3, '', 2),
('SV003', N'Lê Văn C', 6.8, 1, -1, '', 2),
('SV004', N'Phạm Thị D', 7.0, 1, -1, '', 2),
('SV005', N'Ngô Văn E', 7.5, 2, 3, '', 2),
('SV006', N'Huỳnh Thị F', 6.8, 1, 2, '', 2),
('SV007', N'Vũ Văn G', 7.1, 1, 1, '', 2),
('SV008', N'Lý Thị H', 8.2, 2, 3, '', 2),
('SV009', N'Phan Văn I', 7.9, 1, -1, '', 2),
('SV010', N'Trương Thị K', 8.0, 1, 2, '', 2),
('SV011', N'Đặng Văn L', 6.9, 2, 3, '', 2),
('SV012', N'Bùi Thị M', 8.5, 1, 1, '', 2),
('SV013', N'Đỗ Minh K', 7.3, 1, -1, '', 1),
('SV014', N'Võ Thị L', 8.1, 2, 3, '', 3),
('SV015', N'Lê Quang M', 6.9, 1, 2, '', 2),
('SV016', N'Nguyễn Thu N', 8.7, 1, 1, '', 5),
('SV017', N'Trần Anh O', 7.8, 2, -1, '', 4),
('SV018', N'Phạm Đức P', 8.4, 1, 2, '', 6),
('SV019', N'Hoàng Mai Q', 7.0, 2, 3, '', 1),
('SV020', N'Vương Tiến R', 8.9, 1, 1, '', 2),
('SV021', N'Bùi Lan S', 7.6, 1, -1, '', 5),
('SV022', N'Dương Huy T', 8.2, 2, 3, '', 3),
('SV023', N'Nguyen Vuong Vu', 8.9, 1, 1, '', 2); -- ✅ Đã nằm trong INSERT INTO @NewStudents

INSERT INTO Student 
SELECT StudentID, FullName, AverageScore, FacultyID, MajorID, Avatar, HeID 
FROM @NewStudents;
GO

-- === HỌC PHÍ CHO SINH VIÊN CŨ (SV004–SV012) ===
INSERT INTO HocPhiSinhVien (StudentID, HoTen, Email, SDT, HocPhi, TinhTrang)
VALUES
('SV004', N'Phạm Thị D', 'thid@gmail.com', '0905123456', 2700000, N'Chưa đóng'),
('SV005', N'Ngô Văn E', 'vane@gmail.com', '0912349999', 3100000, N'Đã đóng'),
('SV006', N'Huỳnh Thị F', 'thif@gmail.com', '0933445566', 2500000, N'Đã đóng'),
('SV007', N'Vũ Văn G', 'vang@gmail.com', '0944556677', 2200000, N'Chưa đóng'),
('SV008', N'Lý Thị H', 'thih@gmail.com', '0955667788', 2900000, N'Đã đóng'),
('SV009', N'Phan Văn I', 'vani@gmail.com', '0966778899', 2800000, N'Chưa đóng'),
('SV010', N'Trương Thị K', 'thik@gmail.com', '0977889900', 2600000, N'Đã đóng'),
('SV011', N'Đặng Văn L', 'vanl@gmail.com', '0988990011', 2400000, N'Chưa đóng'),
('SV012', N'Bùi Thị M', 'thim@gmail.com', '0999001122', 3200000, N'Đã đóng');
GO

-- === HỌC PHÍ CHO SINH VIÊN MỚI (SV013–SV022) ===
INSERT INTO HocPhiSinhVien (StudentID, HoTen, Email, SDT, HocPhi, TinhTrang)
SELECT 
    s.StudentID,
    s.FullName,
    LOWER(REPLACE(s.FullName, ' ', '')) + '@gmail.com',
    '09' + RIGHT('000000000' + CAST(ABS(CHECKSUM(NEWID())) % 100000000 AS VARCHAR), 8),
    CAST(2000000 + (ABS(CHECKSUM(NEWID())) % 1500000) AS DECIMAL(18,2)),
    CASE WHEN ABS(CHECKSUM(NEWID())) % 2 = 0 THEN N'Đã đóng' ELSE N'Chưa đóng' END
FROM Student s
WHERE s.StudentID BETWEEN 'SV013' AND 'SV022'
  AND NOT EXISTS (SELECT 1 FROM HocPhiSinhVien hp WHERE hp.StudentID = s.StudentID);
GO

-- === HỌC PHÍ CHO SV023 VỚI EMAIL ĐẶC BIỆT ===
INSERT INTO HocPhiSinhVien (StudentID, HoTen, Email, SDT, HocPhi, TinhTrang)
SELECT 
    'SV023',
    N'Nguyen Vuong Vu',
    'nhanquadepzai@gmail.com',  -- ✅ Email bạn yêu cầu
    '09' + RIGHT('000000000' + CAST(ABS(CHECKSUM(NEWID())) % 100000000 AS VARCHAR), 8),
    CAST(2000000 + (ABS(CHECKSUM(NEWID())) % 1500000) AS DECIMAL(18,2)),
    CASE WHEN ABS(CHECKSUM(NEWID())) % 2 = 0 THEN N'Đã đóng' ELSE N'Chưa đóng' END
WHERE NOT EXISTS (SELECT 1 FROM HocPhiSinhVien WHERE StudentID = 'SV023');
GO

-- === KIỂM TRA ===
SELECT * FROM HocPhiSinhVien WHERE StudentID = 'SV023';
GO