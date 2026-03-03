CREATE DATABASE BookStore;

USE BookStore;

-- Banner --
CREATE TABLE Banner (
    BannerID INT PRIMARY KEY IDENTITY(1,1),
    Title NVARCHAR(200),
    ImageUrl NVARCHAR(500),
    LinkUrl NVARCHAR(500),
    IsActive BIT DEFAULT 1
);

-- PromotionalContent --
CREATE TABLE PromotionalContent (
    ContentID INT PRIMARY KEY IDENTITY(1,1),
    Title NVARCHAR(200),
    Description NVARCHAR(MAX),
    ImageUrl NVARCHAR(500),
    StartDate DATETIME NULL,
    EndDate DATETIME NULL,
    IsActive BIT DEFAULT 1,
	LinkUrl NVARCHAR(500)
);


-- Book Category--
CREATE TABLE BookCategory (
    CategoryID NVARCHAR(10) PRIMARY KEY,
    CategoryName NVARCHAR(100)
);

INSERT INTO BookCategory VALUES
('TN', N'Children'),
('KD', N'Horror'),
('TL', N'Psychology'),
('TC', N'Romance'),
('BA', N'Mystery'),
('GT', N'Fantasy'),
('LS', N'History');


-- Book --
CREATE TABLE Book (
    ISBN NVARCHAR(20) PRIMARY KEY,
    BookTitle NVARCHAR(255),
    BookDescription NVARCHAR(MAX),
    AuthorName NVARCHAR(100),
    PublisherName NVARCHAR(100),
    Year INT CHECK (Year >= 1500),
    Quantity INT CHECK (Quantity >= 0),
    BookPrice DECIMAL(10,2) CHECK (BookPrice >= 0),
    BookRate DECIMAL(3,1) CHECK (10 >= BookRate and BookRate >= 0),
    BookStatus NVARCHAR(50)  CHECK ([BookStatus] IN ('Available', 'Unavailable')),
    CategoryID NVARCHAR(10),
	CoverImage NVARCHAR(500) DEFAULT 'No Image.jpg',
    FOREIGN KEY (CategoryID) REFERENCES BookCategory(CategoryID)
);

INSERT INTO Book (ISBN, BookTitle, BookDescription, AuthorName, PublisherName, Year, Quantity, BookPrice, BookRate, BookStatus, CategoryID, CoverImage) VALUES
-- Thiếu nhi
('978-604-2-03054-0', N'Dế Mèn Phiêu Lưu Ký', N'Tác phẩm "Dế Mèn Phiêu Lưu Ký" thuộc thể loại Thieu nhi, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Tô Hoài khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích thieu nhi.', N'Tô Hoài', N'NXB Kim Đồng', 1941, 10, 45000, 10, 'Available', 'TN', N'Thieu nhi - de men phieub luu ky.jpg'),
('978-604-1-00475-7', N'Cho Tôi Xin Một Vé Đi Tuổi Thơ', N'Tác phẩm "Cho Tôi Xin Một Vé Đi Tuổi Thơ" thuộc thể loại Thieu nhi, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Nguyễn Nhật Ánh khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích thieu nhi.', N'Nguyễn Nhật Ánh', N'NXB Trẻ', 2008, 8, 80000, 10, 'Available', 'TN', N'Cho_tôi_xin_một_vé_đi_tuổi_thơ.jpg'),
('978-604-314-983-8', N'Hoàng Tử Bé', N'Tác phẩm "Hoàng Tử Bé" thuộc thể loại Thieu nhi, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Antoine de Saint-Exupéry khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích thieu nhi.', N'Antoine de Saint-Exupéry', N'NXB Hội Nhà Văn', 1943, 7, 98000, 10, 'Available', 'TN', N'Thieu nhi- Hoang tu be.jpg'),
('978-604-1-19878-4', N'Harry Potter và Hòn Đá Phù Thủy', N'Tác phẩm "Harry Potter và Hòn Đá Phù Thủy" thuộc thể loại Thieu nhi, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả J.K. Rowling khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích thieu nhi.', N'J.K. Rowling', N'NXB Trẻ', 1997, 6, 150000, 10, 'Available', 'TN', N'Thieu nhi- Harry potter va hon da phu thuy.jpg'),
('978-604-477-578-4', N'Alice ở Xứ Sở Diệu Kỳ', N'Tác phẩm "Alice ở Xứ Sở Diệu Kỳ" thuộc thể loại Thieu nhi, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Lewis Carroll khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích thieu nhi.', N'Lewis Carroll', N'NXB Văn Học', 1865, 5, 100000, 10, 'Available', 'TN', N'Thieu nhi- alice o xu so than tien.jpg'),

-- Kinh dị
('978-144-470-786-1', N'IT', N'Tác phẩm "IT" thuộc thể loại Kinh di, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Stephen King khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích kinh di.', N'Stephen King', N'NXB Hội Nhà Văn', 1986, 10, 317000, 10, 'Available', 'KD', N'Kinh di-IT.jpg'),
('978-184-749-487-0', N'Dracula', N'Tác phẩm "Dracula" thuộc thể loại Kinh di, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Bram Stoker khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích kinh di.', N'Bram Stoker', N'NXB Văn Học', 1897, 8, 235000, 10, 'Available', 'KD', N'Kinh di-Dracula.jpg'),
('10-0140287434', N'Ngôi Nhà Ma Ám', N'Tác phẩm "Ngôi Nhà Ma Ám" thuộc thể loại Kinh di, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Shirley Jackson khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích kinh di.', N'Shirley Jackson', N'NXB Trẻ', 1959, 7, 300000, 10, 'Available', 'KD', N'Kinhdi-ngoinhamaam.jpg'),
('978-604-1-18976-8', N'Ký Sinh Thú', N'Tác phẩm "Ký Sinh Thú" thuộc thể loại Kinh di, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Hitoshi Iwaaki khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích kinh di.', N'Hitoshi Iwaaki', N'NXB Kim Đồng', 1988, 6, 45000, 10, 'Available', 'KD', N'Kinh di-Ký Sinh Thú.jpg'),
('10-1250060540', N'Căn Hộ Ma', N'Tác phẩm "Căn Hộ Ma" thuộc thể loại Kinh di, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Mariko Koike khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích kinh di.', N'Mariko Koike', N'NXB Văn Học', 1991, 5, 250000, 10, 'Available', 'KD', N'Kinh di-Căn Hộ Ma.jpg'),

