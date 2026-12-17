PRAGMA foreign_keys = ON;

CREATE TABLE Families (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    InviteCode TEXT NOT NULL UNIQUE
);

CREATE TABLE Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName TEXT NOT NULL,
    Email TEXT NOT NULL UNIQUE,
    PasswordHash TEXT NOT NULL,
    Role TEXT NOT NULL DEFAULT 'User',
    FamilyId INTEGER,
    FOREIGN KEY (FamilyId) REFERENCES Families(Id)
);

CREATE TABLE ShoppingItems (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    FamilyId INTEGER NOT NULL,
    Name TEXT NOT NULL,
    Quantity INTEGER DEFAULT 1,
    Category TEXT DEFAULT '',
    IsPurchased INTEGER DEFAULT 0,
    PurchasedAt INTEGER,
    FOREIGN KEY (FamilyId) REFERENCES Families(Id)
);

CREATE INDEX Users_FamilyId ON Users(FamilyId);

CREATE INDEX ShoppingItems_FamilyId ON ShoppingItems(FamilyId);