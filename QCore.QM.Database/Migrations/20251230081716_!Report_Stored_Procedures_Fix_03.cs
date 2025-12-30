using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QCore.QM.Database.Migrations
{
    /// <inheritdoc />
    public partial class Report_Stored_Procedures_Fix_03 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            const string sp =
                """
                START TRANSACTION;

                DROP PROCEDURE IF EXISTS queue_report_by_servicepoint_with_waiting_time_sp;
                CREATE PROCEDURE `queue_report_by_servicepoint_with_waiting_time_sp`(
                	IN `StartDate` DATE,
                	IN `EndDate` DATE,
                	IN `ServicePointList` VARCHAR(1024)
                )
                BEGIN
                    SET @waitingQueueStatusType = 1;
                    SET @servingQueueStatusType = 2;
                
                	 SET @StartDateUTC = ConvertSgtToUtcTime(StartDate);
                	 SET @EndDateUTC = ConvertSgtToUtcTime(EndDate + INTERVAL 1 DAY);
                
                	 DROP TEMPORARY TABLE IF EXISTS t_FilterTable;
                	 CREATE TEMPORARY TABLE t_FilterTable AS 
                	 	SELECT * FROM json_table(servicePointList, '$[*]' 
                		  COLUMNS(
                		   guid  CHAR(36) path '$') 
                		) jt;
                
                    SELECT sp.`Name` AS ServicePointName,
                       COUNT(case when waitingTime < 10 then 1 end) AS LessThanTenMinsCount,
                       COUNT(case when waitingTime >= 10 AND waitingTime < 20 then 1 end) AS TenToTwentyMinsCount,
                       COUNT(case when waitingTime >= 20 AND waitingTime < 30 then 1 end) AS TwentyToThirtyMinsCount,
                       COUNT(case when waitingTime >= 30 AND waitingTime < 40 then 1 end) AS ThirtyToFortyMinsCount,
                       COUNT(case when waitingTime >= 40 AND waitingTime < 50 then 1 end) AS FortyToFiftyMinsCount,
                       COUNT(case when waitingTime >= 50 AND waitingTime < 60 then 1 end) AS FiftyToSixtyMinsCount,
                       COUNT(case when waitingTime >= 60 then 1 end) AS MoreThanSixtyMinsCount,
                       COUNT(*) AS Count,
                      MIN(waitingTime) AS MinTime,
                      ROUND(AVG(waitingTime),0) AS AvgTime,
                      MAX(waitingTime) AS MaxTime
                      FROM (SELECT 
                         q.Guid AS queueGuid, 
                         q.QueueNumber AS queueNumber, 		
                         qj.ServicePointId AS servicePointId,
                         @firstWaitTime := (SELECT FIRST_VALUE(TimestampUTC) 
                             OVER (PARTITION BY QueueId ORDER BY TimestampUTC) FROM QueueJourneys 
                                                                         WHERE QueueStatusId = @waitingQueueStatusType 
                                                                                 AND QueueId = q.Id 
                                                                         LIMIT 1)  
                                                                         AS firstWaitTime,
                         @firstServeTime := (SELECT FIRST_VALUE(TimestampUTC) 
                             OVER (PARTITION BY QueueId ORDER BY TimestampUTC) FROM QueueJourneys  
                                                                         WHERE QueueStatusId = @servingQueueStatusType 
                                                                                 AND QueueId = q.Id 
                                                                         LIMIT 1)  
                                                                         AS firstServeTime,
                         TIMESTAMPDIFF(MINUTE, @firstWaitTime, @firstServeTime) AS waitingTime,                                                
                         qj.TimestampUTC,
                         qst.`Description` AS queuestatustype,
                         qs.`Description` AS queueStatus
                         FROM Queues q
                         INNER JOIN QueueJourneys qj ON qj.QueueId = q.Id
                         INNER JOIN QueueStatuses qs ON qj.QueueStatusId = qs.Id
                         INNER JOIN QueueStatusType qst ON qs.QueueStatusTypeId = qst.Id
                         INNER JOIN ServicePoints sp ON qj.ServicePointId = sp.Id
                         WHERE (qst.Id = @waitingQueueStatusType OR qst.Id = @servingQueueStatusType)
                               AND (q.CreateTimeUTC >= @StartDateUTC AND q.CreateTimeUTC < @EndDateUTC)
                         GROUP BY queueGuid
                         ORDER BY queueGuid, qj.TimestampUTC ASC
                	 ) t
                	 INNER JOIN ServicePoints sp ON t.servicePointId = sp.Id
                	 WHERE waitingTime IS NOT NULL
                           AND ((SELECT COUNT(*) FROM t_FilterTable) = 0 OR sp.Guid IN (SELECT guid FROM t_FilterTable))
                	 GROUP BY t.servicePointId;
                
                    DROP TEMPORARY TABLE t_FilterTable;
                END;
                
                DROP PROCEDURE IF EXISTS queue_report_by_servicepoint_with_serving_time_sp;
                CREATE PROCEDURE `queue_report_by_servicepoint_with_serving_time_sp`(
                	IN `StartDate` DATE,
                	IN `EndDate` DATE,
                	IN `ServicePointList` VARCHAR(1024)
                )
                BEGIN
                    SET @servingQueueStatusType = 2;
                    SET @endingQueueStatusType = 3;
                
                	 SET @StartDateUTC = ConvertSgtToUtcTime(StartDate);
                	 SET @EndDateUTC = ConvertSgtToUtcTime(EndDate + INTERVAL 1 DAY);
                
                    DROP TEMPORARY TABLE IF EXISTS t_FilterTable;
                	 CREATE TEMPORARY TABLE t_FilterTable AS 
                	 	SELECT * FROM json_table(servicePointList, '$[*]' 
                		  COLUMNS(
                		   guid  CHAR(36) path '$') 
                		) jt;
                
                    DROP TEMPORARY TABLE IF EXISTS t_QueueJourneyTable;
                	 CREATE TEMPORARY TABLE t_QueueJourneyTable AS 
                	 	( SELECT 
                	         q.Guid AS queueGuid, 
                	         q.QueueNumber AS queueNumber, 		
                	         qj.ServicePointId AS servicePointId,
                	         qst.Id AS currQueueStatusTypeId,
                	         LAG(qst.Id, 1) OVER (PARTITION BY queueGuid ORDER BY qj.TimestampUTC ASC, qst.Id) AS prevQueueStatusTypeId,
                	         TIMESTAMPDIFF(MINUTE, LAG(qj.TimestampUTC, 1) OVER (PARTITION BY queueGuid ORDER BY qj.TimestampUTC ASC, qst.Id), qj.TimestampUTC) AS timeBetweenJourneys,   
                	         qst.`Description` AS queuestatustype
                	     FROM Queues q
                	     INNER JOIN QueueJourneys qj ON qj.QueueId = q.Id
                	     INNER JOIN QueueStatuses qs ON qj.QueueStatusId = qs.Id
                	     INNER JOIN QueueStatusType qst ON qs.QueueStatusTypeId = qst.Id
                	     INNER JOIN ServicePoints sp ON qj.ServicePointId = sp.Id
                        WHERE (qj.TimestampUTC >= @StartDateUTC AND qj.TimestampUTC < @EndDateUTC)
                     	  AND ((SELECT COUNT(*) FROM t_FilterTable) = 0 OR sp.Guid IN (SELECT guid FROM t_FilterTable))
                	     /*GROUP BY queueGuid*/
                	     ORDER BY queueGuid, qj.TimestampUTC ASC
                		);
                
                    SELECT sp.`Name` AS ServicePointName,
                       COUNT(case when timeBetweenJourneys < 10 then 1 end) AS LessThanTenMinsCount,
                       COUNT(case when timeBetweenJourneys >= 10 AND timeBetweenJourneys < 20 then 1 end) AS TenToTwentyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 20 AND timeBetweenJourneys < 30 then 1 end) AS TwentyToThirtyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 30 AND timeBetweenJourneys < 40 then 1 end) AS ThirtyToFortyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 40 AND timeBetweenJourneys < 50 then 1 end) AS FortyToFiftyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 50 AND timeBetweenJourneys < 60 then 1 end) AS FiftyToSixtyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 60 then 1 end) AS MoreThanSixtyMinsCount,
                       COUNT(*) AS Count,
                      MIN(timeBetweenJourneys) AS MinTime,
                      ROUND(AVG(timeBetweenJourneys),0) AS AvgTime,
                      MAX(timeBetweenJourneys) AS MaxTime
                      FROM (
                	 		SELECT * FROM t_QueueJourneyTable t
                	 		WHERE t.currQueueStatusTypeId = @endingQueueStatusType AND t.prevQueueStatusTypeId = @servingQueueStatusType
                	 ) t 	
                	 INNER JOIN ServicePoints sp ON t.servicePointId = sp.Id
                	 GROUP BY t.servicePointId;
                
                	 DROP TEMPORARY TABLE t_FilterTable;
                	 DROP TEMPORARY TABLE t_QueueJourneyTable;
                END;

                DROP PROCEDURE IF EXISTS queue_report_by_user_with_waiting_time_sp;
                CREATE PROCEDURE `queue_report_by_user_with_waiting_time_sp`(
                	IN `StartDate` DATE,
                	IN `EndDate` DATE,
                	IN `UserList` VARCHAR(1024)
                )
                BEGIN
                    SET @waitingQueueStatusType = 1;
                    SET @servingQueueStatusType = 2;
                
                	 SET @StartDateUTC = ConvertSgtToUtcTime(StartDate);
                	 SET @EndDateUTC = ConvertSgtToUtcTime(EndDate + INTERVAL 1 DAY);
                
                	 DROP TEMPORARY TABLE IF EXISTS t_FilterTable;
                	 CREATE TEMPORARY TABLE t_FilterTable AS 
                	 	SELECT * FROM json_table(userList, '$[*]' 
                		  COLUMNS(
                		   guid  CHAR(36) path '$') 
                		) jt;
                
                    SELECT (case when t.UserId IS NOT NULL then u.UserName ELSE 'SYSTEM' END) AS UserName,
                       COUNT(case when waitingTime < 10 then 1 end) AS LessThanTenMinsCount,
                       COUNT(case when waitingTime >= 10 AND waitingTime < 20 then 1 end) AS TenToTwentyMinsCount,
                       COUNT(case when waitingTime >= 20 AND waitingTime < 30 then 1 end) AS TwentyToThirtyMinsCount,
                       COUNT(case when waitingTime >= 30 AND waitingTime < 40 then 1 end) AS ThirtyToFortyMinsCount,
                       COUNT(case when waitingTime >= 40 AND waitingTime < 50 then 1 end) AS FortyToFiftyMinsCount,
                       COUNT(case when waitingTime >= 50 AND waitingTime < 60 then 1 end) AS FiftyToSixtyMinsCount,
                       COUNT(case when waitingTime >= 60 then 1 end) AS MoreThanSixtyMinsCount,
                       COUNT(*) AS Count,
                      MIN(waitingTime) AS MinTime,
                      ROUND(AVG(waitingTime),0) AS AvgTime,
                      MAX(waitingTime) AS MaxTime
                      FROM (SELECT 
                         q.Guid AS queueGuid, 
                         q.QueueNumber AS queueNumber, 		
                         qj.UserId AS userId,
                         @firstWaitTime := (SELECT FIRST_VALUE(TimestampUTC) 
                             OVER (PARTITION BY QueueId ORDER BY TimestampUTC) FROM QueueJourneys 
                                                                         WHERE QueueStatusId = @waitingQueueStatusType 
                                                                                 AND QueueId = q.Id 
                                                                         LIMIT 1)  
                                                                         AS firstWaitTime,
                         @firstServeTime := (SELECT FIRST_VALUE(TimestampUTC) 
                             OVER (PARTITION BY QueueId ORDER BY TimestampUTC) FROM QueueJourneys  
                                                                         WHERE QueueStatusId = @servingQueueStatusType 
                                                                                 AND QueueId = q.Id 
                                                                         LIMIT 1)  
                                                                         AS firstServeTime,
                         TIMESTAMPDIFF(MINUTE, @firstWaitTime, @firstServeTime) AS waitingTime,                                                
                         qj.TimestampUTC,
                         qst.`Description` AS queuestatustype,
                         qs.`Description` AS queueStatus
                         FROM Queues q
                         INNER JOIN QueueJourneys qj ON qj.QueueId = q.Id
                         INNER JOIN QueueStatuses qs ON qj.QueueStatusId = qs.Id
                         INNER JOIN QueueStatusType qst ON qs.QueueStatusTypeId = qst.Id
                         INNER JOIN Users us ON qj.UserId = us.Id
                         WHERE (qst.Id = @waitingQueueStatusType OR qst.Id = @servingQueueStatusType)
                               AND (q.CreateTimeUTC >= @StartDateUTC AND q.CreateTimeUTC < @EndDateUTC)
                         GROUP BY queueGuid
                         ORDER BY queueGuid, qj.TimestampUTC ASC
                	 ) t
                	 LEFT JOIN Users u ON t.UserId = u.Id
                	 WHERE waitingTime IS NOT NULL
                           AND ((SELECT COUNT(*) FROM t_FilterTable) = 0 OR u.Guid IN (SELECT guid FROM t_FilterTable))
                	 GROUP BY t.userId;
                
                    DROP TEMPORARY TABLE t_FilterTable;
                END;

                DROP PROCEDURE IF EXISTS queue_report_by_user_with_serving_time_sp;
                CREATE PROCEDURE `queue_report_by_user_with_serving_time_sp`(
                	IN `StartDate` DATE,
                	IN `EndDate` DATE,
                	IN `UserList` VARCHAR(1024)
                )
                BEGIN
                    SET @servingQueueStatusType = 2;
                    SET @endingQueueStatusType = 3;
                
                	 SET @StartDateUTC = ConvertSgtToUtcTime(StartDate);
                	 SET @EndDateUTC = ConvertSgtToUtcTime(EndDate + INTERVAL 1 DAY);
                
                    DROP TEMPORARY TABLE IF EXISTS t_FilterTable;
                	 CREATE TEMPORARY TABLE t_FilterTable AS 
                	 	SELECT * FROM json_table(userList, '$[*]' 
                		  COLUMNS(
                		   guid  CHAR(36) path '$') 
                		) jt;
                
                    DROP TEMPORARY TABLE IF EXISTS t_QueueJourneyTable;
                	 CREATE TEMPORARY TABLE t_QueueJourneyTable AS 
                	 	( SELECT 
                	         q.Guid AS queueGuid, 
                	         q.QueueNumber AS queueNumber, 		
                	         qj.UserId AS userId,
                	         qst.Id AS currQueueStatusTypeId,
                	         LAG(qst.Id, 1) OVER (PARTITION BY queueGuid ORDER BY qj.TimestampUTC ASC, qst.Id) AS prevQueueStatusTypeId,
                	         TIMESTAMPDIFF(MINUTE, LAG(qj.TimestampUTC, 1) OVER (PARTITION BY queueGuid ORDER BY qj.TimestampUTC ASC, qst.Id), qj.TimestampUTC) AS timeBetweenJourneys,   
                	         qst.`Description` AS queuestatustype
                	     FROM Queues q
                	     INNER JOIN QueueJourneys qj ON qj.QueueId = q.Id
                	     INNER JOIN QueueStatuses qs ON qj.QueueStatusId = qs.Id
                	     INNER JOIN QueueStatusType qst ON qs.QueueStatusTypeId = qst.Id
                	     LEFT JOIN Users us ON qj.UserId = us.Id
                        WHERE (qj.TimestampUTC >= @StartDateUTC AND qj.TimestampUTC < @EndDateUTC)
                     	  AND ((SELECT COUNT(*) FROM t_FilterTable) = 0 OR us.Guid IN (SELECT guid FROM t_FilterTable))
                	     /*GROUP BY queueGuid*/
                	     ORDER BY queueGuid, qj.TimestampUTC ASC
                		);
                
                    SELECT (case when t.UserId IS NOT NULL then u.UserName ELSE 'SYSTEM' END) AS UserName,
                       COUNT(case when timeBetweenJourneys < 10 then 1 end) AS LessThanTenMinsCount,
                       COUNT(case when timeBetweenJourneys >= 10 AND timeBetweenJourneys < 20 then 1 end) AS TenToTwentyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 20 AND timeBetweenJourneys < 30 then 1 end) AS TwentyToThirtyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 30 AND timeBetweenJourneys < 40 then 1 end) AS ThirtyToFortyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 40 AND timeBetweenJourneys < 50 then 1 end) AS FortyToFiftyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 50 AND timeBetweenJourneys < 60 then 1 end) AS FiftyToSixtyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 60 then 1 end) AS MoreThanSixtyMinsCount,
                       COUNT(*) AS Count,
                      MIN(timeBetweenJourneys) AS MinTime,
                      ROUND(AVG(timeBetweenJourneys),0) AS AvgTime,
                      MAX(timeBetweenJourneys) AS MaxTime
                      FROM (
                	 		SELECT * FROM t_QueueJourneyTable t
                	 		WHERE t.currQueueStatusTypeId = @endingQueueStatusType AND t.prevQueueStatusTypeId = @servingQueueStatusType
                	 ) t 	
                	 LEFT JOIN Users u ON t.userId = u.Id
                	 GROUP BY t.userId;
                
                	 DROP TEMPORARY TABLE t_FilterTable;
                	 DROP TEMPORARY TABLE t_QueueJourneyTable;
                END;

                DROP PROCEDURE IF EXISTS queue_report_by_date_with_waiting_time_sp;
                CREATE PROCEDURE `queue_report_by_date_with_waiting_time_sp`(
                	IN `StartDate` DATE,
                	IN `EndDate` DATE
                )
                BEGIN
                    SET @waitingQueueStatusType = 1;
                    SET @servingQueueStatusType = 2;
                
                	 SET @StartDateUTC = ConvertSgtToUtcTime(StartDate);
                	 SET @EndDateUTC = ConvertSgtToUtcTime(EndDate + INTERVAL 1 DAY);
                
                    SELECT t.sgtDate AS `Date`,
                       COUNT(case when waitingTime < 10 then 1 end) AS LessThanTenMinsCount,
                       COUNT(case when waitingTime >= 10 AND waitingTime < 20 then 1 end) AS TenToTwentyMinsCount,
                       COUNT(case when waitingTime >= 20 AND waitingTime < 30 then 1 end) AS TwentyToThirtyMinsCount,
                       COUNT(case when waitingTime >= 30 AND waitingTime < 40 then 1 end) AS ThirtyToFortyMinsCount,
                       COUNT(case when waitingTime >= 40 AND waitingTime < 50 then 1 end) AS FortyToFiftyMinsCount,
                       COUNT(case when waitingTime >= 50 AND waitingTime < 60 then 1 end) AS FiftyToSixtyMinsCount,
                       COUNT(case when waitingTime >= 60 then 1 end) AS MoreThanSixtyMinsCount,
                       COUNT(*) AS Count,
                      MIN(waitingTime) AS MinTime,
                      ROUND(AVG(waitingTime),0) AS AvgTime,
                      MAX(waitingTime) AS MaxTime
                      FROM (SELECT 
                         q.Guid AS queueGuid, 
                         q.QueueNumber AS queueNumber, 		
                         DATE(ConvertUtcToSgtTime(qj.TimestampUTC)) AS sgtDate,
                         @firstWaitTime := (SELECT FIRST_VALUE(TimestampUTC) 
                             OVER (PARTITION BY QueueId ORDER BY TimestampUTC) FROM QueueJourneys 
                                                                         WHERE QueueStatusId = @waitingQueueStatusType 
                                                                                 AND QueueId = q.Id 
                                                                         LIMIT 1)  
                                                                         AS firstWaitTime,
                         @firstServeTime := (SELECT FIRST_VALUE(TimestampUTC) 
                             OVER (PARTITION BY QueueId ORDER BY TimestampUTC) FROM QueueJourneys  
                                                                         WHERE QueueStatusId = @servingQueueStatusType 
                                                                                 AND QueueId = q.Id 
                                                                         LIMIT 1)  
                                                                         AS firstServeTime,
                         TIMESTAMPDIFF(MINUTE, @firstWaitTime, @firstServeTime) AS waitingTime,                                                
                         qj.TimestampUTC,
                         qst.`Description` AS queuestatustype,
                         qs.`Description` AS queueStatus
                         FROM Queues q
                         INNER JOIN QueueJourneys qj ON qj.QueueId = q.Id
                         INNER JOIN QueueStatuses qs ON qj.QueueStatusId = qs.Id
                         INNER JOIN QueueStatusType qst ON qs.QueueStatusTypeId = qst.Id
                         WHERE (qst.Id = @waitingQueueStatusType OR qst.Id = @servingQueueStatusType)
                               AND (q.CreateTimeUTC >= @StartDateUTC AND q.CreateTimeUTC < @EndDateUTC)
                         GROUP BY queueGuid
                         ORDER BY queueGuid, qj.TimestampUTC ASC
                	 ) t
                	 WHERE waitingTime IS NOT NULL
                	 GROUP BY t.sgtDate;
                END;

                DROP PROCEDURE IF EXISTS queue_report_by_date_with_serving_time_sp;
                CREATE PROCEDURE `queue_report_by_date_with_serving_time_sp`(
                	IN `StartDate` DATE,
                	IN `EndDate` DATE
                )
                BEGIN
                    SET @servingQueueStatusType = 2;
                    SET @endingQueueStatusType = 3;
                
                	 SET @StartDateUTC = ConvertSgtToUtcTime(StartDate);
                	 SET @EndDateUTC = ConvertSgtToUtcTime(EndDate + INTERVAL 1 DAY);
                
                    DROP TEMPORARY TABLE IF EXISTS t_QueueJourneyTable;
                	 CREATE TEMPORARY TABLE t_QueueJourneyTable AS 
                	 	( SELECT 
                	         q.Guid AS queueGuid, 
                	         q.QueueNumber AS queueNumber, 		
                	         qj.TimestampUTC AS utcDateTime,
                	         DATE(ConvertUtcToSgtTime(qj.TimestampUTC)) AS sgtDate,
                	         qst.Id AS currQueueStatusTypeId,
                	         LAG(qst.Id, 1) OVER (PARTITION BY queueGuid ORDER BY qj.TimestampUTC ASC, qst.Id) AS prevQueueStatusTypeId,
                	         TIMESTAMPDIFF(MINUTE, LAG(qj.TimestampUTC, 1) OVER (PARTITION BY queueGuid ORDER BY qj.TimestampUTC ASC, qst.Id), qj.TimestampUTC) AS timeBetweenJourneys,   
                	         qst.`Description` AS queuestatustype
                	     FROM Queues q
                	     INNER JOIN QueueJourneys qj ON qj.QueueId = q.Id
                	     INNER JOIN QueueStatuses qs ON qj.QueueStatusId = qs.Id
                	     INNER JOIN QueueStatusType qst ON qs.QueueStatusTypeId = qst.Id
                        WHERE (qj.TimestampUTC >= @StartDateUTC AND qj.TimestampUTC < @EndDateUTC)
                	     ORDER BY queueGuid, qj.TimestampUTC ASC
                		);
                
                    SELECT t.sgtDate AS `Date`,
                       COUNT(case when timeBetweenJourneys < 10 then 1 end) AS LessThanTenMinsCount,
                       COUNT(case when timeBetweenJourneys >= 10 AND timeBetweenJourneys < 20 then 1 end) AS TenToTwentyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 20 AND timeBetweenJourneys < 30 then 1 end) AS TwentyToThirtyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 30 AND timeBetweenJourneys < 40 then 1 end) AS ThirtyToFortyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 40 AND timeBetweenJourneys < 50 then 1 end) AS FortyToFiftyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 50 AND timeBetweenJourneys < 60 then 1 end) AS FiftyToSixtyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 60 then 1 end) AS MoreThanSixtyMinsCount,
                       COUNT(*) AS Count,
                      MIN(timeBetweenJourneys) AS MinTime,
                      ROUND(AVG(timeBetweenJourneys),0) AS AvgTime,
                      MAX(timeBetweenJourneys) AS MaxTime
                      FROM (
                	 		SELECT * FROM t_QueueJourneyTable t
                	 		WHERE t.currQueueStatusTypeId = @endingQueueStatusType AND t.prevQueueStatusTypeId = @servingQueueStatusType
                	 ) t
                	 GROUP BY t.sgtDate;
                
                	 DROP TEMPORARY TABLE t_QueueJourneyTable;
                END;

                DROP PROCEDURE IF EXISTS queue_report_by_service_with_waiting_time_sp;
                CREATE PROCEDURE `queue_report_by_service_with_waiting_time_sp`(
                	IN `StartDate` DATE,
                	IN `EndDate` DATE,
                	IN `ServiceList` VARCHAR(1024)
                )
                BEGIN
                    SET @waitingQueueStatusType = 1;
                    SET @servingQueueStatusType = 2;
                
                	 SET @StartDateUTC = ConvertSgtToUtcTime(StartDate);
                	 SET @EndDateUTC = ConvertSgtToUtcTime(EndDate + INTERVAL 1 DAY);
                
                	 DROP TEMPORARY TABLE IF EXISTS t_FilterTable;
                	 CREATE TEMPORARY TABLE t_FilterTable AS 
                	 	SELECT * FROM json_table(serviceList, '$[*]' 
                		  COLUMNS(
                		   guid  CHAR(36) path '$') 
                		) jt;
                
                    SELECT s.`Name` AS ServiceName,
                       COUNT(case when waitingTime < 10 then 1 end) AS LessThanTenMinsCount,
                       COUNT(case when waitingTime >= 10 AND waitingTime < 20 then 1 end) AS TenToTwentyMinsCount,
                       COUNT(case when waitingTime >= 20 AND waitingTime < 30 then 1 end) AS TwentyToThirtyMinsCount,
                       COUNT(case when waitingTime >= 30 AND waitingTime < 40 then 1 end) AS ThirtyToFortyMinsCount,
                       COUNT(case when waitingTime >= 40 AND waitingTime < 50 then 1 end) AS FortyToFiftyMinsCount,
                       COUNT(case when waitingTime >= 50 AND waitingTime < 60 then 1 end) AS FiftyToSixtyMinsCount,
                       COUNT(case when waitingTime >= 60 then 1 end) AS MoreThanSixtyMinsCount,
                       COUNT(*) AS Count,
                      MIN(waitingTime) AS MinTime,
                      ROUND(AVG(waitingTime),0) AS AvgTime,
                      MAX(waitingTime) AS MaxTime
                      FROM (SELECT 
                         q.Guid AS queueGuid, 
                         q.QueueNumber AS queueNumber, 		
                         qj.ServiceId AS serviceId,
                         @firstWaitTime := (SELECT FIRST_VALUE(TimestampUTC) 
                             OVER (PARTITION BY QueueId ORDER BY TimestampUTC) FROM QueueJourneys 
                                                                         WHERE QueueStatusId = @waitingQueueStatusType 
                                                                                 AND QueueId = q.Id 
                                                                         LIMIT 1)  
                                                                         AS firstWaitTime,
                         @firstServeTime := (SELECT FIRST_VALUE(TimestampUTC) 
                             OVER (PARTITION BY QueueId ORDER BY TimestampUTC) FROM QueueJourneys  
                                                                         WHERE QueueStatusId = @servingQueueStatusType 
                                                                                 AND QueueId = q.Id 
                                                                         LIMIT 1)  
                                                                         AS firstServeTime,
                         TIMESTAMPDIFF(MINUTE, @firstWaitTime, @firstServeTime) AS waitingTime,                                                
                         qj.TimestampUTC,
                         qst.`Description` AS queuestatustype,
                         qs.`Description` AS queueStatus
                         FROM Queues q
                         INNER JOIN QueueJourneys qj ON qj.QueueId = q.Id
                         INNER JOIN QueueStatuses qs ON qj.QueueStatusId = qs.Id
                         INNER JOIN QueueStatusType qst ON qs.QueueStatusTypeId = qst.Id
                         INNER JOIN Services sv ON qj.ServiceId = sv.Id
                         WHERE (qst.Id = @waitingQueueStatusType OR qst.Id = @servingQueueStatusType)
                               AND (q.CreateTimeUTC >= @StartDateUTC AND q.CreateTimeUTC < @EndDateUTC)
                         GROUP BY queueGuid
                         ORDER BY queueGuid, qj.TimestampUTC ASC
                	 ) t
                	 INNER JOIN Services s ON t.serviceId = s.Id
                	 WHERE waitingTime IS NOT NULL
                           AND ((SELECT COUNT(*) FROM t_FilterTable) = 0 OR s.Guid IN (SELECT guid FROM t_FilterTable))
                	 GROUP BY t.serviceId;
                
                    DROP TEMPORARY TABLE t_FilterTable;
                END;

                DROP PROCEDURE IF EXISTS queue_report_by_service_with_serving_time_sp;
                CREATE PROCEDURE `queue_report_by_service_with_serving_time_sp`(
                	IN `StartDate` DATE,
                	IN `EndDate` DATE,
                	IN `ServiceList` VARCHAR(1024)
                )
                BEGIN
                    SET @servingQueueStatusType = 2;
                    SET @endingQueueStatusType = 3;
                
                	 SET @StartDateUTC = ConvertSgtToUtcTime(StartDate);
                	 SET @EndDateUTC = ConvertSgtToUtcTime(EndDate + INTERVAL 1 DAY);
                
                    DROP TEMPORARY TABLE IF EXISTS t_FilterTable;
                	 CREATE TEMPORARY TABLE t_FilterTable AS 
                	 	SELECT * FROM json_table(serviceList, '$[*]' 
                		  COLUMNS(
                		   guid  CHAR(36) path '$') 
                		) jt;
                
                    DROP TEMPORARY TABLE IF EXISTS t_QueueJourneyTable;
                	 CREATE TEMPORARY TABLE t_QueueJourneyTable AS 
                	 	( SELECT 
                	         q.Guid AS queueGuid, 
                	         q.QueueNumber AS queueNumber, 		
                	         qj.ServiceId AS serviceId,
                	         qst.Id AS currQueueStatusTypeId,
                	         LAG(qst.Id, 1) OVER (PARTITION BY queueGuid ORDER BY qj.TimestampUTC ASC, qst.Id) AS prevQueueStatusTypeId,
                	         TIMESTAMPDIFF(MINUTE, LAG(qj.TimestampUTC, 1) OVER (PARTITION BY queueGuid ORDER BY qj.TimestampUTC ASC, qst.Id), qj.TimestampUTC) AS timeBetweenJourneys,   
                	         qst.`Description` AS queuestatustype
                	     FROM queues q
                	     INNER JOIN QueueJourneys qj ON qj.QueueId = q.Id
                	     INNER JOIN QueueStatuses qs ON qj.QueueStatusId = qs.Id
                	     INNER JOIN QueueStatusType qst ON qs.QueueStatusTypeId = qst.Id
                	     INNER JOIN Services sv ON qj.ServiceId = sv.Id
                        WHERE (qj.TimestampUTC >= @StartDateUTC AND qj.TimestampUTC < @EndDateUTC)
                     	  AND ((SELECT COUNT(*) FROM t_FilterTable) = 0 OR sv.Guid IN (SELECT guid FROM t_FilterTable))
                	     /*GROUP BY queueGuid*/
                	     ORDER BY queueGuid, qj.TimestampUTC ASC
                		);
                
                    SELECT s.`Name` AS ServiceName,
                       COUNT(case when timeBetweenJourneys < 10 then 1 end) AS LessThanTenMinsCount,
                       COUNT(case when timeBetweenJourneys >= 10 AND timeBetweenJourneys < 20 then 1 end) AS TenToTwentyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 20 AND timeBetweenJourneys < 30 then 1 end) AS TwentyToThirtyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 30 AND timeBetweenJourneys < 40 then 1 end) AS ThirtyToFortyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 40 AND timeBetweenJourneys < 50 then 1 end) AS FortyToFiftyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 50 AND timeBetweenJourneys < 60 then 1 end) AS FiftyToSixtyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 60 then 1 end) AS MoreThanSixtyMinsCount,
                       COUNT(*) AS Count,
                      MIN(timeBetweenJourneys) AS MinTime,
                      ROUND(AVG(timeBetweenJourneys),0) AS AvgTime,
                      MAX(timeBetweenJourneys) AS MaxTime
                      FROM (
                	 		SELECT * FROM t_QueueJourneyTable t
                	 		WHERE t.currQueueStatusTypeId = @endingQueueStatusType AND t.prevQueueStatusTypeId = @servingQueueStatusType
                	 ) t 	
                	 INNER JOIN Services s ON t.serviceId = s.Id
                	 GROUP BY t.serviceId;
                
                	 DROP TEMPORARY TABLE t_FilterTable;
                	 DROP TEMPORARY TABLE t_QueueJourneyTable;
                END;
                
                
                
                

                COMMIT;


                """;


            migrationBuilder.Sql(sp);

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            const string sp =
                """
                START TRANSACTION;

                DROP PROCEDURE IF EXISTS queue_report_by_servicepoint_with_waiting_time_sp;
                CREATE PROCEDURE `queue_report_by_servicepoint_with_waiting_time_sp`(
                	IN `StartDate` DATE,
                	IN `EndDate` DATE,
                	IN `ServicePointList` VARCHAR(1024)
                )
                BEGIN
                    SET @waitingQueueStatusType = 1;
                    SET @servingQueueStatusType = 2;
                
                	 SET @StartDateUTC = ConvertSgtToUtcTime(StartDate);
                	 SET @EndDateUTC = ConvertSgtToUtcTime(EndDate + INTERVAL 1 DAY);
                
                	 DROP TEMPORARY TABLE IF EXISTS t_FilterTable;
                	 CREATE TEMPORARY TABLE t_FilterTable AS 
                	 	SELECT * FROM json_table(servicePointList, '$[*]' 
                		  COLUMNS(
                		   guid  CHAR(36) path '$') 
                		) jt;
                
                    SELECT sp.`Name` AS ServicePointName,
                       COUNT(case when waitingTime < 10 then 1 end) AS LessThanTenMinsCount,
                       COUNT(case when waitingTime >= 10 AND waitingTime < 20 then 1 end) AS TenToTwentyMinsCount,
                       COUNT(case when waitingTime >= 20 AND waitingTime < 30 then 1 end) AS TwentyToThirtyMinsCount,
                       COUNT(case when waitingTime >= 30 AND waitingTime < 40 then 1 end) AS ThirtyToFortyMinsCount,
                       COUNT(case when waitingTime >= 40 AND waitingTime < 50 then 1 end) AS FortyToFiftyMinsCount,
                       COUNT(case when waitingTime >= 50 AND waitingTime < 60 then 1 end) AS FiftyToSixtyMinsCount,
                       COUNT(case when waitingTime >= 60 then 1 end) AS MoreThanSixtyMinsCount,
                       COUNT(*) AS Count,
                      MIN(waitingTime) AS MinTime,
                      ROUND(AVG(waitingTime),0) AS AvgTime,
                      MAX(waitingTime) AS MaxTime
                      FROM (SELECT 
                         q.Guid AS queueGuid, 
                         q.QueueNumber AS queueNumber, 		
                         qj.ServicePointId AS servicePointId,
                         @firstWaitTime := (SELECT FIRST_VALUE(TimestampUTC) 
                             OVER (PARTITION BY QueueId ) FROM QueueJourneys 
                                                                         WHERE QueueStatusId = @waitingQueueStatusType 
                                                                                 AND QueueId = q.Id 
                                                                         LIMIT 1)  
                                                                         AS firstWaitTime,
                         @firstServeTime := (SELECT FIRST_VALUE(TimestampUTC) 
                             OVER (PARTITION BY QueueId ) FROM QueueJourneys  
                                                                         WHERE QueueStatusId = @servingQueueStatusType 
                                                                                 AND QueueId = q.Id 
                                                                         LIMIT 1)  
                                                                         AS firstServeTime,
                         TIMESTAMPDIFF(MINUTE, @firstWaitTime, @firstServeTime) AS waitingTime,                                                
                         qj.TimestampUTC,
                         qst.`Description` AS queuestatustype,
                         qs.`Description` AS queueStatus
                         FROM Queues q
                         INNER JOIN QueueJourneys qj ON qj.QueueId = q.Id
                         INNER JOIN QueueStatuses qs ON qj.QueueStatusId = qs.Id
                         INNER JOIN QueueStatustype qst ON qs.QueueStatusTypeId = qst.Id
                         INNER JOIN ServicePoints sp ON qj.ServicePointId = sp.Id
                         WHERE (qst.Id = @waitingQueueStatusType OR qst.Id = @servingQueueStatusType)
                               AND (q.CreateTimeUTC >= @StartDateUTC AND q.CreateTimeUTC < @EndDateUTC)
                               AND ((SELECT COUNT(*) FROM t_FilterTable) = 0 OR sp.Guid IN (SELECT guid FROM t_FilterTable))
                         GROUP BY queueGuid
                         ORDER BY queueGuid, qj.TimestampUTC ASC
                	 ) t
                	 INNER JOIN ServicePoints sp ON t.servicePointId = sp.Id
                	 WHERE waitingTime IS NOT NULL
                	 GROUP BY t.servicePointId;
                
                    DROP TEMPORARY TABLE t_FilterTable;
                END;
                
                DROP PROCEDURE IF EXISTS queue_report_by_servicepoint_with_serving_time_sp;
                CREATE PROCEDURE `queue_report_by_servicepoint_with_serving_time_sp`(
                	IN `StartDate` DATE,
                	IN `EndDate` DATE,
                	IN `ServicePointList` VARCHAR(1024)
                )
                BEGIN
                    SET @servingQueueStatusType = 2;
                    SET @endingQueueStatusType = 3;
                
                	 SET @StartDateUTC = ConvertSgtToUtcTime(StartDate);
                	 SET @EndDateUTC = ConvertSgtToUtcTime(EndDate + INTERVAL 1 DAY);
                
                    DROP TEMPORARY TABLE IF EXISTS t_FilterTable;
                	 CREATE TEMPORARY TABLE t_FilterTable AS 
                	 	SELECT * FROM json_table(servicePointList, '$[*]' 
                		  COLUMNS(
                		   guid  CHAR(36) path '$') 
                		) jt;
                
                    DROP TEMPORARY TABLE IF EXISTS t_QueueJourneyTable;
                	 CREATE TEMPORARY TABLE t_QueueJourneyTable AS 
                	 	( SELECT 
                	         q.Guid AS queueGuid, 
                	         q.QueueNumber AS queueNumber, 		
                	         qj.ServicePointId AS servicePointId,
                	         qst.Id AS currQueueStatusTypeId,
                	         LAG(qst.Id, 1) OVER (PARTITION BY queueGuid ORDER BY qj.TimestampUTC ASC, qst.Id) AS prevQueueStatusTypeId,
                	         TIMESTAMPDIFF(MINUTE, LAG(qj.TimestampUTC, 1) OVER (PARTITION BY queueGuid ORDER BY qj.TimestampUTC ASC, qst.Id), qj.TimestampUTC) AS timeBetweenJourneys,   
                	         qst.`Description` AS queuestatustype
                	     FROM Queues q
                	     INNER JOIN QueueJourneys qj ON qj.QueueId = q.Id
                	     INNER JOIN QueueStatuses qs ON qj.QueueStatusId = qs.Id
                	     INNER JOIN QueueStatusType qst ON qs.QueueStatusTypeId = qst.Id
                	     INNER JOIN Services sp ON qj.ServicePointId = sp.Id
                        WHERE (q.CreateTimeUTC >= @StartDateUTC AND q.CreateTimeUTC < @EndDateUTC)
                     	  AND ((SELECT COUNT(*) FROM t_FilterTable) = 0 OR sp.Guid IN (SELECT guid FROM t_FilterTable))
                	     /*GROUP BY queueGuid*/
                	     ORDER BY queueGuid, qj.TimestampUTC ASC
                		);
                
                    SELECT sp.`Name` AS ServicePointName,
                       COUNT(case when timeBetweenJourneys < 10 then 1 end) AS LessThanTenMinsCount,
                       COUNT(case when timeBetweenJourneys >= 10 AND timeBetweenJourneys < 20 then 1 end) AS TenToTwentyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 20 AND timeBetweenJourneys < 30 then 1 end) AS TwentyToThirtyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 30 AND timeBetweenJourneys < 40 then 1 end) AS ThirtyToFortyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 40 AND timeBetweenJourneys < 50 then 1 end) AS FortyToFiftyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 50 AND timeBetweenJourneys < 60 then 1 end) AS FiftyToSixtyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 60 then 1 end) AS MoreThanSixtyMinsCount,
                       COUNT(*) AS Count,
                      MIN(timeBetweenJourneys) AS MinTime,
                      ROUND(AVG(timeBetweenJourneys),0) AS AvgTime,
                      MAX(timeBetweenJourneys) AS MaxTime
                      FROM (
                	 		SELECT * FROM t_QueueJourneyTable t
                	 		WHERE t.currQueueStatusTypeId = @endingQueueStatusType AND t.prevQueueStatusTypeId = @servingQueueStatusType
                	 ) t 	
                	 INNER JOIN servicepoints sp ON t.servicePointId = sp.Id
                	 GROUP BY t.servicePointId;
                
                	 DROP TEMPORARY TABLE t_FilterTable;
                	 DROP TEMPORARY TABLE t_QueueJourneyTable;
                END;

                DROP PROCEDURE IF EXISTS queue_report_by_user_with_waiting_time_sp;
                CREATE PROCEDURE `queue_report_by_user_with_waiting_time_sp`(
                	IN `StartDate` DATE,
                	IN `EndDate` DATE,
                	IN `UserList` VARCHAR(1024)
                )
                BEGIN
                    SET @waitingQueueStatusType = 1;
                    SET @servingQueueStatusType = 2;
                
                	 SET @StartDateUTC = ConvertSgtToUtcTime(StartDate);
                	 SET @EndDateUTC = ConvertSgtToUtcTime(EndDate + INTERVAL 1 DAY);
                
                	 DROP TEMPORARY TABLE IF EXISTS t_FilterTable;
                	 CREATE TEMPORARY TABLE t_FilterTable AS 
                	 	SELECT * FROM json_table(userList, '$[*]' 
                		  COLUMNS(
                		   guid  CHAR(36) path '$') 
                		) jt;
                
                    SELECT (case when t.UserId IS NOT NULL then u.UserName ELSE 'SYSTEM' END) AS UserName,
                       COUNT(case when waitingTime < 10 then 1 end) AS LessThanTenMinsCount,
                       COUNT(case when waitingTime >= 10 AND waitingTime < 20 then 1 end) AS TenToTwentyMinsCount,
                       COUNT(case when waitingTime >= 20 AND waitingTime < 30 then 1 end) AS TwentyToThirtyMinsCount,
                       COUNT(case when waitingTime >= 30 AND waitingTime < 40 then 1 end) AS ThirtyToFortyMinsCount,
                       COUNT(case when waitingTime >= 40 AND waitingTime < 50 then 1 end) AS FortyToFiftyMinsCount,
                       COUNT(case when waitingTime >= 50 AND waitingTime < 60 then 1 end) AS FiftyToSixtyMinsCount,
                       COUNT(case when waitingTime >= 60 then 1 end) AS MoreThanSixtyMinsCount,
                       COUNT(*) AS Count,
                      MIN(waitingTime) AS MinTime,
                      ROUND(AVG(waitingTime),0) AS AvgTime,
                      MAX(waitingTime) AS MaxTime
                      FROM (SELECT 
                         q.Guid AS queueGuid, 
                         q.QueueNumber AS queueNumber, 		
                         qj.UserId AS userId,
                         @firstWaitTime := (SELECT FIRST_VALUE(TimestampUTC) 
                             OVER (PARTITION BY QueueId ) FROM QueueJourneys 
                                                                         WHERE QueueStatusId = @waitingQueueStatusType 
                                                                                 AND QueueId = q.Id 
                                                                         LIMIT 1)  
                                                                         AS firstWaitTime,
                         @firstServeTime := (SELECT FIRST_VALUE(TimestampUTC) 
                             OVER (PARTITION BY QueueId ) FROM QueueJourneys  
                                                                         WHERE QueueStatusId = @servingQueueStatusType 
                                                                                 AND QueueId = q.Id 
                                                                         LIMIT 1)  
                                                                         AS firstServeTime,
                         TIMESTAMPDIFF(MINUTE, @firstWaitTime, @firstServeTime) AS waitingTime,                                                
                         qj.TimestampUTC,
                         qst.`Description` AS queuestatustype,
                         qs.`Description` AS queueStatus
                         FROM Queues q
                         INNER JOIN QueueJourneys qj ON qj.QueueId = q.Id
                         INNER JOIN QueueStatuses qs ON qj.QueueStatusId = qs.Id
                         INNER JOIN QueueStatusType qst ON qs.QueueStatusTypeId = qst.Id
                         INNER JOIN Users us ON qj.UserId = us.Id
                         WHERE (qst.Id = @waitingQueueStatusType OR qst.Id = @servingQueueStatusType)
                               AND (q.CreateTimeUTC >= @StartDateUTC AND q.CreateTimeUTC < @EndDateUTC)
                               AND ((SELECT COUNT(*) FROM t_FilterTable) = 0 OR us.Guid IN (SELECT guid FROM t_FilterTable))
                         GROUP BY queueGuid
                         ORDER BY queueGuid, qj.TimestampUTC ASC
                	 ) t
                	 LEFT JOIN Users u ON t.UserId = u.Id
                	 WHERE waitingTime IS NOT NULL
                	 GROUP BY t.userId;
                
                    DROP TEMPORARY TABLE t_FilterTable;
                END;

                DROP PROCEDURE IF EXISTS queue_report_by_user_with_serving_time_sp;
                CREATE PROCEDURE `queue_report_by_user_with_serving_time_sp`(
                	IN `StartDate` DATE,
                	IN `EndDate` DATE,
                	IN `UserList` VARCHAR(1024)
                )
                BEGIN
                    SET @servingQueueStatusType = 2;
                    SET @endingQueueStatusType = 3;
                
                	 SET @StartDateUTC = ConvertSgtToUtcTime(StartDate);
                	 SET @EndDateUTC = ConvertSgtToUtcTime(EndDate + INTERVAL 1 DAY);
                
                    DROP TEMPORARY TABLE IF EXISTS t_FilterTable;
                	 CREATE TEMPORARY TABLE t_FilterTable AS 
                	 	SELECT * FROM json_table(userList, '$[*]' 
                		  COLUMNS(
                		   guid  CHAR(36) path '$') 
                		) jt;
                
                    DROP TEMPORARY TABLE IF EXISTS t_QueueJourneyTable;
                	 CREATE TEMPORARY TABLE t_QueueJourneyTable AS 
                	 	( SELECT 
                	         q.Guid AS queueGuid, 
                	         q.QueueNumber AS queueNumber, 		
                	         qj.UserId AS userId,
                	         qst.Id AS currQueueStatusTypeId,
                	         LAG(qst.Id, 1) OVER (PARTITION BY queueGuid ORDER BY qj.TimestampUTC ASC, qst.Id) AS prevQueueStatusTypeId,
                	         TIMESTAMPDIFF(MINUTE, LAG(qj.TimestampUTC, 1) OVER (PARTITION BY queueGuid ORDER BY qj.TimestampUTC ASC, qst.Id), qj.TimestampUTC) AS timeBetweenJourneys,   
                	         qst.`Description` AS queuestatustype
                	     FROM Queues q
                	     INNER JOIN QueueJourneys qj ON qj.QueueId = q.Id
                	     INNER JOIN QueueStatuses qs ON qj.QueueStatusId = qs.Id
                	     INNER JOIN QueueStatusType qst ON qs.QueueStatusTypeId = qst.Id
                	     LEFT JOIN Users us ON qj.UserId = us.Id
                        WHERE (q.CreateTimeUTC >= @StartDateUTC AND q.CreateTimeUTC < @EndDateUTC)
                     	  AND ((SELECT COUNT(*) FROM t_FilterTable) = 0 OR us.Guid IN (SELECT guid FROM t_FilterTable))
                	     /*GROUP BY queueGuid*/
                	     ORDER BY queueGuid, qj.TimestampUTC ASC
                		);
                
                    SELECT (case when t.UserId IS NOT NULL then u.UserName ELSE 'SYSTEM' END) AS UserName,
                       COUNT(case when timeBetweenJourneys < 10 then 1 end) AS LessThanTenMinsCount,
                       COUNT(case when timeBetweenJourneys >= 10 AND timeBetweenJourneys < 20 then 1 end) AS TenToTwentyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 20 AND timeBetweenJourneys < 30 then 1 end) AS TwentyToThirtyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 30 AND timeBetweenJourneys < 40 then 1 end) AS ThirtyToFortyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 40 AND timeBetweenJourneys < 50 then 1 end) AS FortyToFiftyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 50 AND timeBetweenJourneys < 60 then 1 end) AS FiftyToSixtyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 60 then 1 end) AS MoreThanSixtyMinsCount,
                       COUNT(*) AS Count,
                      MIN(timeBetweenJourneys) AS MinTime,
                      ROUND(AVG(timeBetweenJourneys),0) AS AvgTime,
                      MAX(timeBetweenJourneys) AS MaxTime
                      FROM (
                	 		SELECT * FROM t_QueueJourneyTable t
                	 		WHERE t.currQueueStatusTypeId = @endingQueueStatusType AND t.prevQueueStatusTypeId = @servingQueueStatusType
                	 ) t 	
                	 LEFT JOIN Users u ON t.userId = u.Id
                	 GROUP BY t.userId;
                
                	 DROP TEMPORARY TABLE t_FilterTable;
                	 DROP TEMPORARY TABLE t_QueueJourneyTable;
                END;

                DROP PROCEDURE IF EXISTS queue_report_by_date_with_waiting_time_sp;
                CREATE PROCEDURE `queue_report_by_date_with_waiting_time_sp`(
                	IN `StartDate` DATE,
                	IN `EndDate` DATE
                )
                BEGIN
                    SET @waitingQueueStatusType = 1;
                    SET @servingQueueStatusType = 2;
                
                	 SET @StartDateUTC = ConvertSgtToUtcTime(StartDate);
                	 SET @EndDateUTC = ConvertSgtToUtcTime(EndDate + INTERVAL 1 DAY);
                
                    SELECT t.sgtDate AS `Date`,
                       COUNT(case when waitingTime < 10 then 1 end) AS LessThanTenMinsCount,
                       COUNT(case when waitingTime >= 10 AND waitingTime < 20 then 1 end) AS TenToTwentyMinsCount,
                       COUNT(case when waitingTime >= 20 AND waitingTime < 30 then 1 end) AS TwentyToThirtyMinsCount,
                       COUNT(case when waitingTime >= 30 AND waitingTime < 40 then 1 end) AS ThirtyToFortyMinsCount,
                       COUNT(case when waitingTime >= 40 AND waitingTime < 50 then 1 end) AS FortyToFiftyMinsCount,
                       COUNT(case when waitingTime >= 50 AND waitingTime < 60 then 1 end) AS FiftyToSixtyMinsCount,
                       COUNT(case when waitingTime >= 60 then 1 end) AS MoreThanSixtyMinsCount,
                       COUNT(*) AS Count,
                      MIN(waitingTime) AS MinTime,
                      ROUND(AVG(waitingTime),0) AS AvgTime,
                      MAX(waitingTime) AS MaxTime
                      FROM (SELECT 
                         q.Guid AS queueGuid, 
                         q.QueueNumber AS queueNumber, 		
                         DATE(ConvertUtcToSgtTime(qj.TimestampUTC)) AS sgtDate,
                         @firstWaitTime := (SELECT FIRST_VALUE(TimestampUTC) 
                             OVER (PARTITION BY QueueId ) FROM QueueJourneys 
                                                                         WHERE QueueStatusId = @waitingQueueStatusType 
                                                                                 AND QueueId = q.Id 
                                                                         LIMIT 1)  
                                                                         AS firstWaitTime,
                         @firstServeTime := (SELECT FIRST_VALUE(TimestampUTC) 
                             OVER (PARTITION BY QueueId ) FROM QueueJourneys  
                                                                         WHERE QueueStatusId = @servingQueueStatusType 
                                                                                 AND QueueId = q.Id 
                                                                         LIMIT 1)  
                                                                         AS firstServeTime,
                         TIMESTAMPDIFF(MINUTE, @firstWaitTime, @firstServeTime) AS waitingTime,                                                
                         qj.TimestampUTC,
                         qst.`Description` AS queuestatustype,
                         qs.`Description` AS queueStatus
                         FROM Queues q
                         INNER JOIN QueueJourneys qj ON qj.QueueId = q.Id
                         INNER JOIN QueueStatuses qs ON qj.QueueStatusId = qs.Id
                         INNER JOIN QueueStatusType qst ON qs.QueueStatusTypeId = qst.Id
                         WHERE (qst.Id = @waitingQueueStatusType OR qst.Id = @servingQueueStatusType)
                               AND (q.CreateTimeUTC >= @StartDateUTC AND q.CreateTimeUTC < @EndDateUTC)
                         GROUP BY queueGuid
                         ORDER BY queueGuid, qj.TimestampUTC ASC
                	 ) t
                	 WHERE waitingTime IS NOT NULL
                	 GROUP BY t.sgtDate;
                END;

                DROP PROCEDURE IF EXISTS queue_report_by_date_with_serving_time_sp;
                CREATE PROCEDURE `queue_report_by_date_with_serving_time_sp`(
                	IN `StartDate` DATE,
                	IN `EndDate` DATE
                )
                BEGIN
                    SET @servingQueueStatusType = 2;
                    SET @endingQueueStatusType = 3;
                
                	 SET @StartDateUTC = ConvertSgtToUtcTime(StartDate);
                	 SET @EndDateUTC = ConvertSgtToUtcTime(EndDate + INTERVAL 1 DAY);
                
                    DROP TEMPORARY TABLE IF EXISTS t_QueueJourneyTable;
                	 CREATE TEMPORARY TABLE t_QueueJourneyTable AS 
                	 	( SELECT 
                	         q.Guid AS queueGuid, 
                	         q.QueueNumber AS queueNumber, 		
                	         qj.TimestampUTC AS utcDateTime,
                	         DATE(ConvertUtcToSgtTime(qj.TimestampUTC)) AS sgtDate,
                	         qst.Id AS currQueueStatusTypeId,
                	         LAG(qst.Id, 1) OVER (PARTITION BY queueGuid ORDER BY qj.TimestampUTC ASC, qst.Id) AS prevQueueStatusTypeId,
                	         TIMESTAMPDIFF(MINUTE, LAG(qj.TimestampUTC, 1) OVER (PARTITION BY queueGuid ORDER BY qj.TimestampUTC ASC, qst.Id), qj.TimestampUTC) AS timeBetweenJourneys,   
                	         qst.`Description` AS queuestatustype
                	     FROM Queues q
                	     INNER JOIN QueueJourneys qj ON qj.QueueId = q.Id
                	     INNER JOIN QueueStatuses qs ON qj.QueueStatusId = qs.Id
                	     INNER JOIN QueueStatusType qst ON qs.QueueStatusTypeId = qst.Id
                        WHERE (q.CreateTimeUTC >= @StartDateUTC AND q.CreateTimeUTC < @EndDateUTC)
                	     ORDER BY queueGuid, qj.TimestampUTC ASC
                		);
                
                    SELECT t.sgtDate AS `Date`,
                       COUNT(case when timeBetweenJourneys < 10 then 1 end) AS LessThanTenMinsCount,
                       COUNT(case when timeBetweenJourneys >= 10 AND timeBetweenJourneys < 20 then 1 end) AS TenToTwentyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 20 AND timeBetweenJourneys < 30 then 1 end) AS TwentyToThirtyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 30 AND timeBetweenJourneys < 40 then 1 end) AS ThirtyToFortyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 40 AND timeBetweenJourneys < 50 then 1 end) AS FortyToFiftyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 50 AND timeBetweenJourneys < 60 then 1 end) AS FiftyToSixtyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 60 then 1 end) AS MoreThanSixtyMinsCount,
                       COUNT(*) AS Count,
                      MIN(timeBetweenJourneys) AS MinTime,
                      ROUND(AVG(timeBetweenJourneys),0) AS AvgTime,
                      MAX(timeBetweenJourneys) AS MaxTime
                      FROM (
                	 		SELECT * FROM t_QueueJourneyTable t
                	 		WHERE t.currQueueStatusTypeId = @endingQueueStatusType AND t.prevQueueStatusTypeId = @servingQueueStatusType
                	 ) t
                	 GROUP BY t.sgtDate;
                
                	 DROP TEMPORARY TABLE t_QueueJourneyTable;
                END;

                DROP PROCEDURE IF EXISTS queue_report_by_service_with_waiting_time_sp;
                CREATE PROCEDURE `queue_report_by_service_with_waiting_time_sp`(
                	IN `StartDate` DATE,
                	IN `EndDate` DATE,
                	IN `ServiceList` VARCHAR(1024)
                )
                BEGIN
                    SET @waitingQueueStatusType = 1;
                    SET @servingQueueStatusType = 2;
                
                	 SET @StartDateUTC = ConvertSgtToUtcTime(StartDate);
                	 SET @EndDateUTC = ConvertSgtToUtcTime(EndDate + INTERVAL 1 DAY);
                
                	 DROP TEMPORARY TABLE IF EXISTS t_FilterTable;
                	 CREATE TEMPORARY TABLE t_FilterTable AS 
                	 	SELECT * FROM json_table(serviceList, '$[*]' 
                		  COLUMNS(
                		   guid  CHAR(36) path '$') 
                		) jt;
                
                    SELECT s.`Name` AS ServiceName,
                       COUNT(case when waitingTime < 10 then 1 end) AS LessThanTenMinsCount,
                       COUNT(case when waitingTime >= 10 AND waitingTime < 20 then 1 end) AS TenToTwentyMinsCount,
                       COUNT(case when waitingTime >= 20 AND waitingTime < 30 then 1 end) AS TwentyToThirtyMinsCount,
                       COUNT(case when waitingTime >= 30 AND waitingTime < 40 then 1 end) AS ThirtyToFortyMinsCount,
                       COUNT(case when waitingTime >= 40 AND waitingTime < 50 then 1 end) AS FortyToFiftyMinsCount,
                       COUNT(case when waitingTime >= 50 AND waitingTime < 60 then 1 end) AS FiftyToSixtyMinsCount,
                       COUNT(case when waitingTime >= 60 then 1 end) AS MoreThanSixtyMinsCount,
                       COUNT(*) AS Count,
                      MIN(waitingTime) AS MinTime,
                      ROUND(AVG(waitingTime),0) AS AvgTime,
                      MAX(waitingTime) AS MaxTime
                      FROM (SELECT 
                         q.Guid AS queueGuid, 
                         q.QueueNumber AS queueNumber, 		
                         qj.ServiceId AS serviceId,
                         @firstWaitTime := (SELECT FIRST_VALUE(TimestampUTC) 
                             OVER (PARTITION BY QueueId ) FROM QueueJourneys 
                                                                         WHERE QueueStatusId = @waitingQueueStatusType 
                                                                                 AND QueueId = q.Id 
                                                                         LIMIT 1)  
                                                                         AS firstWaitTime,
                         @firstServeTime := (SELECT FIRST_VALUE(TimestampUTC) 
                             OVER (PARTITION BY QueueId ) FROM QueueJourneys  
                                                                         WHERE QueueStatusId = @servingQueueStatusType 
                                                                                 AND QueueId = q.Id 
                                                                         LIMIT 1)  
                                                                         AS firstServeTime,
                         TIMESTAMPDIFF(MINUTE, @firstWaitTime, @firstServeTime) AS waitingTime,                                                
                         qj.TimestampUTC,
                         qst.`Description` AS queuestatustype,
                         qs.`Description` AS queueStatus
                         FROM Queues q
                         INNER JOIN QueueJourneys qj ON qj.QueueId = q.Id
                         INNER JOIN QueueStatuses qs ON qj.QueueStatusId = qs.Id
                         INNER JOIN QueueStatusType qst ON qs.QueueStatusTypeId = qst.Id
                         INNER JOIN Services sv ON qj.ServiceId = sv.Id
                         WHERE (qst.Id = @waitingQueueStatusType OR qst.Id = @servingQueueStatusType)
                               AND (q.CreateTimeUTC >= @StartDateUTC AND q.CreateTimeUTC < @EndDateUTC)
                               AND ((SELECT COUNT(*) FROM t_FilterTable) = 0 OR sv.Guid IN (SELECT guid FROM t_FilterTable))
                         GROUP BY queueGuid
                         ORDER BY queueGuid, qj.TimestampUTC ASC
                	 ) t
                	 INNER JOIN Services s ON t.serviceId = s.Id
                	 WHERE waitingTime IS NOT NULL
                	 GROUP BY t.serviceId;
                
                    DROP TEMPORARY TABLE t_FilterTable;
                END;

                DROP PROCEDURE IF EXISTS queue_report_by_service_with_serving_time_sp;
                CREATE PROCEDURE `queue_report_by_service_with_serving_time_sp`(
                	IN `StartDate` DATE,
                	IN `EndDate` DATE,
                	IN `ServiceList` VARCHAR(1024)
                )
                BEGIN
                    SET @servingQueueStatusType = 2;
                    SET @endingQueueStatusType = 3;
                
                	 SET @StartDateUTC = ConvertSgtToUtcTime(StartDate);
                	 SET @EndDateUTC = ConvertSgtToUtcTime(EndDate + INTERVAL 1 DAY);
                
                    DROP TEMPORARY TABLE IF EXISTS t_FilterTable;
                	 CREATE TEMPORARY TABLE t_FilterTable AS 
                	 	SELECT * FROM json_table(serviceList, '$[*]' 
                		  COLUMNS(
                		   guid  CHAR(36) path '$') 
                		) jt;
                
                    DROP TEMPORARY TABLE IF EXISTS t_QueueJourneyTable;
                	 CREATE TEMPORARY TABLE t_QueueJourneyTable AS 
                	 	( SELECT 
                	         q.Guid AS queueGuid, 
                	         q.QueueNumber AS queueNumber, 		
                	         q.ServiceId AS serviceId,
                	         qst.Id AS currQueueStatusTypeId,
                	         LAG(qst.Id, 1) OVER (PARTITION BY queueGuid ORDER BY qj.TimestampUTC ASC, qst.Id) AS prevQueueStatusTypeId,
                	         TIMESTAMPDIFF(MINUTE, LAG(qj.TimestampUTC, 1) OVER (PARTITION BY queueGuid ORDER BY qj.TimestampUTC ASC, qst.Id), qj.TimestampUTC) AS timeBetweenJourneys,   
                	         qst.`Description` AS queuestatustype
                	     FROM queues q
                	     INNER JOIN QueueJourneys qj ON qj.QueueId = q.Id
                	     INNER JOIN QueueStatuses qs ON qj.QueueStatusId = qs.Id
                	     INNER JOIN QueueStatusType qst ON qs.QueueStatusTypeId = qst.Id
                	     INNER JOIN Services sv ON qj.ServiceId = sv.Id
                        WHERE (q.CreateTimeUTC >= @StartDateUTC AND q.CreateTimeUTC < @EndDateUTC)
                     	  AND ((SELECT COUNT(*) FROM t_FilterTable) = 0 OR sv.Guid IN (SELECT guid FROM t_FilterTable))
                	     /*GROUP BY queueGuid*/
                	     ORDER BY queueGuid, qj.TimestampUTC ASC
                		);
                
                    SELECT s.`Name` AS ServiceName,
                       COUNT(case when timeBetweenJourneys < 10 then 1 end) AS LessThanTenMinsCount,
                       COUNT(case when timeBetweenJourneys >= 10 AND timeBetweenJourneys < 20 then 1 end) AS TenToTwentyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 20 AND timeBetweenJourneys < 30 then 1 end) AS TwentyToThirtyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 30 AND timeBetweenJourneys < 40 then 1 end) AS ThirtyToFortyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 40 AND timeBetweenJourneys < 50 then 1 end) AS FortyToFiftyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 50 AND timeBetweenJourneys < 60 then 1 end) AS FiftyToSixtyMinsCount,
                       COUNT(case when timeBetweenJourneys >= 60 then 1 end) AS MoreThanSixtyMinsCount,
                       COUNT(*) AS Count,
                      MIN(timeBetweenJourneys) AS MinTime,
                      ROUND(AVG(timeBetweenJourneys),0) AS AvgTime,
                      MAX(timeBetweenJourneys) AS MaxTime
                      FROM (
                	 		SELECT * FROM t_QueueJourneyTable t
                	 		WHERE t.currQueueStatusTypeId = @endingQueueStatusType AND t.prevQueueStatusTypeId = @servingQueueStatusType
                	 ) t 	
                	 INNER JOIN Services s ON t.serviceId = s.Id
                	 GROUP BY t.serviceId;
                
                	 DROP TEMPORARY TABLE t_FilterTable;
                	 DROP TEMPORARY TABLE t_QueueJourneyTable;
                END;
                
                
                
                

                COMMIT;


                """;

            migrationBuilder.Sql(sp);
        }
    }
}