-- Tâm lý
('978-604-3351-66-8', N'Đắc Nhân Tâm', N'Tác phẩm "Đắc Nhân Tâm" thuộc thể loại Tam ly, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Dale Carnegie khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích tam ly.', N'Dale Carnegie', N'NXB Tổng hợp TP.HCM', 1936, 10, 109000, 10, 'Available', 'TL', N'Tam ly-Đắc Nhân Tâm.jpg'),
('8935086850893', N'7 Thói Quen Của Người Thành Đạt', N'Tác phẩm "7 Thói Quen Của Người Thành Đạt" thuộc thể loại Tam ly, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Stephen R. Covey khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích tam ly.', N'Stephen R. Covey', N'NXB Trẻ', 1989, 8, 128000, 10, 'Available', 'TL', N'Tam ly-7 Thói Quen Của Người Thành Đạt.jpg'),
('978-6047776146', N'Bạn Đắt Giá Bao Nhiêu?', N'Tác phẩm "Bạn Đắt Giá Bao Nhiêu?" thuộc thể loại Tam ly, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Vãn Tình khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích tam ly.', N'Vãn Tình', N'NXB Văn Học', 2018, 7, 139000, 10, 'Available', 'TL', N'Tam ly- ban dat gia bao nhieu.jpg'),
('9786043353389', N'Dám Nghĩ Lớn', N'Tác phẩm "Dám Nghĩ Lớn" thuộc thể loại Tam ly, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả David J. Schwartz khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích tam ly.', N'David J. Schwartz', N'NXB Lao Động', 1959, 6, 128000, 10, 'Available', 'TL', N'Tam ly- dam nghi lon.jpg'),
('978-604-80-6050-3', N'Tư Duy Nhanh Và Chậm', N'Tác phẩm "Tư Duy Nhanh Và Chậm" thuộc thể loại Tam ly, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Daniel Kahneman khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích tam ly.', N'Daniel Kahneman', N'NXB Thế Giới', 2011, 5, 269000, 10, 'Available', 'TL', N'Tam ly-Tư Duy Nhanh Và Chậm.jpg'),

-- Tình cảm
('978-604-1-20028-9', N'Cô Gái Đến Từ Hôm Qua', N'Tác phẩm "Cô Gái Đến Từ Hôm Qua" thuộc thể loại Tinh cam, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Nguyễn Nhật Ánh khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích tinh cam.', N'Nguyễn Nhật Ánh', N'NXB Trẻ', 1989, 10, 35000, 10, 'Available', 'TC', N'Tinh cam- co gai den tu hom qua.jpg'),
('978-604-53-7204-3', N'Nhà Giả Kim', N'Tác phẩm "Nhà Giả Kim" thuộc thể loại Tinh cam, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Paulo Coelho khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích tinh cam.', N'Paulo Coelho', N'NXB Văn Học', 1988, 8, 69900, 10, 'Available', 'TC', N'Tinh cam- Nha gia kim.jpg'),
('9786044963952', N'Bên Nhau Trọn Đời', N'Tác phẩm "Bên Nhau Trọn Đời" thuộc thể loại Tinh cam, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Cố Mạn khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích tinh cam.', N'Cố Mạn', N'NXB Văn Học', 2003, 7, 169000, 10, 'Available', 'TC', N'Tinh cam- ben nhau tron doi.jpg'),
('978-604-1-11631-3', N'Tôi Thấy Hoa Vàng Trên Cỏ Xanh', N'Tác phẩm "Tôi Thấy Hoa Vàng Trên Cỏ Xanh" thuộc thể loại Tinh cam, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Nguyễn Nhật Ánh khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích tinh cam.', N'Nguyễn Nhật Ánh', N'NXB Trẻ', 2010, 6, 125000, 10, 'Available', 'TC', N'Tinh cam- toi thay hoa vang tren co xanh.jpg'),
('4-06-203516-2', N'Rừng Na Uy', N'Tác phẩm "Rừng Na Uy" thuộc thể loại Tinh cam, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Trịnh Lữ dịch khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích tinh cam.', N'Trịnh Lữ dịch', N'NXB Văn Học', 2006, 5, 30000, 10, 'Available', 'TC', N'Tinh cam - Rung na uy.jpg'),

-- Bí ẩn
('9780785837350', N'Sherlock Holmes: Tập Truyện Ngắn', N'Tác phẩm "Sherlock Holmes: Tập Truyện Ngắn" thuộc thể loại Bi an, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Arthur Conan Doyle khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích bi an.', N'Arthur Conan Doyle', N'NXB Văn Học', 1892, 10, 490000, 10, 'Available', 'BA', N'Bi an-Sherlock Holmes Tập Truyện Ngắn.jpg'),
('9781400079179', N'Mật Mã Da Vinci', N'Tác phẩm "Mật Mã Da Vinci" thuộc thể loại Bi an, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Dan Brown khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích bi an.', N'Dan Brown', N'NXB Trẻ', 2003, 8, 180000, 10, 'Available', 'BA', N'Bi an-Mật Mã Da Vinci.jpg'),
('978-604-480-0882', N'Hỏa Ngục', N'Tác phẩm "Hỏa Ngục" thuộc thể loại Bi an, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Dan Brown khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích bi an.', N'Dan Brown', N'NXB Văn Học', 2013, 7, 239000, 10, 'Available', 'BA', N'Bi an-Hỏa Ngục.jpg'),
('978-604-1-18485-5', N'Án Mạng Trên Sông Nile', N'Tác phẩm "Án Mạng Trên Sông Nile" thuộc thể loại Bi an, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Agatha Christie khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích bi an.', N'Agatha Christie', N'NXB Trẻ', 1937, 6, 135000, 10, 'Available', 'BA', N'Bi an-Án Mạng Trên Sông Nile.jpg'),
('978-604-1-26780-0', N'Vụ Án Bí Ẩn Ở Styles', N'Tác phẩm "Vụ Án Bí Ẩn Ở Styles" thuộc thể loại Bi an, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Agatha Christie khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích bi an.', N'Agatha Christie', N'NXB Văn Học', 1920, 5, 122000, 10, 'Available', 'BA', N'Bi an- Vụ Án Bí Ẩn Ở Styles.jpg'),

-- Giả tưởng
('978-604-976-657-2', N'Chúa Tể Những Chiếc Nhẫn', N'Tác phẩm "Chúa Tể Những Chiếc Nhẫn" thuộc thể loại Gia tuong, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả J.R.R. Tolkien khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích gia tuong.', 'J.R.R. Tolkien', 'NXB Văn Học', 1954, 10, 133000 , 10, 'Available', 'GT', N'Gia tuong-Chúa Tể Những Chiếc Nhẫn.jpg'),
('978-604-1-19880-7', N'Harry Potter và Tên Tù Nhân Ngục Azkaban', N'Tác phẩm "Harry Potter và Tên Tù Nhân Ngục Azkaban" thuộc thể loại Gia tuong, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả J.K. Rowling khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích gia tuong.', N'J.K. Rowling', N'NXB Trẻ', 1999, 8, 205000, 10, 'Available', 'GT', N'Gia tuong-Harry Potter và Tên Tù Nhân Ngục Azkaban.jpg'),
('9786043606324', N'Percy Jackson: Kẻ Cắp Tia Chớp', N'Tác phẩm "Percy Jackson: Kẻ Cắp Tia Chớp" thuộc thể loại Gia tuong, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Rick Riordan khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích gia tuong.', N'Rick Riordan', N'NXB Trẻ', 2005, 7, 250000, 10, 'Available', 'GT', N'Gia tuong-Percy Jackson Kẻ Cắp Tia Chớp.jpg'),
('9780552552097', N'Eragon', N'Tác phẩm "Eragon" thuộc thể loại Gia tuong, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Christopher Paolini khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích gia tuong.', N'Christopher Paolini', N'NXB Văn Học', 2002, 6, 330000, 10, 'Available', 'GT', N'Gia tuong-Eragon.jpg'),
('8935251414011', N'Trò Chơi Vương Quyền', N'Tác phẩm "Trò Chơi Vương Quyền" thuộc thể loại Gia tuong, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả George R.R. Martin khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích gia tuong.', N'George R.R. Martin', N'NXB Trẻ', 1996, 5, 199000, 10, 'Available', 'GT', N'Gia tuong-Trò Chơi Vương Quyền.jpg'),

