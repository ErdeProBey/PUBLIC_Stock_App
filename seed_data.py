import sqlite3
from datetime import datetime

from pathlib import Path

db_path = Path(__file__).parent / "poketrade.db"


conn = sqlite3.connect(db_path)
cur = conn.cursor()

now = datetime.utcnow().isoformat()

# Alle data verwijderen
cur.execute("DELETE FROM ProductVerkopen")
cur.execute("DELETE FROM ProductInkopen")
cur.execute("DELETE FROM Products")
cur.execute("DELETE FROM Websites")
cur.execute("DELETE FROM PaymentMethods")
cur.execute("DELETE FROM Emails")
cur.execute("DELETE FROM Addresses")

conn.commit()

# Voeg testdata toe voor Website
cur.execute("INSERT INTO Websites (Name, Url, CreatedAt, UpdatedAt) VALUES (?, ?, ?, ?)", ("Cardmarket", "https://www.cardmarket.com", now, now))
cur.execute("INSERT INTO Websites (Name, Url, CreatedAt, UpdatedAt) VALUES (?, ?, ?, ?)", ("Bol.com", "https://www.bol.com", now, now))

# Voeg testdata toe voor PaymentMethod
cur.execute("INSERT INTO PaymentMethods (Name, CreatedAt, UpdatedAt) VALUES (?, ?, ?)", ("PayPal", now, now))
cur.execute("INSERT INTO PaymentMethods (Name, CreatedAt, UpdatedAt) VALUES (?, ?, ?)", ("iDEAL", now, now))

# Voeg testdata toe voor Email
cur.execute("INSERT INTO Emails (Address, CreatedAt, UpdatedAt) VALUES (?, ?, ?)", ("ash@pokemon.com", now, now))
cur.execute("INSERT INTO Emails (Address, CreatedAt, UpdatedAt) VALUES (?, ?, ?)", ("misty@pokemon.com", now, now))

# Voeg testdata toe voor Address
cur.execute("INSERT INTO Addresses (Name, City, Country, CreatedAt, UpdatedAt) VALUES (?, ?, ?, ?, ?)", ("Ash Ketchum", "Pallet Town", "Kanto", now, now))
cur.execute("INSERT INTO Addresses (Name, City, Country, CreatedAt, UpdatedAt) VALUES (?, ?, ?, ?, ?)", ("Misty", "Cerulean City", "Kanto", now, now))

# Voeg testdata toe voor Product
cur.execute("INSERT INTO Products (SKU, Name, Description, CreatedAt, UpdatedAt) VALUES (?, ?, ?, ?, ?)", ("POKE001", "Charizard VMAX", "Zeldzame kaart", now, now))
cur.execute("INSERT INTO Products (SKU, Name, Description, CreatedAt, UpdatedAt) VALUES (?, ?, ?, ?, ?)", ("POKE002", "Pikachu", "Promo kaart", now, now))

# Ophalen van IDs voor relaties
cur.execute("SELECT Id FROM Products WHERE SKU = ?", ("POKE001",))
product1_id = cur.fetchone()[0]
cur.execute("SELECT Id FROM Products WHERE SKU = ?", ("POKE002",))
product2_id = cur.fetchone()[0]

cur.execute("SELECT Id FROM Websites WHERE Name = ?", ("Cardmarket",))
website1_id = cur.fetchone()[0]
cur.execute("SELECT Id FROM Websites WHERE Name = ?", ("Bol.com",))
website2_id = cur.fetchone()[0]

cur.execute("SELECT Id FROM PaymentMethods WHERE Name = ?", ("PayPal",))
payment1_id = cur.fetchone()[0]
cur.execute("SELECT Id FROM PaymentMethods WHERE Name = ?", ("iDEAL",))
payment2_id = cur.fetchone()[0]

cur.execute("SELECT Id FROM Emails WHERE Address = ?", ("ash@pokemon.com",))
email1_id = cur.fetchone()[0]
cur.execute("SELECT Id FROM Emails WHERE Address = ?", ("misty@pokemon.com",))
email2_id = cur.fetchone()[0]

cur.execute("SELECT Id FROM Addresses WHERE Name = ?", ("Ash Ketchum",))
address1_id = cur.fetchone()[0]
cur.execute("SELECT Id FROM Addresses WHERE Name = ?", ("Misty",))
address2_id = cur.fetchone()[0]

# Voeg testdata toe voor ProductInkoop
cur.execute("""
    INSERT INTO ProductInkopen 
    (ProductId, WebsiteId, PaymentMethodId, EmailId, AddressId, Price, Currency, Quantity, Location, PurchaseDate, Notes, CreatedAt, UpdatedAt) 
    VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)
    """, (product1_id, website1_id, payment1_id, email1_id, address1_id, 50.00, "EUR", 2, "Kast", now, "Eerste inkoop", now, now))

cur.execute("""
    INSERT INTO ProductInkopen 
    (ProductId, WebsiteId, PaymentMethodId, EmailId, AddressId, Price, Currency, Quantity, Location, PurchaseDate, Notes, CreatedAt, UpdatedAt) 
    VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)
    """, (product2_id, website1_id, payment1_id, email1_id, address1_id, 100.00, "EUR", 2, "Kast", now, "Eerste inkoop", now, now))
    
cur.execute("""
    INSERT INTO ProductInkopen 
    (ProductId, WebsiteId, PaymentMethodId, EmailId, AddressId, Price, Currency, Quantity, Location, PurchaseDate, Notes, CreatedAt, UpdatedAt) 
    VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)
    """, (product2_id, website2_id, payment2_id, email2_id, address2_id, 10.00, "EUR", 5, "Doos", now, "Tweede inkoop", now, now))

# Voeg testdata toe voor ProductVerkoop
cur.execute("""
    INSERT INTO ProductVerkopen 
    (ProductId, VerkoopPrijs, Currency, AantalVerkocht, VerkoopLocatie, Notes, VerkoopDatum, CreatedAt, UpdatedAt) 
    VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?)
    """, (product1_id, 75.00, "EUR", 1, "Online", "Verkocht aan Brock", now, now, now))
cur.execute("""
    INSERT INTO ProductVerkopen 
    (ProductId, VerkoopPrijs, Currency, AantalVerkocht, VerkoopLocatie, Notes, VerkoopDatum, CreatedAt, UpdatedAt) 
    VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?)
    """, (product2_id, 15.00, "EUR", 2, "Beurs", "Verkocht aan Jessie", now, now, now))

conn.commit()
conn.close()

print("Testdata succesvol toegevoegd aan poketrade.db!")