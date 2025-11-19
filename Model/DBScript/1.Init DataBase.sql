use [master]
go

create database [UDiskManage]
go

use [UDiskManage]
go

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SystemDictionary]') 
AND type in (N'U')) DROP TABLE [dbo].[SystemDictionary];
CREATE TABLE [dbo].[SystemDictionary](
    Id bigint IDENTITY(1,1), 
    Code NVARCHAR(255) NOT NULL,
    Value NVARCHAR(255) NOT NULL,
    Extend NVARCHAR(2000),
	International NVARCHAR(1000),
    Description NVARCHAR(255),
    IsDeleted bit default(0) NOT NULL,
	Sq INT default(1),
	IsEnabled bit DEFAULT(1),
    DeletionUser bigint,
    DeletionDateTime DATETIME,
    CreationUser bigint,
    CreationDateTime DATETIME DEFAULT  getdate(),
    LastModifyUser bigint,
    LastModifyDateTime DATETIME,
    PRIMARY KEY (Id)
);

EXEC sp_addextendedproperty 'MS_Description', 'System dictionary table;', 'SCHEMA', dbo, 'table', SystemDictionary, null, null;
EXEC sp_addextendedproperty 'MS_Description', 'Id;Primary key, auto-increment', 'SCHEMA', dbo, 'table', SystemDictionary, 'column', Id;
EXEC sp_addextendedproperty 'MS_Description', 'Dictionary code; unique key, three digits for first level', 'SCHEMA', dbo, 'table', SystemDictionary, 'column', Code;
EXEC sp_addextendedproperty 'MS_Description', 'Dictionary value', 'SCHEMA', dbo, 'table', SystemDictionary, 'column', Value;
EXEC sp_addextendedproperty 'MS_Description', 'Extended value; reserved', 'SCHEMA', dbo, 'table', SystemDictionary, 'column', Extend;
EXEC sp_addextendedproperty 'MS_Description', 'Internationalization info', 'SCHEMA', dbo, 'table', SystemDictionary, 'column', International;
EXEC sp_addextendedproperty 'MS_Description', 'Description', 'SCHEMA', dbo, 'table', SystemDictionary, 'column', Description;
EXEC sp_addextendedproperty 'MS_Description', 'Is deleted; not deleted by default', 'SCHEMA', dbo, 'table', SystemDictionary, 'column', IsDeleted;
EXEC sp_addextendedproperty 'MS_Description', 'Sequence number; sorting sequence, default is the same', 'SCHEMA', dbo, 'table', SystemDictionary, 'column', Sq;
EXEC sp_addextendedproperty 'MS_Description', 'Is enabled; enabled by default', 'SCHEMA', dbo, 'table', SystemDictionary, 'column', IsEnabled;
EXEC sp_addextendedproperty 'MS_Description', 'Deleted by; reserved for audit field', 'SCHEMA', dbo, 'table', SystemDictionary, 'column', DeletionUser;
EXEC sp_addextendedproperty 'MS_Description', 'Deletion time; reserved for audit field', 'SCHEMA', dbo, 'table', SystemDictionary, 'column', DeletionDateTime;
EXEC sp_addextendedproperty 'MS_Description', 'Created by; reserved for audit field', 'SCHEMA', dbo, 'table', SystemDictionary, 'column', CreationUser;
EXEC sp_addextendedproperty 'MS_Description', 'Creation time; default is current time', 'SCHEMA', dbo, 'table', SystemDictionary, 'column', CreationDateTime;
EXEC sp_addextendedproperty 'MS_Description', 'Last modified by; reserved for audit field', 'SCHEMA', dbo, 'table', SystemDictionary, 'column', LastModifyUser;
EXEC sp_addextendedproperty 'MS_Description', 'Last modified time; reserved for audit field', 'SCHEMA', dbo, 'table', SystemDictionary, 'column', LastModifyDateTime;
go
 

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[[SystemLog]]') AND type in (N'U')) DROP TABLE [dbo].[SystemLog];
CREATE TABLE [dbo].[SystemLog](
	[Id] [bigint] IDENTITY(1,1) NOT NULL,
	[TraceId] [nvarchar](255) NULL,
	[Action] [nvarchar](255) NULL,
	[Badge] [nvarchar](255) NULL,
	[Status] [nvarchar](255) NULL,
	[Message] [text] NULL,
	[StackTrace] [text] NULL,
	[LogDate] [datetime] NULL,
	[RequestDateTime] [datetime] NULL,
	[CreationUser] [nvarchar](255) NULL,
	[CreationDateTime] [datetime] NULL,
	[ElapsedMilliseconds] [bigint] NULL,
	[Method] [nvarchar](255) NULL,
	[RequestParam] [text] NULL,
	[ResponseText] [text] NULL,
 CONSTRAINT [PK__SystemLo__3214EC0721E42BC3] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

ALTER TABLE [dbo].[SystemLog] ADD  CONSTRAINT [DF__SystemLog__Creat__40C49C62]  DEFAULT (getdate()) FOR [CreationDateTime]
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Id;Primary key, auto-increment' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'SystemLog', @level2type=N'COLUMN',@level2name=N'Id'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'TraceId' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'SystemLog', @level2type=N'COLUMN',@level2name=N'TraceId'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Request action' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'SystemLog', @level2type=N'COLUMN',@level2name=N'Action'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Operator user' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'SystemLog', @level2type=N'COLUMN',@level2name=N'Badge'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Request status' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'SystemLog', @level2type=N'COLUMN',@level2name=N'Status'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Error message' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'SystemLog', @level2type=N'COLUMN',@level2name=N'Message'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Stack trace' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'SystemLog', @level2type=N'COLUMN',@level2name=N'StackTrace'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Log time' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'SystemLog', @level2type=N'COLUMN',@level2name=N'LogDate'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Request time' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'SystemLog', @level2type=N'COLUMN',@level2name=N'RequestDateTime'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Created by; reserved for audit field' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'SystemLog', @level2type=N'COLUMN',@level2name=N'CreationUser'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Creation time; default is current time' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'SystemLog', @level2type=N'COLUMN',@level2name=N'CreationDateTime'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Elapsed time (ms)' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'SystemLog', @level2type=N'COLUMN',@level2name=N'ElapsedMilliseconds'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Request method' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'SystemLog', @level2type=N'COLUMN',@level2name=N'Method'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Request parameters' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'SystemLog', @level2type=N'COLUMN',@level2name=N'RequestParam'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Response information' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'SystemLog', @level2type=N'COLUMN',@level2name=N'ResponseText'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'System log table;' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'SystemLog'
GO



IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UDisk]') AND type in (N'U')) DROP TABLE [dbo].[UDisk];
CREATE TABLE [dbo].[UDisk](
	[Id] [bigint] IDENTITY(1,1) NOT NULL,
	[PlantArea] [nvarchar](100) NULL,
	[UDiskSerialNo] [nvarchar](100) NULL,
	[UType] [nvarchar](50) NULL,
	[RegisterDate] [datetime] NULL,
	[GetDate] [datetime] NULL,
	[KeepBadge] [nvarchar](50) NULL,
	[KeepName] [nvarchar](150) NULL,
	[KeepDep] [nvarchar](150) NULL,
	[KeepTel] [nvarchar](50) NULL,
	[UTag] [nvarchar](100) NULL,
	[Status] [nvarchar](50) NULL,
	[StatusName] [nvarchar](50) NULL,
	[DataStatus] [int] NULL,
	[Cdt] [datetime] NULL,
	[CreateMachine] [nvarchar](500) NULL,
	 PRIMARY KEY (Id)
) 

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Primary key ID' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDisk', @level2type=N'COLUMN',@level2name=N'Id'
GO 
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'PlantArea' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDisk', @level2type=N'COLUMN',@level2name=N'PlantArea'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'U disk hardware ID' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDisk', @level2type=N'COLUMN',@level2name=N'UDiskSerialNo'
GO 
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'U disk type' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDisk', @level2type=N'COLUMN',@level2name=N'UType'
GO 
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Registration date' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDisk', @level2type=N'COLUMN',@level2name=N'RegisterDate'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Receive date' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDisk', @level2type=N'COLUMN',@level2name=N'GetDate'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Keeper badge number' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDisk', @level2type=N'COLUMN',@level2name=N'KeepBadge'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Keeper name' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDisk', @level2type=N'COLUMN',@level2name=N'KeepName'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Keeper department' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDisk', @level2type=N'COLUMN',@level2name=N'KeepDep'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Keeper phone' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDisk', @level2type=N'COLUMN',@level2name=N'KeepTel'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'U disk tag' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDisk', @level2type=N'COLUMN',@level2name=N'UTag'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Status' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDisk', @level2type=N'COLUMN',@level2name=N'Status'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Status name' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDisk', @level2type=N'COLUMN',@level2name=N'StatusName'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Data status' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDisk', @level2type=N'COLUMN',@level2name=N'DataStatus'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Creation time' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDisk', @level2type=N'COLUMN',@level2name=N'Cdt'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Registration PC' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDisk', @level2type=N'COLUMN',@level2name=N'CreateMachine'
GO



IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UDiskInoutRecord]') AND type in (N'U')) DROP TABLE [dbo].[UDiskInoutRecord];
Begin
	CREATE TABLE UDiskInoutRecord (
		Id bigint IDENTITY(1,1) NOT NULL,
		PlantArea nvarchar(50)  NULL,
		UDiskSerialNo nvarchar(100)  NULL,
		OpType nvarchar(50)  NULL,
		OldKeepBadge nvarchar(50)  NULL,
		OldKeepName nvarchar(150)  NULL,
		OldKeepDep nvarchar(150)  NULL,
		OldKeepTel nvarchar(50)  NULL,
		OldStatus nvarchar(50)  NULL,
		OldStatusName nvarchar(50)  NULL,
		NewKeepBadge nvarchar(50)  NULL,
		NewKeepName nvarchar(150)  NULL,
		NewKeepDep nvarchar(150)  NULL,
		NewKeepTel nvarchar(50)  NULL,
		NewStatus nvarchar(50)  NULL,
		NewStatusName nvarchar(50)  NULL,
		CreateMachine nvarchar(50)  NULL,
		Cdt datetime NULL,
		PRIMARY KEY (Id)
	);
end
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Primary key ID' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDiskInoutRecord', @level2type=N'COLUMN',@level2name=N'Id';
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'PlantArea' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDiskInoutRecord', @level2type=N'COLUMN',@level2name=N'PlantArea'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'U disk hardware ID' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDiskInoutRecord', @level2type=N'COLUMN',@level2name=N'UDiskSerialNo';
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Operation type' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDiskInoutRecord', @level2type=N'COLUMN',@level2name=N'OpType';
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Old keeper badge number', @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDiskInoutRecord', @level2type=N'COLUMN',@level2name=N'OldKeepBadge';
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Old keeper name', @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDiskInoutRecord', @level2type=N'COLUMN',@level2name=N'OldKeepName';
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Old keeper department', @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDiskInoutRecord', @level2type=N'COLUMN',@level2name=N'OldKeepDep';
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Old keeper phone', @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDiskInoutRecord', @level2type=N'COLUMN',@level2name=N'OldKeepTel';
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Old status', @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDiskInoutRecord', @level2type=N'COLUMN',@level2name=N'OldStatus';
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Old status name', @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDiskInoutRecord', @level2type=N'COLUMN',@level2name=N'OldStatusName';
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'New keeper badge number', @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDiskInoutRecord', @level2type=N'COLUMN',@level2name=N'NewKeepBadge';
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'New keeper name', @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDiskInoutRecord', @level2type=N'COLUMN',@level2name=N'NewKeepName';
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'New keeper department', @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDiskInoutRecord', @level2type=N'COLUMN',@level2name=N'NewKeepDep';
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'New keeper phone', @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDiskInoutRecord', @level2type=N'COLUMN',@level2name=N'NewKeepTel';
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'New status', @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDiskInoutRecord', @level2type=N'COLUMN',@level2name=N'NewStatus';
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'New status name', @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDiskInoutRecord', @level2type=N'COLUMN',@level2name=N'NewStatusName';
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Registration PC', @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDiskInoutRecord', @level2type=N'COLUMN',@level2name=N'CreateMachine';
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Creation time', @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDiskInoutRecord', @level2type=N'COLUMN',@level2name=N'Cdt';
GO  


IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UDiskScanRecord]') AND type in (N'U')) DROP TABLE [dbo].[UDiskScanRecord];
Begin
	
	CREATE TABLE UDiskScanRecord (
		Id bigint IDENTITY(1,1) NOT NULL,
		PlantArea nvarchar(50) NULL,
		UDiskSerialNo nvarchar(100) NULL,
		ScanSTime datetime NULL,
		ScanETime datetime NULL,
		ScanResult nvarchar(500) NULL,
		ScanDetail ntext  NULL,
		Cdt datetime NULL,
		CreateMachine nvarchar(500) NULL,
		PRIMARY KEY (Id)
	);
end

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Primary key ID' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDiskScanRecord', @level2type=N'COLUMN',@level2name=N'Id'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'PlantArea', @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDiskScanRecord', @level2type=N'COLUMN',@level2name=N'PlantArea';
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'U disk hardware ID', @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDiskScanRecord', @level2type=N'COLUMN',@level2name=N'UDiskSerialNo';
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Scan start time', @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDiskScanRecord', @level2type=N'COLUMN',@level2name=N'ScanSTime';
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Scan end time', @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDiskScanRecord', @level2type=N'COLUMN',@level2name=N'ScanETime';
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Scan result', @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDiskScanRecord', @level2type=N'COLUMN',@level2name=N'ScanResult';
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Scan detail', @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDiskScanRecord', @level2type=N'COLUMN',@level2name=N'ScanDetail';
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Creation time', @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDiskScanRecord', @level2type=N'COLUMN',@level2name=N'Cdt';
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Registration PC', @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'UDiskScanRecord', @level2type=N'COLUMN',@level2name=N'CreateMachine';
GO
 