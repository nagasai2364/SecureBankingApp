-- Always Encrypted Setup Script
-- Run this after creating Azure SQL Database

-- Create Column Master Key in Azure Key Vault
CREATE COLUMN MASTER KEY [CMK_Banking]
WITH (
    KEY_STORE_PROVIDER_NAME = 'AZURE_KEY_VAULT',
    KEY_PATH = 'https://YOUR_KEYVAULT_NAME.vault.azure.net/keys/BankingEncryptionKey'
);

-- Create Column Encryption Key
CREATE COLUMN ENCRYPTION KEY [CEK_Banking]
WITH VALUES (
    COLUMN_MASTER_KEY = [CMK_Banking],
    ALGORITHM = 'RSA_OAEP',
    ENCRYPTED_VALUE = 0x01 -- Generated automatically by Azure
);

-- Note: Run migrations first, then encrypt columns
-- ALTER TABLE [dbo].[Accounts]
-- ALTER COLUMN [AccountNumber] NVARCHAR(50) COLLATE Latin1_General_BIN2
-- ENCRYPTED WITH (
--     COLUMN_ENCRYPTION_KEY = [CEK_Banking],
--     ENCRYPTION_TYPE = Randomized,
--     ALGORITHM = 'AEAD_AES_256_CBC_HMAC_SHA_256'
-- ) NOT NULL;

-- Sample data insert (for testing)
INSERT INTO [dbo].[Accounts] ([AccountNumber], [UserId], [AccountType], [Balance], [Currency], [IsActive], [CreatedAt])
VALUES 
('ACC1000001', 'test-user-1', 'Checking', 5000.00, 'USD', 1, GETUTCDATE()),
('ACC1000002', 'test-user-1', 'Savings', 15000.00, 'USD', 1, GETUTCDATE()),
('ACC1000003', 'test-user-2', 'Checking', 3000.00, 'USD', 1, GETUTCDATE());

PRINT 'Database setup completed successfully';
