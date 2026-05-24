CREATE TABLE users
(
	id INT PRIMARY KEY IDENTITY(1,1),
	username VARCHAR(MAX) NULL,
	password VARCHAR(MAX) NULL,
	status VARCHAR(MAX) NULL,
	data_created DATE NULL
)

INSERT INTO users (username, password, status, data_created) VALUES('admin', 'admin123', 'Admin', '2026-04-25')

SELECT * FROM users

CREATE TABLE categories
(
	id INT PRIMARY KEY IDENTITY(1,1),
	category VARCHAR(MAX) NULL,
	status VARCHAR(MAX) NULL,
	date_insert DATE NULL
)

SELECT * FROM categories