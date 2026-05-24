CREATE TABLE orders
(
	id int PRIMARY KEY IDENTITY(1,1),
	customerid VARCHAR(MAX) NULL,
	productids VARCHAR(MAX) NULL,
	quantities VARCHAR(MAX) NULL,
	prices VARCHAR(MAX) NULL,
	total VARCHAR(MAX) NULL,
	data_order DATE NULL
)

SELECT * FROM orders