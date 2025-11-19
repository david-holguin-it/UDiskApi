 
use [UDiskManage]
go
  
Delete from  dbo.SystemDictionary  where Code like '111%' 
-- Initialize data dictionary
INSERT INTO dbo.SystemDictionary (
   Code, -- Dictionary code; unique key, three digits for first level
   Value, -- Dictionary value
   Extend, -- Extended value; reserved
   Description, -- Description
   International
)
select  N'111', N'U盘管理系统',null,N'111-U盘管理系统,该系统所有的数据字典均在111节点之下'
,N'{"zh-cn":"U盘管理系统","en-us":"Form System","th-th":""}'
union all
select  N'111001', N'Status',null,N'Status, common status node'
,N'{"zh-cn":"状态","en-us":"Status","th-th":""}'
union all
select  N'111001001', N'Registered',null,N'Registered'
,N'{"zh-cn":"已注册","en-us":"Registered","th-th":""}'
union all
select  N'111001002', N'Outed',null,N'Outed'
,N'{"zh-cn":"已出库","en-us":"Outed","th-th":""}'
union all
select  N'111001003', N'Returned',null,N'Returned'
,N'{"zh-cn":"已返仓","en-us":"Returned","th-th":""}'
union all
select  N'111001004', N'Scrapped',null,N'Scrapped'
,N'{"zh-cn":"已报废","en-us":"Scrapped","th-th":""}'
union all
select  N'111001005', N'Formatted',null,N'Formatted'
,N'{"zh-cn":"已格式化","en-us":"Formatted","th-th":""}'
 union all
select  N'111001006', N'Lost',null,N'Lost'
,N'{"zh-cn":"已遗失","en-us":"Lost","th-th":""}'
  
   
 