-- Lịch sử
('978-604-80-6044-2', N'Sapiens: Lược Sử Loài Người', N'Tác phẩm "Sapiens: Lược Sử Loài Người" thuộc thể loại Lich su, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Yuval Noah Harari khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích lich su.', N'Yuval Noah Harari', N'NXB Thế Giới', 2011, 10, 399000, 10, 'Available', 'LS', N'Lich su-Sapiens Lược Sử Loài Người.jpg'),
('9786043563801', N'Lịch Sử Việt Nam', N'Tác phẩm "Lịch Sử Việt Nam" thuộc thể loại Lich su, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Nhiều tác giả khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích lich su.', N'Nhiều tác giả', N'NXB Chính Trị Quốc Gia', 2017, 8, 197000, 10, 'Available', 'LS', N'Lich su-Lịch Sử Việt Nam.jpg'),
('8935073076367', N'Bách Khoa Toàn Thư Chiến Tranh', N'Tác phẩm "Bách Khoa Toàn Thư Chiến Tranh" thuộc thể loại Lich su, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Nhiều tác giả khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích lich su.', N'Nhiều tác giả', N'NXB Quân Đội', 2015, 7, 170000, 10, 'Available', 'LS', N'Lich su-Bách Khoa Toàn Thư Chiến Tranh.jpg'),
('978-604-1-20423-2', N'Lược Sử Thời Gian', N'Tác phẩm "Lược Sử Thời Gian" thuộc thể loại Lich su, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Stephen Hawking khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích lich su.', N'Stephen Hawking', N'NXB Khoa Học', 1988, 6, 115000, 10, 'Available', 'LS', N'Lich su-Lược Sử Thời Gian.jpg'),
('9786049926846', N'Đại Việt Sử Ký Toàn Thư', N'Tác phẩm "Đại Việt Sử Ký Toàn Thư" thuộc thể loại Lich su, mang đến câu chuyện độc đáo và nhiều ý nghĩa. Tác giả Ngô Sĩ Liên khắc họa nhân vật và tình tiết hấp dẫn, phù hợp độc giả yêu thích lich su.', N'Ngô Sĩ Liên', N'NXB Văn Học', 1479, 5, 250000, 10, 'Available', 'LS', N'Lich su-Đại Việt Sử Ký Toàn Thư.jpg');

CREATE TABLE BookRating (
    RatingID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID NVARCHAR(10) NOT NULL,
    CustomerName NVARCHAR(100),
    ISBN NVARCHAR(20) NOT NULL,
    BookTitle NVARCHAR(255),
    RatingValue INT CHECK (RatingValue BETWEEN 1 AND 5),
    Comment NVARCHAR(MAX),
    RatingDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CustomerID) REFERENCES CustomerAccount(CustomerID),
    FOREIGN KEY (ISBN) REFERENCES Book(ISBN)
);


INSERT INTO BookRating 
(CustomerID, CustomerName, ISBN, BookTitle, RatingValue, Comment, RatingDate)
VALUES 
('C250000', N'Nguyen Huu Hiep', '978-604-2-03054-0', N'Dế Mèn Phiêu Lưu Ký', 4, N'Một tác phẩm tuyệt vời, mang lại nhiều bài học ý nghĩa!', GETDATE());

-- Book Image --
CREATE TABLE BookImage (
    BookImageID NVARCHAR(500) PRIMARY KEY,
    ISBN NVARCHAR(20) NOT NULL,
    PageNumber INT DEFAULT 1, -- thứ tự trang ảnh
    FOREIGN KEY (ISBN) REFERENCES Book(ISBN)
);

INSERT INTO BookImage (BookImageID, ISBN, PageNumber) VALUES
-- Thiếu nhi
(N'Thieu nhi - de men phieub luu ky-trang1.jpg', '978-604-2-03054-0', '1'),
(N'Thieu nhi - de men phieub luu ky-trang2.jpg', '978-604-2-03054-0', '2'),
(N'Thieu nhi - de men phieub luu ky-trang3.jpg', '978-604-2-03054-0', '3'),
(N'Thieu nhi - de men phieub luu ky-trang4.jpg', '978-604-2-03054-0', '4'),
(N'Thieu nhi - de men phieub luu ky-trang5.jpg', '978-604-2-03054-0', '5'),
(N'Cho_tôi_xin_một_vé_đi_tuổi_thơ-trang1.jpg', '978-604-1-00475-7', '1'),
(N'Cho_tôi_xin_một_vé_đi_tuổi_thơ-trang2.jpg', '978-604-1-00475-7', '2'),
(N'Cho_tôi_xin_một_vé_đi_tuổi_thơ-trang3.jpg', '978-604-1-00475-7', '3'),
(N'Cho_tôi_xin_một_vé_đi_tuổi_thơ-trang4.jpg', '978-604-1-00475-7', '4'),
(N'Cho_tôi_xin_một_vé_đi_tuổi_thơ-trang5.jpg', '978-604-1-00475-7', '5'),
(N'Thieu nhi- Hoang tu be-trang1.jpg', '978-604-314-983-8', '1'),
(N'Thieu nhi- Hoang tu be-trang2.jpg', '978-604-314-983-8', '2'),
(N'Thieu nhi- Hoang tu be-trang3.jpg', '978-604-314-983-8', '3'),
(N'Thieu nhi- Hoang tu be-trang4.jpg', '978-604-314-983-8', '4'),
(N'Thieu nhi- Hoang tu be-trang5.jpg', '978-604-314-983-8', '5'),
(N'Thieu nhi- Harry potter va hon da phu thuy-trang1.jpg', '978-604-1-19878-4','1'),
(N'Thieu nhi- Harry potter va hon da phu thuy-trang2.jpg', '978-604-1-19878-4','2'),
(N'Thieu nhi- Harry potter va hon da phu thuy-trang3.jpg', '978-604-1-19878-4','3'),
(N'Thieu nhi- Harry potter va hon da phu thuy-trang4.jpg', '978-604-1-19878-4','4'),
(N'Thieu nhi- Harry potter va hon da phu thuy-trang5.jpg', '978-604-1-19878-4','5'),
(N'Thieu nhi- alice o xu so than tien-trang1.jpg', '978-604-477-578-4', '1'),
(N'Thieu nhi- alice o xu so than tien-trang2.jpg', '978-604-477-578-4', '2'),
(N'Thieu nhi- alice o xu so than tien-trang3.jpg', '978-604-477-578-4', '3'),
(N'Thieu nhi- alice o xu so than tien-trang4.jpg', '978-604-477-578-4', '4'),
(N'Thieu nhi- alice o xu so than tien-trang5.jpg', '978-604-477-578-4', '5'),

