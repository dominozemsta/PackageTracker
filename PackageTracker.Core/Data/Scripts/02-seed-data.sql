INSERT INTO PackageStatuses (Name) VALUES 
('Zarejestrowana'), ('W drodze'), ('W doręczeniu'), ('Odebrana'), ('Anulowana');

INSERT INTO CarrierServices (Name, Description, Price) VALUES 
('Standard', 'Przesyłka krajowa do 3 dni', 15.99),
('Express', 'Dostawa następnego dnia', 29.99),
('International', 'Przesyłka międzynarodowa', 89.00);

INSERT INTO Carriers (Name, Email, PhoneNumber, IsActive) VALUES 
('DHL', 'contact@dhl.pl', '111222333', 1),
('InPost', 'biuro@inpost.pl', '444555666', 1);

INSERT INTO CarrierSupportedServices (CarrierId, ServiceId) VALUES (1,1), (1,2), (2,1);