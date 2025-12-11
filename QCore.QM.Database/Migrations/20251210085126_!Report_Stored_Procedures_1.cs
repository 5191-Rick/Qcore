using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QCore.QM.Database.Migrations
{
    /// <inheritdoc />
    public partial class Report_Stored_Procedures_1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            const string sp =
                """
                CREATE PROCEDURE basic_report_sp()
                 BEGIN
                  SELECT * FROM queues;
                 END;

                CREATE PROCEDURE queue_report_by_service_with_waiting_time_sp(
                	IN `StartDate` DATE,
                    IN `EndDate` DATE,
                    IN `ServiceList` VARCHAR(1024)
                )
                BEGIN
                    SET @waitingQueueStatusType = 1;
                    SET @servingQueueStatusType = 2;

                    SET @SingaporeTimeZone = '+08:00';
                    SET @UtcTimeZone = '+00:00';

                	 SET @StartDateUTC = CONVERT_TZ(StartDate, @SingaporeTimeZone, @UtcTimeZone);
                	 SET @EndDateUTC = CONVERT_TZ((EndDate + INTERVAL 1 DAY), @SingaporeTimeZone, @UtcTimeZone);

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
                         q.ServiceId AS serviceId,
                         @firstWaitTime := (SELECT FIRST_VALUE(TimestampUTC) 
                             OVER (PARTITION BY QueueId ) FROM queuejourneys 
                                                                         WHERE QueueStatusId = @waitingQueueStatusType 
                                                                                 AND QueueId = q.Id 
                                                                         LIMIT 1)  
                                                                         AS firstWaitTime,
                         @firstServeTime := (SELECT FIRST_VALUE(TimestampUTC) 
                             OVER (PARTITION BY QueueId ) FROM queuejourneys  
                                                                         WHERE QueueStatusId = @servingQueueStatusType 
                                                                                 AND QueueId = q.Id 
                                                                         LIMIT 1)  
                                                                         AS firstServeTime,
                         TIMESTAMPDIFF(MINUTE, @firstWaitTime, @firstServeTime) AS waitingTime,                                                
                         qj.TimestampUTC,
                         qst.`Description` AS queuestatustype,
                         qs.`Description` AS queueStatus
                     FROM queues q
                     INNER JOIN queuejourneys qj ON qj.QueueId = q.Id
                     INNER JOIN queuestatuses qs ON qj.QueueStatusId = qs.Id
                     INNER JOIN queuestatustype qst ON qs.QueueStatusTypeId = qst.Id
                     INNER JOIN services sv ON qj.ServiceId = sv.Id
                     WHERE (qst.Id = @waitingQueueStatusType OR qst.Id = @servingQueueStatusType)
                     	   AND (q.CreateTimeUTC >= @StartDateUTC AND q.CreateTimeUTC < @EndDateUTC)
                     	   AND ((SELECT COUNT(*) FROM t_FilterTable) = 0 OR sv.Guid IN (SELECT guid FROM t_FilterTable))
                     GROUP BY queueGuid
                     ORDER BY queueGuid, qj.TimestampUTC ASC
                	 ) t
                	 INNER JOIN services s ON t.serviceId = s.Id
                	 GROUP BY t.serviceId;

                    DROP TEMPORARY TABLE t_FilterTable;
                 END

                """;

            migrationBuilder.Sql(sp);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            const string sp = 
                """
                DROP PROCEDURE basic_report_sp;
                DROP PROCEDURE queue_report_by_service_with_waiting_time_sp;
                """;

            migrationBuilder.Sql(sp);
        }
    }
}