-- Kinh dị
(N'Kinh di-IT-trang1.jpg', '978-144-470-786-1', '1'),
(N'Kinh di-IT-trang2.jpg', '978-144-470-786-1', '2'),
(N'Kinh di-IT-trang3.jpg', '978-144-470-786-1', '3'),
(N'Kinh di-IT-trang4.jpg', '978-144-470-786-1', '4'),
(N'Kinh di-IT-trang5.jpg', '978-144-470-786-1', '5'),
(N'Kinh di-Dracula-trang1.jpg', '978-184-749-487-0', '1'),
(N'Kinh di-Dracula-trang2.jpg', '978-184-749-487-0', '2'),
(N'Kinh di-Dracula-trang3.jpg', '978-184-749-487-0', '3'),
(N'Kinh di-Dracula-trang4.jpg', '978-184-749-487-0', '4'),
(N'Kinh di-Dracula-trang5.jpg', '978-184-749-487-0', '5'),
(N'Kinhdi-ngoinhamaam-trang1.jpg', '10-0140287434', '1'),
(N'Kinhdi-ngoinhamaam-trang2.jpg', '10-0140287434', '2'),
(N'Kinhdi-ngoinhamaam-trang3.jpg', '10-0140287434', '3'),
(N'Kinhdi-ngoinhamaam-trang4.jpg', '10-0140287434', '4'),
(N'Kinhdi-ngoinhamaam-trang5.jpg', '10-0140287434', '5'),
(N'Kinh di-Ký Sinh Thú-trang1.jpg', '978-604-1-18976-8', '1'),
(N'Kinh di-Ký Sinh Thú-trang2.jpg', '978-604-1-18976-8', '2'),
(N'Kinh di-Ký Sinh Thú-trang3.jpg', '978-604-1-18976-8', '3'),
(N'Kinh di-Ký Sinh Thú-trang4.jpg', '978-604-1-18976-8', '4'),
(N'Kinh di-Ký Sinh Thú-trang5.jpg', '978-604-1-18976-8', '5'),
(N'Kinh di-Căn Hộ Ma-trang1.jpg', '10-1250060540', '1'),
(N'Kinh di-Căn Hộ Ma-trang2.jpg', '10-1250060540', '2'),
(N'Kinh di-Căn Hộ Ma-trang3.jpg', '10-1250060540', '3'),
(N'Kinh di-Căn Hộ Ma-trang4.jpg', '10-1250060540', '4'),
(N'Kinh di-Căn Hộ Ma-trang5.jpg', '10-1250060540', '5'),

-- Tâm lý
(N'Tam ly-Đắc Nhân Tâm-trang1.jpg', '978-604-3351-66-8', '1'),
(N'Tam ly-Đắc Nhân Tâm-trang2.jpg', '978-604-3351-66-8', '2'),
(N'Tam ly-Đắc Nhân Tâm-trang3.jpg', '978-604-3351-66-8', '3'),
(N'Tam ly-Đắc Nhân Tâm-trang4.jpg', '978-604-3351-66-8', '4'),
(N'Tam ly-Đắc Nhân Tâm-trang5.jpg', '978-604-3351-66-8', '5'),
(N'Tam ly-7 Thói Quen Của Người Thành Đạt-trang1.jpg', '8935086850893', '1'),
(N'Tam ly-7 Thói Quen Của Người Thành Đạt-trang2.jpg', '8935086850893', '2'),
(N'Tam ly-7 Thói Quen Của Người Thành Đạt-trang3.jpg', '8935086850893', '3'),
(N'Tam ly-7 Thói Quen Của Người Thành Đạt-trang4.jpg', '8935086850893', '4'),
(N'Tam ly-7 Thói Quen Của Người Thành Đạt-trang5.jpg', '8935086850893', '5'),
(N'Tam ly- ban dat gia bao nhieu-trang1.jpg', '978-6047776146', '1'),
(N'Tam ly- ban dat gia bao nhieu-trang2.jpg', '978-6047776146', '2'),
(N'Tam ly- ban dat gia bao nhieu-trang3.jpg', '978-6047776146', '3'),
(N'Tam ly- ban dat gia bao nhieu-trang4.jpg', '978-6047776146', '4'),
(N'Tam ly- ban dat gia bao nhieu-trang5.jpg', '978-6047776146', '5'),
(N'Tam ly- ban dat gia bao nhieu-trang6.jpg', '978-6047776146', '6'),
(N'Tam ly- ban dat gia bao nhieu-trang7.jpg', '978-6047776146', '7'),
(N'Tam ly- dam nghi lon-trang1.jpg', '9786043353389', '1'),
(N'Tam ly- dam nghi lon-trang2.jpg', '9786043353389', '2'),
(N'Tam ly- dam nghi lon-trang3.jpg', '9786043353389', '3'),
(N'Tam ly- dam nghi lon-trang4.jpg', '9786043353389', '4'),
(N'Tam ly-Tư Duy Nhanh Và Chậm-trang1.jpg', '978-604-80-6050-3', '1'),
(N'Tam ly-Tư Duy Nhanh Và Chậm-trang2.jpg', '978-604-80-6050-3', '2'),
(N'Tam ly-Tư Duy Nhanh Và Chậm-trang3.jpg', '978-604-80-6050-3', '3'),
(N'Tam ly-Tư Duy Nhanh Và Chậm-trang4.jpg', '978-604-80-6050-3', '4'),
(N'Tam ly-Tư Duy Nhanh Và Chậm-trang5.jpg', '978-604-80-6050-3', '5'),

