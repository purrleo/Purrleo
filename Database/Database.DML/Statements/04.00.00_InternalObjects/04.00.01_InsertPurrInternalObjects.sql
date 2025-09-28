use Purrleo;
-- -------------------------------------------------------------------
-- 04.00.01_InsertPurrInternalObjects 								--
-- -------------------------------------------------------------------
-- © Purrleo											21.07.2024	--
-- Description:														--
-- Insert Internal Objects!											--
-- -------------------------------------------------------------------
insert into PurrInternalObjects (ItoLmDate,ItoSDesc,ItoDesc,ItoExternalId,ItoType)
select	current_timestamp(),ItoSDesc,ItoDesc,ItoExternalId,ItoType
from (
	-- -------------------------------------------------------------------
	-- TABLES...														--
	-- -------------------------------------------------------------------

	-- -------------------------------------------------------------------
	-- 01.00.00_InternalObjects											--
	-- -------------------------------------------------------------------
    select 'PURR001000' as ItoSDesc, 'PURRINTERNALOBJECTS'  as ItoDesc, '01.00.01' as ItoExternalId, 'TABLE' as ItoType from dual union

    -- -------------------------------------------------------------------
	-- 01.01.00_ErrorManagement											--
	-- -------------------------------------------------------------------
    select 'PURR001100' as ItoSDesc, 'PURRERRORLOG'     as ItoDesc, '01.01.01' as ItoExternalId, 'TABLE' as ItoType from dual union

    -- -------------------------------------------------------------------
	-- 01.02.00_FoundationData										    --
	-- -------------------------------------------------------------------
    select 'PURR001200' as ItoSDesc, 'PURRLANGUAGES'    as ItoDesc, '01.02.01' as ItoExternalId, 'TABLE' as ItoType from dual union
    select 'PURR001201' as ItoSDesc, 'PURRFILETYPES'    as ItoDesc, '01.02.02' as ItoExternalId, 'TABLE' as ItoType from dual union
    select 'PURR001202' as ItoSDesc, 'PURRLOGTYPES'     as ItoDesc, '01.02.11' as ItoExternalId, 'TABLE' as ItoType from dual union
    select 'PURR001203' as ItoSDesc, 'PURRLOGS'         as ItoDesc, '01.02.12' as ItoExternalId, 'TABLE' as ItoType from dual union
    select 'PURR001204' as ItoSDesc, 'PURRLOVS'         as ItoDesc, '01.02.21' as ItoExternalId, 'TABLE' as ItoType from dual union
    select 'PURR001205' as ItoSDesc, 'PURRLOVVALUES'    as ItoDesc, '01.02.22' as ItoExternalId, 'TABLE' as ItoType from dual union

    -- -------------------------------------------------------------------
	-- 01.03.00_Details										            --
	-- -------------------------------------------------------------------
    select 'PURR001300' as ItoSDesc, 'PURRDETAILSCOPES'     as ItoDesc, '01.03.01' as ItoExternalId, 'TABLE' as ItoType from dual union
    select 'PURR001301' as ItoSDesc, 'PURRDETAILTYPEGROUPS' as ItoDesc, '01.03.02' as ItoExternalId, 'TABLE' as ItoType from dual union
    select 'PURR001302' as ItoSDesc, 'PURRDETAILTYPES'      as ItoDesc, '01.03.03' as ItoExternalId, 'TABLE' as ItoType from dual union
    select 'PURR001303' as ItoSDesc, 'PURRDETAILS'          as ItoDesc, '01.03.04' as ItoExternalId, 'TABLE' as ItoType from dual union

    -- -------------------------------------------------------------------
	-- 01.04.00_Events										            --
	-- -------------------------------------------------------------------
    select 'PURR001400' as ItoSDesc, 'PURREVENTSCOPES'  as ItoDesc, '01.04.01' as ItoExternalId, 'TABLE' as ItoType from dual union
    select 'PURR001401' as ItoSDesc, 'PURREVENTTYPES'   as ItoDesc, '01.04.02' as ItoExternalId, 'TABLE' as ItoType from dual union
    select 'PURR001402' as ItoSDesc, 'PURREVENTSTATES'  as ItoDesc, '01.04.03' as ItoExternalId, 'TABLE' as ItoType from dual union
    select 'PURR001403' as ItoSDesc, 'PURREVENTS'       as ItoDesc, '01.04.04' as ItoExternalId, 'TABLE' as ItoType from dual union
    
    -- -------------------------------------------------------------------
	-- 01.05.00_Mails									                --
	-- -------------------------------------------------------------------
    select 'PURR001500' as ItoSDesc, 'PURRMAILSENDERS'  as ItoDesc, '01.05.01' as ItoExternalId, 'TABLE' as ItoType from dual union
    select 'PURR001501' as ItoSDesc, 'PURRMAILTYPES'    as ItoDesc, '01.05.02' as ItoExternalId, 'TABLE' as ItoType from dual union
    select 'PURR001502' as ItoSDesc, 'PURRMAILS'        as ItoDesc, '01.05.03' as ItoExternalId, 'TABLE' as ItoType from dual union

    -- -------------------------------------------------------------------
	-- 01.06.00_Profiles									            --
	-- -------------------------------------------------------------------
    select 'PURR001601' as ItoSDesc, 'PURRPROFILETYPES'         as ItoDesc, '01.06.01' as ItoExternalId, 'TABLE' as ItoType from dual union
    select 'PURR001602' as ItoSDesc, 'PURRPROFILES'             as ItoDesc, '01.06.02' as ItoExternalId, 'TABLE' as ItoType from dual union
    select 'PURR001610' as ItoSDesc, 'PURRPROFILEACTIONTYPES'   as ItoDesc, '01.06.10' as ItoExternalId, 'TABLE' as ItoType from dual union
    select 'PURR001611' as ItoSDesc, 'PURRPROFILEACTIONS'       as ItoDesc, '01.06.11' as ItoExternalId, 'TABLE' as ItoType from dual union

    -- -------------------------------------------------------------------
	-- 01.07.00_Profiles									            --
	-- -------------------------------------------------------------------
    select 'PURR001701' as ItoSDesc, 'PURRWEBSESSIONTYPES'  as ItoDesc, '01.07.01' as ItoExternalId, 'TABLE' as ItoType from dual union
    select 'PURR001702' as ItoSDesc, 'PURRWEBSESSIONS'      as ItoDesc, '01.07.02' as ItoExternalId, 'TABLE' as ItoType from dual union
    select 'PURR001703' as ItoSDesc, 'PURRWEBSLOGS'         as ItoDesc, '01.07.03' as ItoExternalId, 'TABLE' as ItoType from dual union

	-- -------------------------------------------------------------------
	-- PROGRAMS...														--
	-- -------------------------------------------------------------------

    -- -------------------------------------------------------------------
	-- 02.00.00_Error								                    --
	-- -------------------------------------------------------------------
    select 'PURR002001' as ItoSDesc, 'HANDLEERROR'  as ItoDesc, '02.00.01' as ItoExternalId, 'PROCEDURE' as ItoType from dual union
    select 'PURR002002' as ItoSDesc, 'THROWERROR'   as ItoDesc, '02.00.02' as ItoExternalId, 'PROCEDURE' as ItoType from dual union

    -- -------------------------------------------------------------------
	-- 02.01.00_Functions								                --
	-- -------------------------------------------------------------------
    select 'PURR002101' as ItoSDesc, 'MAXDATE'          as ItoDesc, '02.01.01' as ItoExternalId, 'FUNCTION' as ItoType from dual union
    select 'PURR002102' as ItoSDesc, 'MINDATE'          as ItoDesc, '02.01.02' as ItoExternalId, 'FUNCTION' as ItoType from dual union
    select 'PURR002103' as ItoSDesc, 'GETUUID'          as ItoDesc, '02.01.03' as ItoExternalId, 'FUNCTION' as ItoType from dual union
    select 'PURR002104' as ItoSDesc, 'ISINLIST'         as ItoDesc, '02.01.04' as ItoExternalId, 'FUNCTION' as ItoType from dual union
    select 'PURR002105' as ItoSDesc, 'GENERATENEWGUID'  as ItoDesc, '02.01.05' as ItoExternalId, 'FUNCTION' as ItoType from dual union
    select 'PURR002111' as ItoSDesc, 'GETPTYID'         as ItoDesc, '02.01.11' as ItoExternalId, 'FUNCTION' as ItoType from dual union
    select 'PURR002112' as ItoSDesc, 'GETPROID'         as ItoDesc, '02.01.12' as ItoExternalId, 'FUNCTION' as ItoType from dual union
    select 'PURR002113' as ItoSDesc, 'GETFTYID'         as ItoDesc, '02.01.13' as ItoExternalId, 'FUNCTION' as ItoType from dual union
    select 'PURR002114' as ItoSDesc, 'GETLTYID'         as ItoDesc, '02.01.14' as ItoExternalId, 'FUNCTION' as ItoType from dual union
    select 'PURR002115' as ItoSDesc, 'GETLANID'         as ItoDesc, '02.01.15' as ItoExternalId, 'FUNCTION' as ItoType from dual union
    select 'PURR002116' as ItoSDesc, 'GETDSCID'         as ItoDesc, '02.01.16' as ItoExternalId, 'FUNCTION' as ItoType from dual union
    select 'PURR002117' as ItoSDesc, 'GETDTGID'         as ItoDesc, '02.01.17' as ItoExternalId, 'FUNCTION' as ItoType from dual union
    select 'PURR002118' as ItoSDesc, 'GETDTPID'         as ItoDesc, '02.01.18' as ItoExternalId, 'FUNCTION' as ItoType from dual union
    select 'PURR002119' as ItoSDesc, 'GETESCID'         as ItoDesc, '02.01.19' as ItoExternalId, 'FUNCTION' as ItoType from dual union
    select 'PURR002120' as ItoSDesc, 'GETETYID'         as ItoDesc, '02.01.20' as ItoExternalId, 'FUNCTION' as ItoType from dual union
    select 'PURR002121' as ItoSDesc, 'GETWSTID'         as ItoDesc, '02.01.21' as ItoExternalId, 'FUNCTION' as ItoType from dual union

    -- -------------------------------------------------------------------
	-- 02.02.00_Logging								                    --
	-- -------------------------------------------------------------------
    select 'PURR002200' as ItoSDesc, 'CREATELOG'    as ItoDesc, '02.02.01' as ItoExternalId, 'PROCEDURE' as ItoType from dual union

    -- -------------------------------------------------------------------
	-- 02.03.00_Web                                                     --
	-- -------------------------------------------------------------------  
    select 'PURR002321' as ItoSDesc, 'INSERTWEBLOG'             as ItoDesc, '02.03.01' as ItoExternalId, 'PROCEDURE' as ItoType from dual union
    select 'PURR002301' as ItoSDesc, 'PROFILELOGININTERNAL'     as ItoDesc, '02.03.02' as ItoExternalId, 'PROCEDURE' as ItoType from dual union
    select 'PURR002302' as ItoSDesc, 'CHECKWEBSESSIONINTERNAL'  as ItoDesc, '02.03.03' as ItoExternalId, 'PROCEDURE' as ItoType from dual union
    select 'PURR002303' as ItoSDesc, 'LOGININTERNAL'            as ItoDesc, '02.03.04' as ItoExternalId, 'PROCEDURE' as ItoType from dual union
    select 'PURR002304' as ItoSDesc, 'LOGINEXTERNAL'            as ItoDesc, '02.03.05' as ItoExternalId, 'PROCEDURE' as ItoType from dual union
    select 'PURR002311' as ItoSDesc, 'CREATEWEBSESSIONINTERNAL' as ItoDesc, '02.03.11' as ItoExternalId, 'PROCEDURE' as ItoType from dual union
    select 'PURR002312' as ItoSDesc, 'CREATEWEBSESSION'         as ItoDesc, '02.03.12' as ItoExternalId, 'PROCEDURE' as ItoType from dual union
    select 'PURR002313' as ItoSDesc, 'CHECKWEBSESSION'          as ItoDesc, '02.03.13' as ItoExternalId, 'PROCEDURE' as ItoType from dual union
    select 'PURR002314' as ItoSDesc, 'CHECKDATABASE'            as ItoDesc, '02.03.14' as ItoExternalId, 'PROCEDURE' as ItoType from dual union
    select 'PURR002315' as ItoSDesc, 'LOGOUTWEBSESSIONINTERNAL' as ItoDesc, '02.03.15' as ItoExternalId, 'PROCEDURE' as ItoType from dual union
    select 'PURR002316' as ItoSDesc, 'LOGOUTWEBSESSION'         as ItoDesc, '02.03.16' as ItoExternalId, 'PROCEDURE' as ItoType from dual union

    -- -------------------------------------------------------------------
	-- 02.04.00_ProfileManagement								        --
	-- -------------------------------------------------------------------
    select 'PURR002410' as ItoSDesc, 'CREATEPROFILEACTION'          as ItoDesc, '02.04.10' as ItoExternalId, 'PROCEDURE' as ItoType from dual union
    select 'PURR002420' as ItoSDesc, 'CREATEPROFILE'                as ItoDesc, '02.04.20' as ItoExternalId, 'PROCEDURE' as ItoType from dual union
    select 'PURR002421' as ItoSDesc, 'DELETEPROFILE'                as ItoDesc, '02.04.21' as ItoExternalId, 'PROCEDURE' as ItoType from dual union
    select 'PURR002422' as ItoSDesc, 'CHANGEPROFILEEMAIL'           as ItoDesc, '02.04.22' as ItoExternalId, 'PROCEDURE' as ItoType from dual union
    select 'PURR002423' as ItoSDesc, 'CHANGEPROFILEPASSWORD'        as ItoDesc, '02.04.23' as ItoExternalId, 'PROCEDURE' as ItoType from dual union
    select 'PURR002424' as ItoSDesc, 'UPDATEPROFILEDATA'            as ItoDesc, '02.04.24' as ItoExternalId, 'PROCEDURE' as ItoType from dual union
    select 'PURR002425' as ItoSDesc, 'GETPROFILEDATA'               as ItoDesc, '02.04.25' as ItoExternalId, 'PROCEDURE' as ItoType from dual union
    select 'PURR002426' as ItoSDesc, 'REQUESTRESETPROFILEPASSWORD'  as ItoDesc, '02.04.26' as ItoExternalId, 'PROCEDURE' as ItoType from dual union
    select 'PURR002427' as ItoSDesc, 'RESTOREPROFILE'               as ItoDesc, '02.04.27' as ItoExternalId, 'PROCEDURE' as ItoType from dual union
    select 'PURR002428' as ItoSDesc, 'SUBMITRESETPROFILEPASSWORD'   as ItoDesc, '02.04.28' as ItoExternalId, 'PROCEDURE' as ItoType from dual union
    select 'PURR002429' as ItoSDesc, 'VERIFYPROFILEEMAIL'           as ItoDesc, '02.04.29' as ItoExternalId, 'PROCEDURE' as ItoType from dual union
    select 'PURR002430' as ItoSDesc, 'GENERATEPROFILEMAIL'          as ItoDesc, '02.04.30' as ItoExternalId, 'PROCEDURE' as ItoType from dual union

    -- -------------------------------------------------------------------
	-- 02.04.00_ProfileStorage								            --
	-- -------------------------------------------------------------------    
    select 'PURR002501' as ItoSDesc, 'DOWNLOADPROFILESTORE' as ItoDesc, '02.05.01' as ItoExternalId, 'PROCEDURE' as ItoType from dual union
    select 'PURR002502' as ItoSDesc, 'UPLOADPROFILESTORE'   as ItoDesc, '02.05.02' as ItoExternalId, 'PROCEDURE' as ItoType from dual union
    select 'PURR002510' as ItoSDesc, 'GETPROFILESTOREINFO'  as ItoDesc, '02.05.10' as ItoExternalId, 'PROCEDURE' as ItoType from dual union
    select 'PURR002520' as ItoSDesc, 'DELETEPROFILESTORES'  as ItoDesc, '02.05.20' as ItoExternalId, 'PROCEDURE' as ItoType from dual union

	-- -------------------------------------------------------------------
	-- TRIGGERS...														--
	-- -------------------------------------------------------------------

    -- -------------------------------------------------------------------
	-- 03.00.00_Details								                    --
	-- -------------------------------------------------------------------  
    select 'PURR003001' as ItoSDesc, 'PURRDETINST'          as ItoDesc, '03.00.01' as ItoExternalId, 'TRIGGER' as ItoType from dual

) as InternalObjects;