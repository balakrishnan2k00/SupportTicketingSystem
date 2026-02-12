-- Create User table
CREATE TABLE [CST_User] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    [UserName] NVARCHAR(255) NOT NULL UNIQUE,
    [Email] NVARCHAR(255) NOT NULL UNIQUE,
    [PasswordHash] NVARCHAR(MAX) NOT NULL,
    [Role] NVARCHAR(50) NOT NULL,
    [CreatedAt] DATETIME2 DEFAULT GETUTCDATE()
);
GO
-- Create Ticket table
CREATE TABLE [CST_Ticket] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    [Title] NVARCHAR(255) NOT NULL,
    [Description] NVARCHAR(MAX) NOT NULL,
    [Status] NVARCHAR(50) NOT NULL,
    [CreatedAt] DATETIME2 DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 DEFAULT GETUTCDATE(),
    [CreatedByUserId] UNIQUEIDENTIFIER NOT NULL,
    [AssignedToUserId] UNIQUEIDENTIFIER NULL,
    CONSTRAINT [FK_Ticket_CreatedByUser] FOREIGN KEY ([CreatedByUserId]) REFERENCES [CST_User]([Id]),
    CONSTRAINT [FK_Ticket_AssignedToUser] FOREIGN KEY ([AssignedToUserId]) REFERENCES [CST_User]([Id])
);
GO
-- Create TicketComment table
CREATE TABLE [CST_TicketComment] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    [TicketId] UNIQUEIDENTIFIER NOT NULL,
    [UserId] UNIQUEIDENTIFIER NOT NULL,
    [CommentText] NVARCHAR(MAX) NOT NULL,
    [CreatedAt] DATETIME2 DEFAULT GETUTCDATE(),
    CONSTRAINT [FK_TicketComment_Ticket] FOREIGN KEY ([TicketId]) REFERENCES [CST_Ticket]([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_TicketComment_User] FOREIGN KEY ([UserId]) REFERENCES [CST_User]([Id])
);

-- Create indexes for better query performance
CREATE INDEX [IX_Ticket_CreatedByUserId] ON [CST_Ticket]([CreatedByUserId]);
CREATE INDEX [IX_Ticket_AssignedToUserId] ON [CST_Ticket]([AssignedToUserId]);
CREATE INDEX [IX_TicketComment_TicketId] ON [CST_TicketComment]([TicketId]);
CREATE INDEX [IX_TicketComment_UserId] ON [CST_TicketComment]([UserId]);