-- Tình cảm
(N'Tinh cam- co gai den tu hom qua-trang1.jpg', '978-604-1-20028-9', '1'),
(N'Tinh cam- co gai den tu hom qua-trang2.jpg', '978-604-1-20028-9', '2'),
(N'Tinh cam- co gai den tu hom qua-trang3.jpg', '978-604-1-20028-9', '3'),
(N'Tinh cam- co gai den tu hom qua-trang4.jpg', '978-604-1-20028-9', '4'),
(N'Tinh cam- co gai den tu hom qua-trang5.jpg', '978-604-1-20028-9', '5'),
(N'Tinh cam- Nha gia kim-trang1.jpg', '978-604-53-7204-3', '1'),
(N'Tinh cam- Nha gia kim-trang2.jpg', '978-604-53-7204-3', '2'),
(N'Tinh cam- Nha gia kim-trang3.jpg', '978-604-53-7204-3', '3'),
(N'Tinh cam- Nha gia kim-trang4.jpg', '978-604-53-7204-3', '4'),
(N'Tinh cam- Nha gia kim-trang5.jpg', '978-604-53-7204-3', '5'),
(N'Tinh cam- ben nhau tron doi-trang1.jpg', '9786044963952', '1'),
(N'Tinh cam- ben nhau tron doi-trang2.jpg', '9786044963952', '2'),
(N'Tinh cam- ben nhau tron doi-trang3.jpg', '9786044963952', '3'),
(N'Tinh cam- ben nhau tron doi-trang4.jpg', '9786044963952', '4'),
(N'Tinh cam- ben nhau tron doi-trang5.jpg', '9786044963952', '5'),
(N'Tinh cam- toi thay hoa vang tren co xanh-trang1.jpg', '978-604-1-11631-3', '1'),
(N'Tinh cam- toi thay hoa vang tren co xanh-trang2.jpg', '978-604-1-11631-3', '2'),
(N'Tinh cam- toi thay hoa vang tren co xanh-trang3.jpg', '978-604-1-11631-3', '3'),
(N'Tinh cam- toi thay hoa vang tren co xanh-trang4.jpg', '978-604-1-11631-3', '4'),
(N'Tinh cam- toi thay hoa vang tren co xanh-trang5.jpg', '978-604-1-11631-3', '5'),
(N'Tinh cam - Rung na uy-trang1.jpg', '4-06-203516-2', '1'),
(N'Tinh cam - Rung na uy-trang2.jpg', '4-06-203516-2', '2'),
(N'Tinh cam - Rung na uy-trang3.jpg', '4-06-203516-2', '3'),
(N'Tinh cam - Rung na uy-trang4.jpg', '4-06-203516-2', '4'),
(N'Tinh cam - Rung na uy-trang5.jpg', '4-06-203516-2', '5'),

-- Bí ẩn
(N'Bi an-Sherlock Holmes Tập Truyện Ngắn-trang1.jpg', '9780785837350', '1'),
(N'Bi an-Sherlock Holmes Tập Truyện Ngắn-trang2.jpg', '9780785837350', '2'),
(N'Bi an-Sherlock Holmes Tập Truyện Ngắn-trang3.jpg', '9780785837350', '3'),
(N'Bi an-Sherlock Holmes Tập Truyện Ngắn-trang4.jpg', '9780785837350', '4'),
(N'Bi an-Sherlock Holmes Tập Truyện Ngắn-trang5.jpg', '9780785837350', '5'),
(N'Bi an-Mật Mã Da Vinci-trang1.jpg', '9781400079179', '1'),
(N'Bi an-Mật Mã Da Vinci-trang2.jpg', '9781400079179', '2'),
(N'Bi an-Mật Mã Da Vinci-trang3.jpg', '9781400079179', '3'),
(N'Bi an-Mật Mã Da Vinci-trang4.jpg', '9781400079179', '4'),
(N'Bi an-Mật Mã Da Vinci-trang5.jpg', '9781400079179', '5'),
(N'Bi an-Hỏa Ngục-trang1.jpg', '978-604-480-0882', '1'),
(N'Bi an-Hỏa Ngục-trang2.jpg', '978-604-480-0882', '2'),
(N'Bi an-Hỏa Ngục-trang3.jpg', '978-604-480-0882', '3'),
(N'Bi an-Hỏa Ngục-trang4.jpg', '978-604-480-0882', '4'),
(N'Bi an-Hỏa Ngục-trang5.jpg', '978-604-480-0882', '5'),
(N'Bi an-Án Mạng Trên Sông Nile-trang1.jpg', '978-604-1-18485-5', '1'),
(N'Bi an-Án Mạng Trên Sông Nile-trang2.jpg', '978-604-1-18485-5', '2'),
(N'Bi an-Án Mạng Trên Sông Nile-trang3.jpg', '978-604-1-18485-5', '3'),
(N'Bi an-Án Mạng Trên Sông Nile-trang4.jpg', '978-604-1-18485-5', '4'),
(N'Bi an-Án Mạng Trên Sông Nile-trang5.jpg', '978-604-1-18485-5', '5'),
(N'Bi an- Vụ Án Bí Ẩn Ở Styles-trang1.jpg', '978-604-1-26780-0', '1'),
(N'Bi an- Vụ Án Bí Ẩn Ở Styles-trang2.jpg', '978-604-1-26780-0', '2'),
(N'Bi an- Vụ Án Bí Ẩn Ở Styles-trang3.jpg', '978-604-1-26780-0', '3'),
(N'Bi an- Vụ Án Bí Ẩn Ở Styles-trang4.jpg', '978-604-1-26780-0', '4'),
(N'Bi an- Vụ Án Bí Ẩn Ở Styles-trang5.jpg', '978-604-1-26780-0', '5'),

-- Giả tưởng
(N'Gia tuong-Chúa Tể Những Chiếc Nhẫn-trang1.jpg', '978-604-976-657-2', '1'),
(N'Gia tuong-Chúa Tể Những Chiếc Nhẫn-trang2.jpg', '978-604-976-657-2', '2'),
(N'Gia tuong-Chúa Tể Những Chiếc Nhẫn-trang3.jpg', '978-604-976-657-2', '3'),
(N'Gia tuong-Chúa Tể Những Chiếc Nhẫn-trang4.jpg', '978-604-976-657-2', '4'),
(N'Gia tuong-Chúa Tể Những Chiếc Nhẫn-trang5.jpg', '978-604-976-657-2', '5'),
(N'Gia tuong-Harry Potter và Tên Tù Nhân Ngục Azkaban-trang1.jpg', '978-604-1-19880-7', '1'),
(N'Gia tuong-Harry Potter và Tên Tù Nhân Ngục Azkaban-trang2.jpg', '978-604-1-19880-7', '2'),
(N'Gia tuong-Harry Potter và Tên Tù Nhân Ngục Azkaban-trang3.jpg', '978-604-1-19880-7', '3'),
(N'Gia tuong-Harry Potter và Tên Tù Nhân Ngục Azkaban-trang4.jpg', '978-604-1-19880-7', '4'),
(N'Gia tuong-Harry Potter và Tên Tù Nhân Ngục Azkaban-trang5.jpg', '978-604-1-19880-7', '5'),
(N'Gia tuong-Percy Jackson Kẻ Cắp Tia Chớp-trang1.jpg', '9786043606324', '1'),
(N'Gia tuong-Percy Jackson Kẻ Cắp Tia Chớp-trang2.jpg', '9786043606324', '2'),
(N'Gia tuong-Percy Jackson Kẻ Cắp Tia Chớp-trang3.jpg', '9786043606324', '3'),
(N'Gia tuong-Percy Jackson Kẻ Cắp Tia Chớp-trang4.jpg', '9786043606324', '4'),
(N'Gia tuong-Percy Jackson Kẻ Cắp Tia Chớp-trang5.jpg', '9786043606324', '5'),
(N'Gia tuong-Eragon-trang1.jpg', '9780552552097', '1'),
(N'Gia tuong-Eragon-trang2.jpg', '9780552552097', '2'),
(N'Gia tuong-Eragon-trang3.jpg', '9780552552097', '3'),
(N'Gia tuong-Trò Chơi Vương Quyền-trang1.jpg', '8935251414011', '1'),
(N'Gia tuong-Trò Chơi Vương Quyền-trang2.jpg', '8935251414011', '2'),
(N'Gia tuong-Trò Chơi Vương Quyền-trang3.jpg', '8935251414011', '3'),
(N'Gia tuong-Trò Chơi Vương Quyền-trang4.jpg', '8935251414011', '4'),
(N'Gia tuong-Trò Chơi Vương Quyền-trang5.jpg', '8935251414011', '5'),

