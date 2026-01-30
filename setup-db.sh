DB_NAME="task2"
SERVER="localhost,1433"
USER="sa"
PASS="VeryStrong!Passw0rd"

echo "Wiping and recreating Database: $DB_NAME..."

# Drop and Recreate DB (The -C flag handles the certificate trust)
sqlcmd -S $SERVER -U $USER -P "$PASS" -C -Q "
    IF EXISTS (SELECT name FROM sys.databases WHERE name = '$DB_NAME') 
    BEGIN
        ALTER DATABASE [$DB_NAME] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
        DROP DATABASE [$DB_NAME];
    END
    CREATE DATABASE [$DB_NAME];
"

echo "Creating Schema and Seeding Data..."

sqlcmd -S $SERVER -U $USER -P "$PASS" -C -d $DB_NAME -Q "
CREATE TABLE Categories (
    IdCategory INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(50) NOT NULL
);

CREATE TABLE Products (
    IdProduct INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(100) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    IdCategory INT FOREIGN KEY REFERENCES Categories(IdCategory)
);

CREATE TABLE Orders (
    IdOrder INT PRIMARY KEY IDENTITY,
    CreatedAt DATETIME DEFAULT GETDATE(),
    ClientEmail NVARCHAR(100)
);

CREATE TABLE Order_Product (
    IdOrder INT FOREIGN KEY REFERENCES Orders(IdOrder),
    IdProduct INT FOREIGN KEY REFERENCES Products(IdProduct),
    Quantity INT NOT NULL,
    PRIMARY KEY (IdOrder, IdProduct)
);

INSERT INTO Categories VALUES ('Electronics'), ('Books');
INSERT INTO Products VALUES ('Laptop', 1200.00, 1), ('C# Guide', 45.00, 2);
INSERT INTO Orders (ClientEmail) VALUES ('test@example.com');
INSERT INTO Order_Product VALUES (1, 1, 1), (1, 2, 2);
"

echo "Ready! Run: dotnet run"

