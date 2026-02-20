USE [emr_reference_data]
GO

/****** Object:  Table [dbo].[c3_ed]    Script Date: 2/20/2026 8:40:59 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[c3_ed](
	[edid] [bigint] NOT NULL,
	[exception_reference_id] [varchar](max) NULL,
	[exception_module] [varchar](max) NULL,
	[exception_page] [varchar](max) NULL,
	[exception_from_user_id] [int] NULL,
	[exception_procedure] [varchar](max) NULL,
	[exception_original_msg] [varchar](max) NULL,
	[exception_stack_trace] [varchar](max) NULL,
	[replication_guid] [uniqueidentifier] NOT NULL,
	[row_version] [timestamp] NOT NULL,
	[timestamp] [datetime] NOT NULL,
 CONSTRAINT [pk_c3_ed] PRIMARY KEY CLUSTERED 
(
	[edid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

ALTER TABLE [dbo].[c3_ed] ADD  CONSTRAINT [df_c3_ed_replication_guid]  DEFAULT (newid()) FOR [replication_guid]
GO

ALTER TABLE [dbo].[c3_ed] ADD  DEFAULT (getdate()) FOR [timestamp]
GO


/****** Object:  StoredProcedure [dbo].[sp_c3_ed_add]    Script Date: 2/20/2026 8:41:16 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_c3_ed_add]
    @exception_reference_id VARCHAR(MAX) = NULL,
    @exception_module VARCHAR(MAX) = NULL,
    @exception_page VARCHAR(MAX) = NULL,
    @exception_from_user_id INT = NULL,
    @exception_procedure VARCHAR(MAX) = NULL,
    @exception_original_msg VARCHAR(MAX) = NULL,
    @exception_stack_trace VARCHAR(MAX) = NULL,
    @ed_id BIGINT OUTPUT,
    @status INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @inserted_id TABLE (edid BIGINT);
    
    INSERT INTO dbo.c3_ed (
        edid,
        exception_reference_id,
        exception_module,
        exception_page,
        exception_from_user_id,
        exception_procedure,
        exception_original_msg,
        exception_stack_trace,
        replication_guid,
        timestamp
    )
    OUTPUT INSERTED.edid INTO @inserted_id
    VALUES (
        NEXT VALUE FOR dbo.seq_ed_id,
        @exception_reference_id,
        @exception_module,
        @exception_page,
        @exception_from_user_id,
        @exception_procedure,
        @exception_original_msg,
        @exception_stack_trace,
        NEWID(),
        GETDATE()
    );
    
    SELECT @ed_id = edid FROM @inserted_id;
    SET @status = @ed_id;
END;
GO