-- Lịch sử
(N'Lich su-Sapiens Lược Sử Loài Người-trang1.jpg', '978-604-80-6044-2', '1'),
(N'Lich su-Sapiens Lược Sử Loài Người-trang2.jpg', '978-604-80-6044-2', '2'),
(N'Lich su-Sapiens Lược Sử Loài Người-trang3.jpg', '978-604-80-6044-2', '3'),
(N'Lich su-Sapiens Lược Sử Loài Người-trang4.jpg', '978-604-80-6044-2', '4'),
(N'Lich su-Sapiens Lược Sử Loài Người-trang5.jpg', '978-604-80-6044-2', '5'),
(N'Lich su-Lịch Sử Việt Nam-trang1.jpg', '9786043563801', '1'),
(N'Lich su-Lịch Sử Việt Nam-trang2.jpg', '9786043563801', '2'),
(N'Lich su-Lịch Sử Việt Nam-trang3.jpg', '9786043563801', '3'),
(N'Lich su-Lịch Sử Việt Nam-trang4.jpg', '9786043563801', '4'),
(N'Lich su-Lịch Sử Việt Nam-trang5.jpg', '9786043563801', '5'),
(N'Lich su-Bách Khoa Toàn Thư Chiến Tranh-trang1.jpg', '8935073076367', '1'),
(N'Lich su-Bách Khoa Toàn Thư Chiến Tranh-trang2.jpg', '8935073076367', '2'),
(N'Lich su-Bách Khoa Toàn Thư Chiến Tranh-trang3.jpg', '8935073076367', '3'),
(N'Lich su-Bách Khoa Toàn Thư Chiến Tranh-trang4.jpg', '8935073076367', '4'),
(N'Lich su-Bách Khoa Toàn Thư Chiến Tranh-trang5.jpg', '8935073076367', '5'),
(N'Lich su-Lược Sử Thời Gian-trang1.jpg', '978-604-1-20423-2', '1'),
(N'Lich su-Đại Việt Sử Ký Toàn Thư-trang1.jpg', '9786049926846', '1'),
(N'Lich su-Đại Việt Sử Ký Toàn Thư-trang2.jpg', '9786049926846', '2'),
(N'Lich su-Đại Việt Sử Ký Toàn Thư-trang3.jpg', '9786049926846', '3'),
(N'Lich su-Đại Việt Sử Ký Toàn Thư-trang4.jpg', '9786049926846', '4'),
(N'Lich su-Đại Việt Sử Ký Toàn Thư-trang5.jpg', '9786049926846', '5');


-- Admin --
CREATE TABLE Admin (
    AdminEmail NVARCHAR(100) PRIMARY KEY ,
    AdminName NVARCHAR(100),
    AdminAddress NVARCHAR(255),
    AdminPhoneNumber NVARCHAR(10),
);

INSERT INTO Admin VALUES
('admin@example.com', N'Nguyen Thi Admin', N'141 Le Van Cao, Ho Chi Minh city', '0123456789');


-- Admin User Account --
CREATE TABLE AdminAccount (
    AdminID NVARCHAR(10) PRIMARY KEY,
	AdminEmail NVARCHAR(100),
    AdminPassword NVARCHAR(100),
	Position NVARCHAR(50) DEFAULT 'Admin',
	AccountStatus NVARCHAR(20) CHECK (AccountStatus IN ('Valid', 'Invalid')),
	RegisterDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (AdminEmail) REFERENCES Admin(AdminEmail)
);

INSERT INTO AdminAccount VALUES
('A250000', 'admin@example.com', '123', 'Admin', 'Valid', '2023-10-24 10:00:00');


-- Customer --
CREATE TABLE Customer (
    CustomerEmail NVARCHAR(100) PRIMARY KEY ,
    CustomerName NVARCHAR(100),
    CustomerAddress NVARCHAR(255),
    CustomerPhoneNumber NVARCHAR(10),
);

INSERT INTO Customer (CustomerEmail, CustomerName, CustomerAddress, CustomerPhoneNumber) VALUES
('nguyenhuuhiep@example.com', N'Nguyen Huu Hiep', N'141 Le Van Sy, Ho Chi Minh city', '0306951234'),
('nguyenvanalabasta@example.com', N'Nguyen Van Alabasta', N'278 Le Quang Dinh, Ho Chi Minh city', '0243374819'),
('nguyenvikiet@example.com', N'Nguyen Vi Kiet', N'456 Nguyen Hue, Ho Chi Minh City', '0816431871'),
('tranbaoanh@example.com', N'Tran Bao Anh', N'789 Tran Hung Dao, Ho Chi Minh City', '0842362245'),
('leminhchi@example.com', N'Le Minh Chi', N'101 Le Duan, Ho Chi Minh City', '0934252355'),
('phamquangduy@example.com', N'Pham Quang Duy', N'202 Hai Ba Trung, Ho Chi Minh City', '0516714784'),
('hoangthimai@example.com', N'Hoang Thi Mai', N'303 Pham Ngu Lao, Ho Chi Minh City', '0241920646'),
('dothanhdanh@example.com', N'Do Thanh Danh', N'404 Bui Vien, Ho Chi Minh City', '0923461234'),
('nguyenphambaoduy@example.com', N'Nguyen Pham Bao Duy', N'505 Dong Khoi, Ho Chi Minh City', '0856223566'),
('nguyenbinhnguyen@example.com', N'Nguyen Binh Nguyen', N'606 Nguyen Thi Minh Khai, Ho Chi Minh City', '0945746144'),
('luumanhhoang@example.com', N'Luu Manh Hoang', N'707 Vo Van Tan, Ho Chi Minh City', '0832984214'),
('lehuuchi@example.com', N'Le Huu Chi', N'808 Pasteur, Ho Chi Minh City', '0723646154'),
('tranminhkhoi@example.com', N'Tran Minh Khoi', N'10 Nguyen Hue, Ho Chi Minh city', '0901234567'),
('lethanhtruc@example.com', N'Le Thanh Truc', N'11 Đong Khoi, Ho Chi Minh city', '0918765432'),
('luonggiahung@example.com', N'Luong Gia Hung', N'12 Le Duan, Ho Chi Minh city', '0983456789'),
('tranquockhanh@example.com', N'Tran Quoc Khanh', N'13 Tran Hung Đao, Ho Chi Minh city', '0972345678'),
('luuquanghuy@example.com', N'Luu Quang Huy', N'14 Nguyen Trai, Ho Chi Minh city', '0935678910'),
('nguyentramanh@example.com', N'Nguyen Tram Anh', N'15 Nguyen Thi Minh Khai, Ho Chi Minh city', '0946789012'),
('danghuyentran@example.com', N'Dang Huyen Tran', N'16 Cach Mang Thang Tam, Ho Chi Minh city', '0881234567'),
('tranquocanh@example.com', N'Tran Quoc Anh', N'20 Pham Ngu Lao, Ho Chi Minh city', '0899876543'),
('nguyenminhduc@example.com', N'Nguyen Minh Duc', N'21 Le Thanh Ton, Ho Chi Minh city', '0867654321'),
('nguyenquocbao@example.com', N'Nguyen Quoc Bao', N'22 Nam Ky Khoi Nghia, Ho Chi Minh city', '0822345678'),
('phamhoanglong@example.com', N'Pham Hoang Long', N'23Nguyen Van Linh, Ho Chi Minh city', '0833456789'),
('trancamtu@example.com', N'Tran Cam Tu', N'25 Vo Van Kiet, Ho Chi Minh city', '0855678910'),
('nguyenlethienphuc@example.com', N'Nguyen Le Thien Phuc', N'30 Vo Van Kiet, Ho Chi Minh city', '0562789012');


-- Customer User Account --
CREATE TABLE CustomerAccount (
    CustomerID NVARCHAR(10) PRIMARY KEY,
	CustomerEmail NVARCHAR(100),
    CustomerPassword NVARCHAR(100),
    Position NVARCHAR(50) DEFAULT 'Customer',
 	AccountStatus NVARCHAR(20) CHECK (AccountStatus IN ('Valid', 'Invalid')),
	RegisterDate DATETIME DEFAULT GETDATE(),
	ResetToken VARCHAR(100) NULL,
	TokenExpiry DATETIME NULL,
	FOREIGN KEY (CustomerEmail) REFERENCES Customer(CustomerEmail)
);

INSERT INTO CustomerAccount (CustomerID, CustomerEmail, CustomerPassword, Position, AccountStatus, RegisterDate) VALUES
('C250000', 'nguyenhuuhiep@example.com', 'HiepDepTraiNhatTrenDoi', 'Customer', 'Valid', '2023-11-24 10:00:00'),
('C250001', 'nguyenvanalabasta@example.com', 'hai1234', 'Customer', 'Valid', '2023-11-30 10:00:00'),
('C250002', 'nguyenvikiet@example.com', 'hahahohohihi123', 'Customer', 'Valid', '2023-12-30 10:00:00'),
('C250003', 'tranbaoanh@example.com', 'tranbaoanh789', 'Customer', 'Valid', '2024-01-15 11:35:10'),
('C250004', 'leminhchi@example.com', 'leminhchi101', 'Customer', 'Valid', '2024-01-28 15:05:45'),
('C250005', 'phamquangduy@example.com', 'phamquangduy201', 'Customer', 'Valid', '2024-02-10 09:20:01'),
('C250006', 'hoangthimai@example.com', 'hoangthimai484', 'Customer', 'Valid', '2024-02-25 18:40:50'),
('C250007', 'dothanhdanh@example.com', 'dothanhdanh8238', 'Customer', 'Valid', '2024-03-05 14:12:30'),
('C250008', 'nguyenphambaoduy@example.com', 'nguyenphambaoduy@', 'Customer', 'Valid', '2024-03-19 22:55:05'),
('C250009', 'nguyenbinhnguyen@example.com', 'nguyenbinhnguyen@0911', 'Customer', 'Valid', '2024-04-01 08:30:15'),
('C250010', 'luumanhhoang@example.com', 'luumanhhoang832', 'Customer', 'Valid', '2024-04-12 16:18:22'),
('C250011', 'lehuuchi@example.com', 'lehuuchi5178', 'Customer', 'Valid', '2024-04-25 11:07:40'),
('C250012', 'tranminhkhoi@example.com', 'khoi12345', 'Customer', 'Valid', '2024-05-01 07:00:00'),
('C250013', 'lethanhtruc@example.com', 'thanhtrucle123', 'Customer', 'Valid', '2024-05-14 19:45:11'),
('C250014', 'luonggiahung@example.com', 'hung82t15', 'Customer', 'Valid', '2024-05-27 13:50:35'),
('C250015', 'tranquockhanh@example.com', 'quockhanh2975', 'Customer', 'Valid', '2024-06-03 09:15:20'),
('C250016', 'luuquanghuy@example.com', 'quanghuy2414', 'Customer', 'Valid', '2024-06-16 17:30:08'),
('C250017', 'nguyentramanh@example.com', 'tramanh7761', 'Customer', 'Valid', '2024-06-25 10:55:55'),
('C250018', 'danghuyentran@example.com', 'huyentran2411', 'Customer', 'Valid', '2024-07-01 14:02:40'),
('C250019', 'tranquocanh@example.com', 'quocanh0761', 'Customer', 'Valid', '2024-07-08 09:48:12'),
('C250020', 'nguyenminhduc@example.com', 'minhduc5172', 'Customer', 'Valid', '2024-07-15 16:25:33'),
('C250021', 'nguyenquocbao@example.com', 'quocbao2242', 'Customer', 'Valid', '2024-07-18 11:10:05'),
('C250022', 'phamhoanglong@example.com', 'hoanglong6652', 'Customer', 'Valid', '2024-07-20 08:05:50'),
('C250023', 'trancamtu@example.com', 'camtu7175', 'Customer', 'Valid', '2024-07-21 23:45:17'),
('C250024', 'nguyenlethienphuc@example.com', 'thienphuc0287', 'Customer', 'Valid', '2024-07-22 18:30:00');


-- Order Receipt --
CREATE TABLE OrderReceipt (
    OrderReceiptID NVARCHAR(15) PRIMARY KEY,
    CustomerID NVARCHAR(10),
	AdminID NVARCHAR(10),
    OrderDate DATETIME DEFAULT GETDATE(),
    PaymentMethod NVARCHAR(20) CHECK (PaymentMethod IN ('COD', 'Visa')),
	PaymentStatus NVARCHAR(20) CHECK (PaymentStatus IN ('Paid', 'Not Paid')),
    OrderReceiptStatus NVARCHAR(20) CHECK (OrderReceiptStatus IN ('Pending', 'Delivering', 'Delivered', 'Canceled', 'Cancel (Pending)','Refunded', 'Refund (Pending)')),
    Price FLOAT CHECK (Price >= 0),
	BankName NVARCHAR(100) NULL,
    AccountNumber NVARCHAR(50) NULL,
    BeneficiaryName NVARCHAR(100) NULL,
	FOREIGN KEY (CustomerID) REFERENCES CustomerAccount(CustomerID),
	FOREIGN KEY (AdminID) REFERENCES AdminAccount(AdminID)
);

INSERT INTO OrderReceipt VALUES
('OR2500000', 'C250000', 'A250000', '2024-07-22 19:00:00', 'COD', 'Paid', 'Delivered', 235000, '', '', ''),
('OR2500001', 'C250021', 'A250000', '2024-07-27 19:00:00', 'COD', 'Paid', 'Delivered', 80000, '', '', ''),
('OR2500002', 'C250001', 'A250000', '2024-07-25 19:00:00', 'COD', 'Not Paid', 'Canceled', 45000, '', '', ''),
('OR2500003', 'C250002', 'A250000', '2024-08-20 19:00:00', 'COD', 'Paid', 'Delivered', 45000, '', '', ''),
('OR2500004', 'C250003', 'A250000', '2024-09-18 19:00:00', 'COD', 'Paid', 'Delivered', 80000, '', '', ''),
('OR2500005', 'C250004', 'A250000', '2024-10-15 19:00:00', 'COD', 'Paid', 'Refunded', 45000, '', '', ''),
('OR2500006', 'C250005', 'A250000', '2025-08-10 19:00:00', 'COD', 'Paid', 'Delivered', 80000, '', '', ''),
('OR2500007', 'C250006', 'A250000', '2025-09-08 19:00:00', 'COD', 'Paid', 'Delivered', 45000, '', '', ''),
('OR2500008', 'C250007', 'A250000', '2025-10-05 19:00:00', 'COD', 'Paid', 'Delivered', 80000, '', '', ''),
('OR2500009', 'C250008', 'A250000', '2025-11-01 19:00:00', 'COD', 'Not Paid', 'Pending', 45000, '', '', '');


-- Order Receipt Details -- 
CREATE TABLE OrderReceiptDetails (
    OrderReceiptDetailsID NVARCHAR(15) PRIMARY KEY,
	OrderReceiptID NVARCHAR(15),
    CustomerID NVARCHAR(10),
    CustomerName  NVARCHAR(100),
	AdminID NVARCHAR(10),
	AdminName NVARCHAR(100),
    CustomerPhoneNumber NVARCHAR(20),
    CustomerAddress NVARCHAR(255),
    OrderDate DATETIME DEFAULT GETDATE(),	
	ISBN NVARCHAR(20),
	BookTitle NVARCHAR(255),
    Quantity INT CHECK (Quantity > 0),
    PaymentMethod NVARCHAR(20) CHECK (PaymentMethod IN ('COD', 'Visa')),
	PaymentStatus NVARCHAR(20) CHECK (PaymentStatus IN ('Paid', 'Not Paid')),
    OrderReceiptStatus NVARCHAR(20) CHECK (OrderReceiptStatus IN ('Pending', 'Delivering', 'Delivered', 'Canceled', 'Cancel (Pending)','Refunded', 'Refund (Pending)')),
    Price FLOAT CHECK (Price >= 0),
    BankName NVARCHAR(100) NULL,
    AccountNumber NVARCHAR(50) NULL,
    BeneficiaryName NVARCHAR(100) NULL,
	FOREIGN KEY (OrderReceiptID) REFERENCES OrderReceipt(OrderReceiptID),
    FOREIGN KEY (CustomerID) REFERENCES CustomerAccount(CustomerID),
    FOREIGN KEY (AdminID) REFERENCES AdminAccount(AdminID),
	FOREIGN KEY (ISBN) REFERENCES Book(ISBN),
);

INSERT INTO OrderReceiptDetails VALUES
('OR2500000-01', 'OR2500000', 'C250000', N'Nguyen Huu Hiep', 'A250000', N'Nguyen Thi Admin', '0306 951 234', N'141 Le Van Sy, Ho Chi Minh city', '2024-07-22 19:00:00', '978-184-749-487-0', N'Dracula', 1, 'COD', 'Paid', 'Delivered', 235000, '', '', ''),
('OR2500001-01', 'OR2500001', 'C250021', N'Nguyen Quoc Bao', 'A250000', N'Nguyen Thi Admin', '0822 345 678', N'22 Nam Ky Khoi Nghia, Ho Chi Minh city', '2024-07-27 19:00:00', '978-604-1-00475-7', N'Cho Tôi Xin Một Vé Đi Tuổi Thơ', 1, 'COD', 'Paid', 'Delivered', 80000, '', '', ''),
('OR2500002-01', 'OR2500002', 'C250001', N'Nguyen Van Alabasta', 'A250000', N'Nguyen Thi Admin', '0243 374 819', N'278 Le Quang Dinh, Ho Chi Minh city', '2024-07-25 19:00:00', '978-604-2-03054-0', N'Dế Mèn Phiêu Lưu Ký', 1, 'COD', 'Not Paid', 'Canceled', 45000, '', '', ''),
('OR2500003-01', 'OR2500003', 'C250002', N'Nguyen Vi Kiet', 'A250000', N'Nguyen Thi Admin', '0816 431 871', N'456 Nguyen Hue, Ho Chi Minh City', '2024-08-20 19:00:00', '978-604-2-03054-0', N'Dế Mèn Phiêu Lưu Ký', 1, 'COD', 'Paid', 'Delivered', 45000, '', '', ''),
('OR2500004-01', 'OR2500004', 'C250003', N'Tran Bao Anh', 'A250000', N'Nguyen Thi Admin', '0842 362 245', N'789 Tran Hung Dao, Ho Chi Minh City', '2024-09-18 19:00:00', '978-604-1-00475-7', N'Cho Tôi Xin Một Vé Đi Tuổi Thơ', 1, 'COD', 'Paid', 'Delivered', 80000, '', '', ''),
('OR2500005-01', 'OR2500005', 'C250004', N'Le Minh Chi', 'A250000', N'Nguyen Thi Admin', '0934 252 355', N'101 Le Duan, Ho Chi Minh City', '2024-10-15 19:00:00', '978-604-2-03054-0', N'Dế Mèn Phiêu Lưu Ký', 1, 'COD', 'Paid', 'Refunded', 45000, '', '', ''),
('OR2500006-01', 'OR2500006', 'C250005', N'Pham Quang Duy', 'A250000', N'Nguyen Thi Admin', '0516 714 784', N'202 Hai Ba Trung, Ho Chi Minh City', '2025-08-10 19:00:00', '978-604-1-00475-7', N'Cho Tôi Xin Một Vé Đi Tuổi Thơ', 1, 'COD', 'Paid', 'Delivered', 80000, '', '', ''),
('OR2500007-01', 'OR2500007', 'C250006', N'Hoang Thi Mai', 'A250000', N'Nguyen Thi Admin', '0241 920 646', N'303 Pham Ngu Lao, Ho Chi Minh City', '2025-09-08 19:00:00', '978-604-2-03054-0', N'Dế Mèn Phiêu Lưu Ký', 1, 'COD', 'Paid', 'Delivered', 45000, '', '', ''),
('OR2500008-01', 'OR2500008', 'C250007', N'Do Thanh Danh', 'A250000', N'Nguyen Thi Admin', '0923 461 234', N'404 Bui Vien, Ho Chi Minh City', '2025-10-05 19:00:00', '978-604-1-00475-7', N'Cho Tôi Xin Một Vé Đi Tuổi Thơ', 1, 'COD', 'Paid', 'Delivered', 80000, '', '', ''),
('OR2500009-01', 'OR2500009', 'C250008', N'Nguyen Pham Bao Duy', 'A250000', N'Nguyen Thi Admin', '0856 223 566', N'505 Dong Khoi, Ho Chi Minh City', '2025-11-01 19:00:00', '978-604-2-03054-0', N'Dế Mèn Phiêu Lưu Ký', 1, 'COD', 'Not Paid', 'Pending', 45000, '', '', '');
